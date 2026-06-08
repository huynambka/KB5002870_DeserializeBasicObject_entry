using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Administration;

internal class SearchHelper
{
	private Assembly m_OfficeSearchAssembly;

	private bool m_OfficeSearchAssemblyUnavailable;

	private Type m_SearchServiceApplicationType;

	private Type m_SearchServiceType;

	internal Assembly OfficeSearchAssembly
	{
		get
		{
			if (m_OfficeSearchAssembly == null && !m_OfficeSearchAssemblyUnavailable)
			{
				AssemblyName name = Assembly.GetExecutingAssembly().GetName();
				AssemblyName assemblyName = new AssemblyName();
				assemblyName.Name = "Microsoft.Office.Server.Search";
				assemblyName.Version = name.Version;
				assemblyName.SetPublicKey(name.GetPublicKey());
				assemblyName.CultureInfo = CultureInfo.InvariantCulture;
				try
				{
					m_OfficeSearchAssembly = Assembly.Load(assemblyName);
				}
				catch (FileNotFoundException)
				{
					m_OfficeSearchAssemblyUnavailable = true;
				}
			}
			return m_OfficeSearchAssembly;
		}
	}

	internal Type SearchServiceApplicationType
	{
		get
		{
			if (OfficeSearchAssembly != null && m_SearchServiceApplicationType == null)
			{
				m_SearchServiceApplicationType = OfficeSearchAssembly.GetType(OfficeSearchAssembly.GetName().Name + ".Administration.SearchServiceApplication", throwOnError: false);
			}
			return m_SearchServiceApplicationType;
		}
	}

	internal Type SearchServiceType
	{
		get
		{
			if (OfficeSearchAssembly != null && m_SearchServiceType == null)
			{
				m_SearchServiceType = OfficeSearchAssembly.GetType(OfficeSearchAssembly.GetName().Name + ".Administration.SearchService", throwOnError: false);
			}
			return m_SearchServiceType;
		}
	}

	internal bool SearchServiceRegistered
	{
		get
		{
			bool result = false;
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
				{
					if (((object)item).GetType() == SearchServiceType)
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}
	}

	internal static bool IsSearchSKU
	{
		get
		{
			if (object.Equals(SetupLicensing.DominantInstalledProduct, SetupLicensingConstants.Acid.Wss))
			{
				return true;
			}
			return false;
		}
	}

	internal Collection<SPVssComponentDefinition> VssComponentList => Invoke<Collection<SPVssComponentDefinition>>(isMethod: false, "VssComponentList", null);

	internal SearchHelper()
	{
	}

	private T Invoke<T>(bool isMethod, string methodName, object[] arguments)
	{
		return Invoke<T>(SearchServiceApplicationType, isMethod, methodName, arguments);
	}

	private static T Invoke<T>(Type type, bool isMethod, string methodName, object[] arguments)
	{
		if (type == null)
		{
			return default(T);
		}
		object obj = null;
		try
		{
			if (isMethod)
			{
				MethodInfo method = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic);
				obj = method.Invoke(type, arguments);
			}
			else
			{
				PropertyInfo property = type.GetProperty(methodName, BindingFlags.Static | BindingFlags.NonPublic);
				obj = property.GetValue(type, arguments);
			}
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException != null)
			{
				throw ex.InnerException;
			}
			throw;
		}
		if (obj == null)
		{
			return default(T);
		}
		return (T)obj;
	}
}
