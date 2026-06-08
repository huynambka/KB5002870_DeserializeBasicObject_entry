using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class SiteRestriction : IEnumerable
{
	private SiteRestrictionCollection parent;

	private string name;

	private List<SitePath> paths;

	private bool hasBeenDeleted;

	internal bool HasBeenDeleted => hasBeenDeleted;

	public SiteRestrictionCollection Parent
	{
		get
		{
			ThrowIfDeleted();
			return parent;
		}
	}

	public string Name
	{
		get
		{
			ThrowIfDeleted();
			return name;
		}
	}

	public SitePath[] Paths
	{
		get
		{
			ThrowIfDeleted();
			return paths.ToArray();
		}
	}

	public int Count
	{
		get
		{
			ThrowIfDeleted();
			return paths.Count;
		}
	}

	public SitePath this[string path]
	{
		get
		{
			ThrowIfDeleted();
			foreach (SitePath path2 in paths)
			{
				if (path2.Path == path)
				{
					return path2;
				}
			}
			ULS.SendTraceTag(1684813431u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site path rule '{0}' not found.", path);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { path }));
		}
	}

	internal SiteRestriction(SiteRestrictionCollection parent, string name)
	{
		this.parent = parent;
		this.name = name;
		paths = new List<SitePath>();
		hasBeenDeleted = false;
	}

	private void ThrowIfDeleted()
	{
		if (hasBeenDeleted)
		{
			ULS.SendTraceTag(1684813429u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site restriciton '{0}' already deleted.", name);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedExceptionMessage), new object[1] { name }));
		}
	}

	public void Delete()
	{
		ThrowIfDeleted();
		parent.Remove(this);
		hasBeenDeleted = true;
	}

	public SitePath Add(string path, string contentClass)
	{
		ThrowIfDeleted();
		path = parent.Parent.SearchApplication.SearchApi.AddSitePath(name, path, contentClass);
		SitePath sitePath = new SitePath(this, path, contentClass);
		paths.Add(sitePath);
		return sitePath;
	}

	public IEnumerator GetEnumerator()
	{
		ThrowIfDeleted();
		return paths.GetEnumerator();
	}

	internal void Remove(SitePath rule)
	{
		parent.Parent.SearchApplication.SearchApi.RemoveSitePath(name, rule.Path);
		paths.Remove(rule);
	}

	internal void AddPathRule(SitePath rule)
	{
		paths.Add(rule);
	}
}
