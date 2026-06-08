using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal class ProjectItem : IProjectItem
{
	protected WebApplication _webApplication;

	protected IFPACWebProjectItem _fpacWebProjectItem;

	string IProjectItem.AppRelativeUrl
	{
		get
		{
			try
			{
				return _fpacWebProjectItem.AppRelativeUrl();
			}
			catch
			{
				return null;
			}
		}
	}

	string IProjectItem.Name
	{
		get
		{
			try
			{
				return _fpacWebProjectItem.Name();
			}
			catch
			{
				return null;
			}
		}
	}

	IProjectItem IProjectItem.Parent
	{
		get
		{
			try
			{
				IFPACWebProjectItem iFPACWebProjectItem = _fpacWebProjectItem.Parent();
				IProjectItem projectItem = null;
				return (!(iFPACWebProjectItem is IFPACWebFolderProjectItem)) ? ((ProjectItem)new DocumentProjectItem(_webApplication, iFPACWebProjectItem)) : ((ProjectItem)new FolderProjectItem(_webApplication, iFPACWebProjectItem));
			}
			catch
			{
				return null;
			}
		}
	}

	string IProjectItem.PhysicalPath
	{
		get
		{
			try
			{
				return _fpacWebProjectItem.PhysicalPath(bRefresh: true);
			}
			catch
			{
				return string.Empty;
			}
		}
	}

	public ProjectItem(WebApplication webApplication, IFPACWebProjectItem fpacWebProjectItem)
	{
		_webApplication = webApplication;
		_fpacWebProjectItem = fpacWebProjectItem;
	}

	public virtual void Dispose()
	{
		_fpacWebProjectItem = null;
	}
}
