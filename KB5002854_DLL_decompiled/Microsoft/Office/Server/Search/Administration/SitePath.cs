using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class SitePath
{
	private SiteRestriction parent;

	private string path;

	private string contentClass;

	private bool hasBeenDeleted;

	public SiteRestriction Parent
	{
		get
		{
			ThrowIfDeleted();
			return parent;
		}
	}

	public string Path
	{
		get
		{
			ThrowIfDeleted();
			return path;
		}
	}

	public string ContentClass
	{
		get
		{
			ThrowIfDeleted();
			return contentClass;
		}
	}

	internal SitePath(SiteRestriction parent, string path, string contentClass)
	{
		this.parent = parent;
		this.path = path;
		this.contentClass = contentClass;
		hasBeenDeleted = false;
	}

	private void ThrowIfDeleted()
	{
		if (hasBeenDeleted)
		{
			ULS.SendTraceTag(1684813432u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site path rule '{0}' already deleted.", path);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedExceptionMessage), new object[1] { path }));
		}
		if (parent.HasBeenDeleted)
		{
			ULS.SendTraceTag(1684813433u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Cannot remove site path rule '{0}' because site restriciton '{1}' has already been deleted.", path, parent.Name);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedExceptionMessage), new object[1] { parent.Name }));
		}
	}

	public void Delete()
	{
		ThrowIfDeleted();
		parent.Remove(this);
		hasBeenDeleted = true;
	}
}
