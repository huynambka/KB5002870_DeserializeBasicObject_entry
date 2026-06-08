using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200180E RID: 6158
	internal class SPDeploymentSchemaVersion
	{
		// Token: 0x17004E01 RID: 19969
		// (get) Token: 0x0600FE65 RID: 65125 RVA: 0x00641128 File Offset: 0x0063F328
		internal int ObjectsProcessed
		{
			get
			{
				return this.m_objectsProcessed;
			}
		}

		// Token: 0x0600FE66 RID: 65126 RVA: 0x00641130 File Offset: 0x0063F330
		internal void Deserialize(XmlReader xr)
		{
			ReadAttribute.String(xr, "Version", out this.m_schemaVersion, true, null, "InvalidDeploymentSchemaVersion");
			ReadAttribute.String(xr, "Build", out this.m_buildVersion, true, null, "InvalidDeploymentSchemaVersion");
			ReadAttribute.String(xr, "DatabaseVersion", out this.m_dbVersion, true, null, "InvalidDeploymentSchemaVersion");
			ReadAttribute.String(xr, "SiteVersion", out this.m_siteVersion, true, null, "InvalidDeploymentSchemaVersion");
			ReadAttribute.Int32(xr, "ObjectsProcessed", out this.m_objectsProcessed, false, 100, "InvalidDeploymentSchemaVersion");
			xr.Read();
		}

		// Token: 0x0600FE67 RID: 65127 RVA: 0x006411C0 File Offset: 0x0063F3C0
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

		// Token: 0x0600FE68 RID: 65128 RVA: 0x00641260 File Offset: 0x0063F460
		internal void Validate(SPSite site)
		{
			if (this.m_schemaVersion == null || !Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.m_schemaVersion, "15.0.0.0"))
			{
				throw new SPException(SPResource.GetString("UnsupportedDeploymentSchemaVersion", new object[] { this.m_schemaVersion, "15.0.0.0" }));
			}
			if (!string.IsNullOrEmpty(this.m_buildVersion))
			{
				Version version = new Version(this.m_buildVersion);
				if (version < SPConstant.SharePoint14RCBuildVersion && version != site.WebApplication.Farm.BuildVersion)
				{
					throw new SPException(SPResource.GetString("UnsupportedDeploymentSchemaVersion", new object[]
					{
						this.m_buildVersion,
						SPFarm.Local.BuildVersion
					}));
				}
			}
		}

		// Token: 0x04009CE1 RID: 40161
		private string m_buildVersion;

		// Token: 0x04009CE2 RID: 40162
		private string m_schemaVersion;

		// Token: 0x04009CE3 RID: 40163
		private string m_dbVersion;

		// Token: 0x04009CE4 RID: 40164
		private string m_siteVersion;

		// Token: 0x04009CE5 RID: 40165
		private int m_objectsProcessed;
	}
}
