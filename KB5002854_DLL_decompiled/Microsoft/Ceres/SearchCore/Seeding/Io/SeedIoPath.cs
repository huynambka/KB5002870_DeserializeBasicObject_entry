using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class SeedIoPath : IPath
{
	private readonly SeedIoStorageAdaptor adaptor;

	private readonly StoragePath storagePath;

	private readonly string windowsPath;

	internal StoragePath StoragePath => storagePath;

	public string WindowsPath => windowsPath;

	public long FileSize => adaptor.storage.Stat(StoragePath).Size;

	public bool IsDirectory => adaptor.storage.ExistsDirectory(StoragePath);

	public bool Exists
	{
		get
		{
			if (!IsDirectory)
			{
				return adaptor.storage.ExistsFile(StoragePath);
			}
			return adaptor.storage.ExistsDirectory(StoragePath);
		}
	}

	public bool IsLocal => (from x in DriveInfo.GetDrives()
		where x.DriveType != DriveType.Network
		select x).Any((DriveInfo drive) => string.Equals(drive.RootDirectory.FullName, Path.GetPathRoot(windowsPath), StringComparison.InvariantCultureIgnoreCase));

	public IPath Parent
	{
		get
		{
			int num = windowsPath.LastIndexOf('\\');
			if (num > 1)
			{
				string text = windowsPath.Substring(0, num);
				return (IPath)(object)new SeedIoPath(adaptor, text);
			}
			return null;
		}
	}

	private bool IsRelative
	{
		get
		{
			if (!windowsPath.StartsWith("\\"))
			{
				return !windowsPath.Contains(":");
			}
			return false;
		}
	}

	internal SeedIoPath(SeedIoStorageAdaptor adaptor, StoragePath path)
	{
		this.adaptor = Verify.NotNull<SeedIoStorageAdaptor>(adaptor);
		storagePath = Verify.NotNull<StoragePath>(path);
		string diskPath = adaptor.storage.GetDiskPath(path);
		if (diskPath == null)
		{
			throw new InvalidOperationException("Storage failed to calculate windows path of storage path '" + path.Path + "'.");
		}
		windowsPath = NormalizePath(diskPath);
	}

	internal SeedIoPath(SeedIoStorageAdaptor adaptor, string windowsPath)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		this.adaptor = adaptor;
		this.windowsPath = NormalizePath(Verify.NotNull<string>(windowsPath));
		storagePath = new StoragePath((this.windowsPath.StartsWith("\\\\") ? "/net/" : "/root/") + this.windowsPath);
	}

	public IPath Combine(IPath addition)
	{
		SeedIoPath seedIoPath = Verify.NotNullAndOfType<SeedIoPath>((object)addition);
		if (!seedIoPath.IsRelative)
		{
			throw new InvalidOperationException("Cannot add absolute path.");
		}
		return (IPath)(object)new SeedIoPath(adaptor, $"{windowsPath}\\{seedIoPath.windowsPath}");
	}

	public IPath Combine(string addition)
	{
		return Combine((IPath)(object)new SeedIoPath(adaptor, addition));
	}

	public void MoveTo(IPath destination)
	{
		SeedIoPath seedIoPath = Verify.NotNullAndOfType<SeedIoPath>((object)destination);
		if (IsDirectory)
		{
			adaptor.storage.MoveDirectory(storagePath, seedIoPath.storagePath);
		}
		else
		{
			adaptor.storage.MoveFile(storagePath, seedIoPath.storagePath);
		}
	}

	public void CreateDirectory()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		adaptor.storage.CreateDirectory(StoragePath);
		if (!Exists)
		{
			throw new SeedIoException("Failed to create directory '" + WindowsPath + "'.", new object[0]);
		}
	}

	public void Delete()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (Exists)
		{
			if (IsDirectory)
			{
				adaptor.storage.DeleteDirectoryRecursive(StoragePath);
			}
			else
			{
				adaptor.storage.DeleteFile(StoragePath);
			}
			return;
		}
		IPath parent = Parent;
		while (parent != null && !parent.Exists)
		{
			parent = parent.Parent;
		}
		if (parent == null || parent.IsDirectory)
		{
			return;
		}
		throw new SeedIoException("Attempted to delete non-existing '{0}'. Existing parent '{1}' is not a directory.", new object[2] { WindowsPath, parent.WindowsPath });
	}

	public void DeleteDirectoryOrRenameIfCorrupted()
	{
		if (Exists && IsDirectory)
		{
			adaptor.storage.DeleteDirectoryOrRenameIfCorrupted(StoragePath);
		}
	}

	public IEnumerable<string> ListDirectory()
	{
		return from s in adaptor.storage.Scan(storagePath, false)
			select s.Path.Name;
	}

	public override string ToString()
	{
		return windowsPath;
	}

	private static string NormalizePath(string path)
	{
		return RemoveTailingBackslash(path.Replace('/', '\\'));
	}

	private static string RemoveTailingBackslash(string path)
	{
		if (!path.EndsWith("\\"))
		{
			return path;
		}
		return path.Substring(0, path.Length - 1);
	}
}
