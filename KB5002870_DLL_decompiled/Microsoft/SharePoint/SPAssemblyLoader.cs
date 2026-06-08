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

namespace Microsoft.SharePoint;

internal class SPAssemblyLoader
{
	private class _WebApplicationZone
	{
		private SPWebApplication m_application;

		private SPUrlZone m_zone;

		public SPWebApplication WebApplication => m_application;

		public SPUrlZone Zone => m_zone;

		public _WebApplicationZone(SPWebApplication app, SPUrlZone zone)
		{
			m_application = app;
			m_zone = zone;
		}
	}

	private static Assembly _sharepointAssembly;

	private static object _internalSyncObject;

	private static Dictionary<Guid, Dictionary<string, BinAssemblyInfo>> _sitesBinAssemblyLists;

	private static LocalDataStoreSlot _siteForAssemblyResolveEvent;

	private static bool _inResolveAssemblyHandler;

	internal static string SharePointAssemblyName
	{
		get
		{
			if (_sharepointAssembly == null)
			{
				_sharepointAssembly = typeof(SPAssemblyLoader).Assembly;
			}
			return _sharepointAssembly.FullName;
		}
	}

	private static object InternalSyncObject
	{
		get
		{
			if (_internalSyncObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref _internalSyncObject, value, null);
			}
			return _internalSyncObject;
		}
	}

	internal static bool InNonVrootAppDomain(SPSite site)
	{
		return InNonVrootAppDomain(site.WebApplication, site.Zone);
	}

	internal static bool InNonVrootAppDomain(SPWebApplication app, SPUrlZone zone)
	{
		bool result = false;
		string text = FindConfigPath(app, zone);
		string text2 = null;
		if (AppDomain.CurrentDomain != null && AppDomain.CurrentDomain.SetupInformation != null)
		{
			text2 = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
		}
		if (text2 != null && text != null && !text.Equals(text2, StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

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

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static Assembly Load(string assemblyName)
	{
		return Assembly.Load(assemblyName);
	}

	public static Assembly Load(Uri context, string assemblyName)
	{
		return Load(assemblyName);
	}

	internal static Assembly LoadForObjectModel(SPSite site, string assemblyName)
	{
		if (site != null)
		{
			return LoadForObjectModel(site.WebApplication, site.Zone, assemblyName);
		}
		return LoadForObjectModel(null, SPUrlZone.Default, assemblyName);
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static Assembly LoadForObjectModel(SPWebApplication app, SPUrlZone zone, string assemblyName)
	{
		Assembly assembly = null;
		try
		{
			SetSiteForAssemblyResolveEvent(app, zone);
			return Assembly.Load(assemblyName);
		}
		finally
		{
			SetSiteForAssemblyResolveEvent(null, SPUrlZone.Default);
		}
	}

	public static Type GetTypeForBinAssembly(SPSite site, string typeName)
	{
		Type type = null;
		if (site != null && typeName != null)
		{
			Dictionary<string, BinAssemblyInfo> binAssemblyInformation = GetBinAssemblyInformation(site.WebApplication, site.Zone, allowCreate: false);
			if (binAssemblyInformation != null)
			{
				foreach (BinAssemblyInfo value in binAssemblyInformation.Values)
				{
					if (null != value.Assembly)
					{
						type = value.Assembly.GetType(typeName);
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

	private static Assembly ResolveBinAssembliesEventHandler(object sender, ResolveEventArgs args)
	{
		Assembly result = null;
		if (!_inResolveAssemblyHandler)
		{
			try
			{
				_inResolveAssemblyHandler = true;
				if (Thread.GetData(_siteForAssemblyResolveEvent) is _WebApplicationZone webApplicationZone)
				{
					result = ResolveBinAssemblies(webApplicationZone.WebApplication, webApplicationZone.Zone, sender, args);
				}
			}
			finally
			{
				_inResolveAssemblyHandler = false;
			}
		}
		return result;
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private static Assembly ResolveBinAssemblies(SPWebApplication app, SPUrlZone zone, object sender, ResolveEventArgs args)
	{
		Assembly assembly = null;
		string name = args.Name;
		Dictionary<string, BinAssemblyInfo> binAssemblyInformation = GetBinAssemblyInformation(app, zone, allowCreate: true);
		if (binAssemblyInformation != null && binAssemblyInformation.TryGetValue(AssemblyNameFromString(name).ToString(), out var value) && value != null)
		{
			if (null == value.Assembly && !value.HaveAttemptedLoadingAssembly)
			{
				try
				{
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							assembly = Assembly.LoadFrom(value.CodeBase);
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
				value.Assembly = assembly;
				value.HaveAttemptedLoadingAssembly = true;
			}
			else
			{
				assembly = value.Assembly;
			}
		}
		return assembly;
	}

	internal static void SetSiteForAssemblyResolveEvent(SPSite site)
	{
		if (site != null)
		{
			SetSiteForAssemblyResolveEvent(site.WebApplication, site.Zone);
		}
		else
		{
			SetSiteForAssemblyResolveEvent(null, SPUrlZone.Default);
		}
	}

	internal static void SetSiteForAssemblyResolveEvent(SPWebApplication app, SPUrlZone zone)
	{
		if (null != app && InNonVrootAppDomain(app, zone))
		{
			if (_siteForAssemblyResolveEvent == null)
			{
				lock (InternalSyncObject)
				{
					if (_siteForAssemblyResolveEvent == null)
					{
						_siteForAssemblyResolveEvent = Thread.AllocateDataSlot();
						AppDomain currentDomain = AppDomain.CurrentDomain;
						currentDomain.AssemblyResolve += ResolveBinAssembliesEventHandler;
					}
				}
			}
			Thread.SetData(_siteForAssemblyResolveEvent, new _WebApplicationZone(app, zone));
		}
		else if (_siteForAssemblyResolveEvent != null)
		{
			Thread.SetData(_siteForAssemblyResolveEvent, null);
		}
	}

	private static Dictionary<string, BinAssemblyInfo> GetBinAssemblyInformation(SPWebApplication app, SPUrlZone zone, bool allowCreate)
	{
		Dictionary<string, BinAssemblyInfo> value = null;
		if (_sitesBinAssemblyLists == null)
		{
			lock (InternalSyncObject)
			{
				if (_sitesBinAssemblyLists == null)
				{
					_sitesBinAssemblyLists = new Dictionary<Guid, Dictionary<string, BinAssemblyInfo>>();
				}
			}
		}
		if (null == app)
		{
			return null;
		}
		Guid id = app.Id;
		if (!_sitesBinAssemblyLists.TryGetValue(id, out value) && allowCreate)
		{
			lock (InternalSyncObject)
			{
				if (!_sitesBinAssemblyLists.TryGetValue(id, out value))
				{
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							string text = null;
							try
							{
								text = FindWebApplicationPath(app, zone);
								if (text != null)
								{
									ClientBuildManager clientBuildManager = new ClientBuildManager("/", text);
									IRegisteredObject registeredObject = clientBuildManager.CreateObject(typeof(WSSApplicationHost), failIfExists: false);
									WSSApplicationHost wSSApplicationHost = registeredObject as WSSApplicationHost;
									ArrayList binAssemblyList = wSSApplicationHost.GetBinAssemblyList();
									clientBuildManager.Unload();
									value = new Dictionary<string, BinAssemblyInfo>();
									foreach (BinAssemblyInfo item in binAssemblyList)
									{
										value[item.AssemblyString] = item;
										value[item.AssemblyFullName] = item;
									}
								}
							}
							catch
							{
								value = null;
								throw;
							}
							finally
							{
								_sitesBinAssemblyLists[id] = value;
								if (value == null)
								{
									ULSEvent.eventULS5629.Send("Failed to load the SafeControl assembly paths for web.config. " + text);
								}
							}
							if (value != null && !string.IsNullOrEmpty(text))
							{
								SetupAppDomainShadowCopyPath(text + "\\bin");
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
		return value;
	}

	internal static string FindWebApplicationPath(SPSite site)
	{
		return FindWebApplicationPath(site.WebApplication, site.Zone);
	}

	internal static string FindWebApplicationPath(SPWebApplication app, SPUrlZone zone)
	{
		string result = null;
		if (app != null)
		{
			SPIisSettings iisSettingsWithFallback = app.GetIisSettingsWithFallback(zone);
			if (iisSettingsWithFallback != null)
			{
				DirectoryInfo path = iisSettingsWithFallback.Path;
				if (path != null)
				{
					result = path.ToString();
				}
			}
		}
		return result;
	}

	internal static string FindConfigPath(SPSite spSite)
	{
		return FindConfigPath(spSite.WebApplication, spSite.Zone);
	}

	internal static string FindConfigPath(SPWebApplication app, SPUrlZone zone)
	{
		string result = null;
		string text = FindWebApplicationPath(app, zone);
		if (!string.IsNullOrEmpty(text))
		{
			result = text + "\\web.config";
		}
		return result;
	}

	internal static string FindBinDirectoryPath(SPSite spSite)
	{
		string result = null;
		string text = FindWebApplicationPath(spSite);
		if (!string.IsNullOrEmpty(text))
		{
			result = text + "\\bin\\";
		}
		return result;
	}

	protected static DirectoryEntry FindVirtualPath(DirectoryEntry de, string[] dirs)
	{
		DirectoryEntry directoryEntry = de;
		int num = 1;
		while (true)
		{
			if (num < dirs.Length && (dirs[num] == null || dirs[num] == string.Empty))
			{
				num++;
				continue;
			}
			if (num >= dirs.Length)
			{
				return directoryEntry;
			}
			bool flag = false;
			foreach (DirectoryEntry child in directoryEntry.Children)
			{
				if (child.SchemaClassName == "IIsWebVirtualDir" && child.Name == dirs[num])
				{
					directoryEntry = child;
					flag = true;
					num++;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return directoryEntry;
	}

	internal static Assembly LoadStrongNamedAssembly(string assemblyName)
	{
		Assembly assembly = null;
		AssemblyName assemblyName2 = AssemblyNameFromString(assemblyName);
		_ = assemblyName2.Name;
		byte[] publicKeyToken = assemblyName2.GetPublicKeyToken();
		if (publicKeyToken == null || publicKeyToken.Length == 0)
		{
			return null;
		}
		return Assembly.Load(assemblyName);
	}

	protected static string GetKeyValue(string s, string k)
	{
		string text = s.ToUpper(CultureInfo.InvariantCulture);
		string value = k.ToUpper(CultureInfo.InvariantCulture);
		int num = text.IndexOf(value);
		if (num == -1)
		{
			return null;
		}
		int num2 = 0;
		int num3 = text.IndexOf(",", num);
		num2 = ((num3 != -1) ? (num3 - num) : (text.Length - num));
		int num4 = text.IndexOf("=", num, num2);
		if (num4 == -1)
		{
			return null;
		}
		string text2 = s.Substring(num4 + 1, num2 - (num4 + 1 - num));
		return text2.Trim();
	}

	internal static AssemblyName AssemblyNameFromString(string assemblyName)
	{
		byte[] array = null;
		int num = 0;
		bool flag = false;
		AssemblyName assemblyName2 = new AssemblyName();
		do
		{
			num = assemblyName.IndexOf(",", num);
			if (num > 0 && assemblyName[num - 1] != '\\')
			{
				flag = true;
				break;
			}
			num++;
		}
		while (num > 0);
		string text;
		if (flag)
		{
			text = assemblyName.Substring(0, num);
			string keyValue = GetKeyValue(assemblyName.Substring(num + 1), "Version");
			if (keyValue != null)
			{
				assemblyName2.Version = new Version(keyValue);
			}
			else
			{
				assemblyName2.Version = null;
			}
			string keyValue2 = GetKeyValue(assemblyName.Substring(num + 1), "Culture");
			if (keyValue2 == null || keyValue2 == "\"\"" || string.Compare(keyValue2, "NEUTRAL", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				assemblyName2.CultureInfo = CultureInfo.InvariantCulture;
			}
			else
			{
				assemblyName2.CultureInfo = new CultureInfo(keyValue2);
			}
			string keyValue3 = GetKeyValue(assemblyName.Substring(num + 1), "PublicKeyToken");
			if (keyValue3 != null && keyValue3.Length != 0 && string.Compare(keyValue3, "NULL", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				if (keyValue3.Length % 2 != 0)
				{
					throw new Exception();
				}
				array = new byte[keyValue3.Length / 2];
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
}
