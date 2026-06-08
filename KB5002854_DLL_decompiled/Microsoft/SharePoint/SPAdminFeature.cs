using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Guid("F1D1C8DF-D82F-4a2c-A53B-A0998634353C")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPAdminFeature : SPPersistedObject
{
	private bool versionCanonicalized;

	[Persisted]
	private Guid m_featid;

	[Persisted]
	private Guid m_guidWebApp;

	[Persisted]
	private string m_sProperties;

	[Persisted]
	private Version m_version;

	internal Guid FeatureId => m_featid;

	internal Version FeatureVersion
	{
		get
		{
			if (!versionCanonicalized)
			{
				m_version = SPUtility.CanonicalizeVersion(m_version);
				versionCanonicalized = true;
			}
			return m_version;
		}
		set
		{
			m_version = SPUtility.CanonicalizeVersion(value);
		}
	}

	internal Guid WebAppId => m_guidWebApp;

	internal new string Properties => m_sProperties;

	internal int Hash
	{
		get
		{
			if (FeatureVersion != null)
			{
				return FeatureVersion.GetHashCode() ^ FeatureId.GetHashCode();
			}
			return FeatureId.GetHashCode();
		}
	}

	public SPAdminFeature()
	{
	}

	internal SPAdminFeature(SPPersistedObject objParent, SPFeature feat, Guid guidWebApp)
		: base("", objParent)
	{
		_ = feat.Definition.Scope;
		m_featid = feat.DefinitionId;
		m_guidWebApp = guidWebApp;
		m_sProperties = SPFeaturePropertyCollection.BuildPropertiesXmlFromCollection(feat.Properties);
		base.Name = BuildAdminFeatureName(feat.DefinitionId, guidWebApp);
		m_version = feat.Version;
	}

	internal static string BuildAdminFeatureName(Guid featid, Guid guidWebApp)
	{
		return string.Format(CultureInfo.InvariantCulture, "Feature/{0}/{1}", new object[2]
		{
			featid.ToString(),
			guidWebApp.ToString()
		});
	}

	internal void CommitPropertiesFromXml(string xmlProperties)
	{
		m_sProperties = xmlProperties;
		base.Update();
	}
}
