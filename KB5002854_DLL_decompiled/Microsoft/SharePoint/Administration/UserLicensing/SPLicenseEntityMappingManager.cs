using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.UserLicensing;

[Guid("EDB4B5F7-7680-4dd2-951E-0F7E5843F47F")]
internal sealed class SPLicenseEntityMappingManager : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	[Persisted]
	private List<string> m_licenses;

	[Persisted]
	private List<UserLicenseInfo> m_licenseInfos;

	[Persisted]
	private Dictionary<string, int[]> m_entityToLicenseMap;

	internal List<string> Licenses => m_licenses;

	internal IEnumerable<KeyValuePair<string, UserLicenseInfo>> UserLicenseInformation
	{
		get
		{
			int count = m_licenses.Count;
			for (int index = 0; index < count; index++)
			{
				yield return new KeyValuePair<string, UserLicenseInfo>(m_licenses[index], m_licenseInfos[index]);
			}
		}
	}

	public override string TypeName => SPResource.GetString("SPLicenseEntityMappingManagerName");

	public bool CanBackupRestoreAsConfiguration => true;

	public bool CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	internal void FixupLicenseName(ref string licenseName)
	{
		if (string.IsNullOrEmpty(licenseName))
		{
			return;
		}
		foreach (string license in m_licenses)
		{
			if (license.Equals(licenseName, StringComparison.OrdinalIgnoreCase))
			{
				licenseName = license;
			}
		}
	}

	public SPLicenseEntityMappingManager()
	{
	}

	internal SPLicenseEntityMappingManager(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
	}

	internal SPLicenseEntityMappingManager(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	internal List<Guid> GetAssociatedIds(List<string> licenseNames)
	{
		List<Guid> list = new List<Guid>();
		foreach (string licenseName in licenseNames)
		{
			if (m_licenses.Contains(licenseName))
			{
				list.Add(m_licenseInfos[m_licenses.IndexOf(licenseName)].Id);
			}
		}
		return list;
	}

	private void SetMappings()
	{
		m_licenses = new List<string>();
		m_licenseInfos = new List<UserLicenseInfo>();
		Dictionary<string, UserLicenseInfo> licenses = Microsoft.SharePoint.Administration.UserLicensing.Licenses.GetLicenses();
		foreach (KeyValuePair<string, UserLicenseInfo> item in licenses)
		{
			m_licenses.Add(item.Key);
			m_licenseInfos.Add(item.Value);
		}
		m_entityToLicenseMap = ReverseMappings(licenses);
	}

	private Dictionary<string, int[]> ReverseMappings(Dictionary<string, UserLicenseInfo> defaultLicenses)
	{
		Dictionary<string, int[]> dictionary = new Dictionary<string, int[]>();
		int num = 0;
		int num2 = (int)Math.Ceiling((double)defaultLicenses.Count / 4.0);
		foreach (KeyValuePair<string, UserLicenseInfo> defaultLicense in defaultLicenses)
		{
			string[] entities = defaultLicense.Value.Entities;
			string[] array = entities;
			foreach (string key in array)
			{
				if (dictionary.TryGetValue(key, out var value))
				{
					BitArray bitArray = new BitArray(value);
					bitArray[num] = true;
					bitArray.CopyTo(value, 0);
					dictionary[key] = value;
				}
				else
				{
					value = new int[num2];
					BitArray bitArray2 = new BitArray(m_licenses.Count, defaultValue: false);
					bitArray2.Set(num, value: true);
					bitArray2.CopyTo(value, 0);
					dictionary.Add(key, value);
				}
			}
			num++;
		}
		return dictionary;
	}

	internal static SPLicenseEntityMappingManager EnsureDefaultSettings(SPPersistedObject parent)
	{
		SPLicenseEntityMappingManager sPLicenseEntityMappingManager = new SPLicenseEntityMappingManager(parent);
		sPLicenseEntityMappingManager.SetMappings();
		return sPLicenseEntityMappingManager;
	}

	internal bool IsUserLicensedForEntity(List<string> userLicenses, string entity)
	{
		if (m_entityToLicenseMap.TryGetValue(entity, out var value))
		{
			BitArray bitArray = new BitArray(value);
			foreach (string userLicense in userLicenses)
			{
				int num = m_licenses.IndexOf(userLicense);
				if (num >= 0 && bitArray[num])
				{
					ULS.SendTraceTag(1353871u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User has the license for entity {0}", entity);
					return true;
				}
			}
			ULS.SendTraceTag(1353872u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User does not have the license for entity {0}", entity);
			return false;
		}
		ULS.SendTraceTag(1353873u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not find entity {0}", entity);
		return true;
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.SetParameter("SPName", Name);
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.CurrentProgress = 50;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.CurrentProgress = 100;
		return true;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SPLicenseEntityMappingManagerType"));
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SPLicenseEntityMappingManagerDescription"));
	}

	public bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.CurrentProgress = 50;
		return true;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SPLicenseEntityMappingManager sPLicenseEntityMappingManager = null;
		if (args.Parent != null)
		{
			SPFarm sPFarm = args.Parent.IBackupRestore as SPFarm;
			if (sPFarm != null)
			{
				sPLicenseEntityMappingManager = sPFarm.UserLicensableEntityMappingManager;
			}
		}
		if (sPLicenseEntityMappingManager != null)
		{
			sPLicenseEntityMappingManager.m_licenses = m_licenses;
			sPLicenseEntityMappingManager.m_licenseInfos = m_licenseInfos;
			sPLicenseEntityMappingManager.m_entityToLicenseMap = m_entityToLicenseMap;
			sPLicenseEntityMappingManager.Update();
		}
		else
		{
			Update();
		}
		args.CurrentProgress = 100;
		return true;
	}
}
