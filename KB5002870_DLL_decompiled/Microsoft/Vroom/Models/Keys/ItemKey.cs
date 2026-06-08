using System;
using Microsoft.OneDrive.Utilities;

namespace Microsoft.Vroom.Models.Keys;

internal class ItemKey : IItemKey, IKey
{
	private string cachedRelativePath;

	private ItemKey cachedParentItemKey;

	private IChildKey childKey;

	private IPathKey pathKey;

	private ISpecialKey specialKey;

	internal byte[] DriveHash { get; set; }

	internal Guid ItemId { get; set; }

	IChildKey IItemKey.ChildKey
	{
		get
		{
			return childKey;
		}
		set
		{
			childKey = value;
			ClearCaches();
		}
	}

	IPathKey IItemKey.PathKey
	{
		get
		{
			return pathKey;
		}
		set
		{
			pathKey = value;
			ClearCaches();
		}
	}

	ISpecialKey IItemKey.SpecialKey
	{
		get
		{
			return specialKey;
		}
		set
		{
			specialKey = value;
			ClearCaches();
		}
	}

	internal ChildKey ChildKey
	{
		get
		{
			return ((IItemKey)this).ChildKey as ChildKey;
		}
		set
		{
			((IItemKey)this).ChildKey = (IChildKey)(object)value;
		}
	}

	internal PathKey PathKey
	{
		get
		{
			return ((IItemKey)this).PathKey as PathKey;
		}
		set
		{
			((IItemKey)this).PathKey = (IPathKey)(object)value;
		}
	}

	internal SpecialKey SpecialKey
	{
		get
		{
			return ((IItemKey)this).SpecialKey as SpecialKey;
		}
		set
		{
			((IItemKey)this).SpecialKey = (ISpecialKey)(object)value;
		}
	}

	internal string RelativePath
	{
		get
		{
			if (!string.IsNullOrEmpty(cachedRelativePath))
			{
				return cachedRelativePath;
			}
			string text = null;
			if (PathKey != null && !string.IsNullOrEmpty(PathKey.PathValue))
			{
				text = PathKey.PathValue.Trim('/');
			}
			if (ChildKey != null && !string.IsNullOrEmpty(ChildKey.ChildValue))
			{
				text = (string.IsNullOrEmpty(text) ? ChildKey.ChildValue.Trim('/') : $"{text}/{ChildKey.ChildValue.Trim('/')}");
			}
			cachedRelativePath = text;
			return text;
		}
	}

	internal string Filename
	{
		get
		{
			if (!string.IsNullOrEmpty(RelativePath))
			{
				return RelativePath.Substring(RelativePath.LastIndexOf("/", StringComparison.Ordinal) + 1);
			}
			return null;
		}
	}

	internal bool IsRoot
	{
		get
		{
			if (ItemId == VroomSPConstants.RootFolderId)
			{
				return string.IsNullOrEmpty(RelativePath);
			}
			return false;
		}
	}

	public ItemKey(Guid itemId)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemId, "itemId");
		ItemId = itemId;
	}

	public ItemKey(ISpecialKey specialKey)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)specialKey, "specialKey");
		this.specialKey = specialKey;
	}

	internal ItemKey GetParentItemKey()
	{
		if (cachedParentItemKey != null)
		{
			return cachedParentItemKey;
		}
		if (string.IsNullOrEmpty(RelativePath))
		{
			throw new ArgumentException("You cannot get a parent ItemKey for an ItemKey that has no RelativePath.");
		}
		int num = RelativePath.LastIndexOf('/');
		string pathValue = ((num >= 0) ? RelativePath.Substring(0, num) : null);
		cachedParentItemKey = new ItemKey(ItemId)
		{
			PathKey = new PathKey(pathValue)
		};
		return cachedParentItemKey;
	}

	private void ClearCaches()
	{
		cachedParentItemKey = null;
		cachedRelativePath = null;
	}
}
