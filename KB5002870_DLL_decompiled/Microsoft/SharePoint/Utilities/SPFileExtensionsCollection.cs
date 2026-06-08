using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPFileExtensionsCollection : Collection<string>
{
	private bool m_WriteRequireFarmAdmin;

	private HashSet<string> m_HashCache;

	internal bool ReadOnly
	{
		get
		{
			if (m_WriteRequireFarmAdmin && SPFarm.Local != null)
			{
				return !SPFarm.Local.CurrentUserIsAdministrator();
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public SPFileExtensionsCollection()
	{
		m_HashCache = new HashSet<string>();
	}

	internal SPFileExtensionsCollection(IList<string> fileExtensions, bool writeRequireFarmAdmin)
		: base(fileExtensions)
	{
		m_WriteRequireFarmAdmin = writeRequireFarmAdmin;
		m_HashCache = new HashSet<string>();
		foreach (string fileExtension in fileExtensions)
		{
			m_HashCache.Add(fileExtension);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void ClearItems()
	{
		if (ReadOnly)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		base.ClearItems();
		m_HashCache.Clear();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void InsertItem(int index, string item)
	{
		if (ReadOnly)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		string item2 = ValidateInput(item);
		base.InsertItem(index, item2);
		m_HashCache.Add(item2);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RemoveItem(int index)
	{
		if (ReadOnly)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		string item = base[index];
		base.RemoveItem(index);
		m_HashCache.Remove(item);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void SetItem(int index, string item)
	{
		if (ReadOnly)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		string item2 = ValidateInput(item);
		string item3 = base[index];
		base.SetItem(index, item2);
		m_HashCache.Remove(item3);
		m_HashCache.Add(item2);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public bool ContainExtension(string extension)
	{
		return m_HashCache.Contains(SPFileExtensionUtil.NormalizeFileType(extension));
	}

	private string ValidateInput(string item)
	{
		if (string.IsNullOrEmpty(item))
		{
			throw new ArgumentException("extension cannot be null or empty");
		}
		string text = SPFileExtensionUtil.NormalizeFileType(item);
		SPFileExtensionUtil.ValidateInputExtension(text);
		if (!m_HashCache.Contains(text))
		{
			if (base.Count >= 1024)
			{
				throw new ArgumentException(SPResource.GetString("BlockedTypeTooMany", 1024));
			}
			return text;
		}
		throw new ArgumentException("Item Already Exists");
	}
}
