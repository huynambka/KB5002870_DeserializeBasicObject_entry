using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ExtensionCollection : IEnumerable<Extension>, IEnumerable
{
	private Content parent;

	private bool isInclusionList;

	private List<Extension> extensions;

	public Content Parent => parent;

	public bool IsInclusionList => isInclusionList;

	public int Count => extensions.Count;

	public Extension this[string ext]
	{
		get
		{
			ext = Extension.FixExtensionFormat(ext);
			foreach (Extension extension in extensions)
			{
				if (extension.FileExtension == ext)
				{
					return extension;
				}
			}
			ULS.SendTraceTag(1684813617u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Extension '{0}' not found.", ext);
			throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { ext }));
		}
	}

	internal ExtensionCollection(Content parent)
	{
		this.parent = parent;
		extensions = new List<Extension>();
		SearchObjectAccessChecker.CheckParentFarmRights(this.parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
		string[] array = null;
		isInclusionList = this.parent.SearchApplication.SearchApi.IsExtensionIncludeList();
		array = this.parent.SearchApplication.SearchApi.GetExtensionList();
		for (int i = 0; i < array.Length; i++)
		{
			extensions.Add(new Extension(this, array[i]));
		}
	}

	internal void Remove(Extension extension)
	{
		parent.SearchApplication.SearchApi.RemoveExtension(extension.FileExtension);
		extensions.Remove(extension);
	}

	IEnumerator<Extension> IEnumerable<Extension>.GetEnumerator()
	{
		return extensions.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return extensions.GetEnumerator();
	}

	public Extension Create(string extension)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		Extension extension2 = new Extension(this, extension);
		parent.SearchApplication.SearchApi.AddExtension(extension2.FileExtension);
		extensions.Add(extension2);
		return extension2;
	}

	public void Clear()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		parent.SearchApplication.SearchApi.ClearExtensionList();
		extensions.Clear();
	}

	public void SetIsInclusionList(bool isInclude)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(parent.SearchApplication, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		parent.SearchApplication.SearchApi.SetIsExtensionIncludeList(isInclude);
		isInclusionList = isInclude;
	}
}
