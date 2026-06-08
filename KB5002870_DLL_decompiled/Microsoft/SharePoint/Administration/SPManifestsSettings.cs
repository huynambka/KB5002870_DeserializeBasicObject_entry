using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Manifest;

namespace Microsoft.SharePoint.Administration;

[Guid("13B87B2B-1C0C-378D-8D29-6E409C882E81")]
internal class SPManifestsSettings : SPPersistedObject
{
	private const string PersistedObjectManifestsSettingsKey = "ManifestsSettings";

	[Persisted]
	private Dictionary<string, SPProjectManifestInfo> m_Manifests = new Dictionary<string, SPProjectManifestInfo>();

	[Persisted]
	private string m_ManifestsEndpoint = "https://manifestpwestus.cloudapp.net/api/manifest";

	[Persisted]
	private DateTime m_ManifestsLastUpdate = DateTime.MinValue;

	internal string ManifestsEndpoint
	{
		get
		{
			return m_ManifestsEndpoint;
		}
		set
		{
			m_ManifestsEndpoint = value;
		}
	}

	internal Dictionary<string, SPProjectManifestInfo> Manifests
	{
		get
		{
			return m_Manifests;
		}
		set
		{
			m_ManifestsLastUpdate = DateTime.Now;
			m_Manifests = value;
		}
	}

	internal Dictionary<string, ProjectManifestInfo> ConvertedManifests { get; set; }

	internal DateTime ManifestsLastUpdate => m_ManifestsLastUpdate;

	internal static SPManifestsSettings Current
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			SPManifestsSettings sPManifestsSettings = local.GetChild<SPManifestsSettings>("ManifestsSettings");
			if (sPManifestsSettings == null)
			{
				sPManifestsSettings = new SPManifestsSettings("ManifestsSettings", local, Guid.NewGuid());
			}
			return sPManifestsSettings;
		}
	}

	public SPManifestsSettings()
	{
	}

	internal SPManifestsSettings(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
