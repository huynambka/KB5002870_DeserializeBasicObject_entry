using System;

namespace Microsoft.Office.Visio.Server;

internal class DiagramEntity
{
	private string tag;

	private DateTime lastModified;

	private TimeSpan maxCacheAge;

	private string owner;

	public string Tag
	{
		get
		{
			return tag;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			tag = value;
		}
	}

	public string Owner
	{
		get
		{
			return owner;
		}
		set
		{
			owner = value;
		}
	}

	public DateTime LastModified
	{
		get
		{
			return lastModified;
		}
		set
		{
			lastModified = value;
		}
	}

	public TimeSpan MaxCacheAge
	{
		get
		{
			return maxCacheAge;
		}
		set
		{
			maxCacheAge = value;
		}
	}

	internal DiagramEntity(string tag, string user)
	{
		Tag = tag;
		Owner = user;
	}

	internal bool CheckOwnership(string user)
	{
		return 0 == string.Compare(user, Owner, StringComparison.OrdinalIgnoreCase);
	}
}
