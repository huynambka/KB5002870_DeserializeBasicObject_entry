using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

internal class OfficeServerSkuHelper
{
	private Assembly m_SharePointPortalAssembly;

	private bool m_SharePointPortalAssemblyUnavailable;

	private Type m_SkuUpgradeJobType;

	private Assembly SharePointPortalAssembly
	{
		get
		{
			if (m_SharePointPortalAssembly == null && !m_SharePointPortalAssemblyUnavailable)
			{
				AssemblyName name = Assembly.GetExecutingAssembly().GetName();
				AssemblyName assemblyName = new AssemblyName();
				assemblyName.Name = "Microsoft.SharePoint.Portal";
				assemblyName.Version = name.Version;
				assemblyName.SetPublicKey(name.GetPublicKey());
				assemblyName.CultureInfo = CultureInfo.InvariantCulture;
				try
				{
					m_SharePointPortalAssembly = Assembly.Load(assemblyName);
				}
				catch (FileNotFoundException)
				{
					m_SharePointPortalAssemblyUnavailable = true;
				}
			}
			return m_SharePointPortalAssembly;
		}
	}

	private Type SkuUpgradeJobType
	{
		get
		{
			if (SharePointPortalAssembly != null && m_SkuUpgradeJobType == null)
			{
				m_SkuUpgradeJobType = SharePointPortalAssembly.GetType(SharePointPortalAssembly.GetName().Name + ".Administration.SkuUpgradeJob", throwOnError: false);
			}
			return m_SkuUpgradeJobType;
		}
	}

	internal OfficeServerSkuHelper()
	{
	}

	internal SPJobDefinition RegisterSkuUpgradeJob(Guid fromProduct, Guid toProduct)
	{
		SPJobDefinition result = null;
		object[] parameters = new object[2] { fromProduct, toProduct };
		if (SkuUpgradeJobType != null)
		{
			MethodInfo method = SkuUpgradeJobType.GetMethod("RegisterToRunNow", BindingFlags.Static | BindingFlags.NonPublic);
			object obj = method.Invoke(SkuUpgradeJobType, parameters);
			if (obj != null)
			{
				result = (SPJobDefinition)((obj is SPJobDefinition) ? obj : null);
			}
		}
		return result;
	}
}
