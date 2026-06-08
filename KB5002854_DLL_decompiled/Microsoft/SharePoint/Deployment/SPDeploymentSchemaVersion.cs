using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class SPDeploymentSchemaVersion
{
	private string m_buildVersion;

	private string m_schemaVersion;

	private string m_dbVersion;

	private string m_siteVersion;

	private int m_objectsProcessed;

	internal int ObjectsProcessed => m_objectsProcessed;

	internal void Deserialize(XmlReader xr)
	{
		ReadAttribute.String(xr, "Version", out m_schemaVersion, bRequired: true, null, "InvalidDeploymentSchemaVersion");
		ReadAttribute.String(xr, "Build", out m_buildVersion, bRequired: true, null, "InvalidDeploymentSchemaVersion");
		ReadAttribute.String(xr, "DatabaseVersion", out m_dbVersion, bRequired: true, null, "InvalidDeploymentSchemaVersion");
		ReadAttribute.String(xr, "SiteVersion", out m_siteVersion, bRequired: true, null, "InvalidDeploymentSchemaVersion");
		ReadAttribute.Int32(xr, "ObjectsProcessed", out m_objectsProcessed, bRequired: false, 100, "InvalidDeploymentSchemaVersion");
		xr.Read();
	}

	internal static void Serialize(XmlWriter xw, SPSite site, int objectsProcessed)
	{
		xw.WriteStartElement("SchemaVersion");
		xw.WriteAttributeString("Version", "15.0.0.0");
		xw.WriteAttributeString("Build", SPFarm.Local.BuildVersion.ToString());
		xw.WriteAttributeString("DatabaseVersion", site.ContentDatabase.Version.ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("SiteVersion", site.CompatibilityLevel.ToString(CultureInfo.InvariantCulture));
		xw.WriteAttributeString("ObjectsProcessed", objectsProcessed.ToString(CultureInfo.InvariantCulture));
		xw.WriteEndElement();
	}

	internal void Validate(SPSite site)
	{
		if (m_schemaVersion == null || !Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(m_schemaVersion, "15.0.0.0"))
		{
			throw new SPException(SPResource.GetString("UnsupportedDeploymentSchemaVersion", m_schemaVersion, "15.0.0.0"));
		}
		if (!string.IsNullOrEmpty(m_buildVersion))
		{
			Version version = new Version(m_buildVersion);
			if (version < SPConstant.SharePoint14RCBuildVersion && version != site.WebApplication.Farm.BuildVersion)
			{
				throw new SPException(SPResource.GetString("UnsupportedDeploymentSchemaVersion", m_buildVersion, SPFarm.Local.BuildVersion));
			}
		}
	}
}
