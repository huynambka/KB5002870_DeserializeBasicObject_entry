using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Extension
{
	private const int MaxExtensionLength = 15;

	private string extension;

	private ExtensionCollection parent;

	private bool hasBeenDeleted;

	public string FileExtension
	{
		get
		{
			ThrowIfDeleted();
			return extension;
		}
	}

	public ExtensionCollection Parent
	{
		get
		{
			ThrowIfDeleted();
			return parent;
		}
	}

	internal Extension(ExtensionCollection parent, string extension)
	{
		this.extension = FixExtensionFormat(extension);
		this.parent = parent;
	}

	private void ThrowIfDeleted()
	{
		if (hasBeenDeleted)
		{
			ULS.SendTraceTag(1684813434u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Extension '{0}' already deleted.", extension);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedExceptionMessage), new object[1] { extension }));
		}
	}

	internal static string FixExtensionFormat(string ext)
	{
		if (ext[0] == '.')
		{
			ext = ext.Substring(1);
		}
		if (ext.Length > 15)
		{
			ULS.SendTraceTag(1684813616u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "'{0}' is not a valid length for an extension.", ext);
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.TooLongMessage), new object[1] { 15 }));
		}
		return ext;
	}

	public void Delete()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent.Parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		ThrowIfDeleted();
		parent.Remove(this);
		hasBeenDeleted = true;
	}
}
