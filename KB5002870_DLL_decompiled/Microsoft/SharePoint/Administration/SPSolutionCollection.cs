using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionCollection : SPPersistedChildCollection<SPSolution>, IBackupRestoreConfiguration, IBackupRestore
{
	private Guid m_BackupId = Guid.NewGuid();

	private string[] allowedExtensions = new string[3] { ".CAB", ".WSP", ".WPP" };

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration => true;

	string IBackupRestore.Name
	{
		get
		{
			return SPResource.GetString("BackupSolutionCollectionName");
		}
		set
		{
		}
	}

	Guid IBackupRestore.Id
	{
		get
		{
			return m_BackupId;
		}
		set
		{
			m_BackupId = value;
		}
	}

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanRenameOnRestore => false;

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public SPSolutionCollection()
		: base((SPPersistedObject)SPFarm.Local)
	{
	}

	internal SPSolutionCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}

	private bool ValidateName(string name)
	{
		if (name[0] == '-')
		{
			return false;
		}
		if (name.Length > SPConstants.PersistedObjectNameMaxLength)
		{
			throw new SPException(SPResource.GetString("NameTooLong", name, SPConstants.PersistedObjectNameMaxLength));
		}
		Regex regex = new Regex("[\\\\/\\*\\?\"<>|]");
		return !regex.Match(name).Success;
	}

	public SPSolution Add(string path, uint lcid)
	{
		return Add(path, Path.GetFileName(path), lcid);
	}

	internal SPSolution Add(string path, string name, uint lcid)
	{
		return Add(path, name, lcid, isRestore: false);
	}

	internal SPSolution Add(string path, string name, uint lcid, bool isRestore)
	{
		bool flag = false;
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		if (!File.Exists(path))
		{
			throw new FileNotFoundException(SPResource.GetString("SolutionFileNotFound", path));
		}
		if (string.IsNullOrEmpty(name))
		{
			name = Path.GetFileName(path);
		}
		name = name.ToLowerInvariant();
		if (!ValidateName(name))
		{
			throw new ArgumentException(SPResource.GetString("InvalidArg", path));
		}
		string text = Path.GetExtension(name).ToUpperInvariant();
		bool flag2 = false;
		string[] array = allowedExtensions;
		foreach (string value in array)
		{
			if (text.Equals(value))
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			throw new SPException(SPResource.GetString("SolutionExtensionNotAllowed", name));
		}
		if (!isRestore)
		{
			SPSolution.EnsureSolutionOperationPermission();
		}
		SPFarmSolutionPackage sPFarmSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackageFromFile(path, name);
		try
		{
			SPSolution sPSolution = ((!sPFarmSolutionPackage.WebPartPackage) ? base[sPFarmSolutionPackage.SolutionId] : this[name]);
			if (sPSolution == null)
			{
				SPFarm farm = (SPFarm)base.Parent;
				sPSolution = ((!sPFarmSolutionPackage.WebPartPackage) ? new SPSolution(name, farm, sPFarmSolutionPackage.SolutionId) : new SPSolution(name, farm));
				base.Add(sPSolution);
				flag = true;
			}
			try
			{
				sPSolution.AddLanguagePack(sPFarmSolutionPackage, path, lcid, name, isRestore);
				return sPSolution;
			}
			catch (Exception)
			{
				if (flag)
				{
					sPSolution.Delete();
				}
				throw;
			}
		}
		finally
		{
			SPSolutionLanguagePack.DeleteTempDir(sPFarmSolutionPackage.CabFileLocation);
		}
	}

	public SPSolution Add(string path)
	{
		return Add(path, 0u);
	}

	public override SPSolution Add(SPSolution solution)
	{
		throw new InvalidOperationException(SPResource.GetString("SolutionCollAddNotSupported"));
	}

	public void Remove(string name)
	{
		Remove(name, 0u);
	}

	public void Remove(string name, uint lcid)
	{
		SPSolution sPSolution = this[name];
		if (sPSolution == null)
		{
			throw new ArgumentException(SPResource.GetString("SolutionNotInStore", name));
		}
		sPSolution.RemoveLanguagePack(lcid);
		if (sPSolution.LanguagePacks.Count == 0)
		{
			sPSolution.Delete();
		}
	}

	public override void Remove(Guid id)
	{
		SPSolution sPSolution = base[id];
		Remove(sPSolution.Name);
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return true;
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 50;
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		bool result = true;
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 50;
		return result;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (base.Count == 0)
		{
			return;
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("BackupSolutionCollectionDescription"));
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("BackupSolutionCollectionTypeName"));
		using IEnumerator<SPSolution> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPSolution current = enumerator.Current;
			((IBackupRestore)current).AddBackupObjects(sPBackupRestoreObject);
		}
	}
}
