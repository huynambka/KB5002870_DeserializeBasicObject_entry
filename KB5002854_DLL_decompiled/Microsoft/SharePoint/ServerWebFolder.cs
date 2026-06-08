using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ServerWebFolder : IServerWebFolderProjectItem, IServerWebProjectItem
{
	private SPFolder _spFolder;

	private ServerWebFolder _parent;

	internal SPFolder SPFolder => _spFolder;

	IServerWebProjectItemEnum IServerWebFolderProjectItem.Children => (IServerWebProjectItemEnum)(object)new ServerWebProjectItemEnum(this);

	string IServerWebProjectItem.Name => _spFolder.Name;

	IServerWebProjectItem IServerWebProjectItem.Parent
	{
		get
		{
			EnsureParentFolder();
			return (IServerWebProjectItem)(object)_parent;
		}
	}

	string IServerWebProjectItem.AppRelativeUrl => SPResourcePath.GetDecodedUrlOrDefault(_spFolder.Path);

	string IServerWebProjectItem.Contents => string.Empty;

	internal ServerWebFolder(SPFolder folder, ServerWebFolder parent)
	{
		_spFolder = folder;
		_parent = parent;
	}

	private void EnsureParentFolder()
	{
		if (_parent == null && _spFolder.ParentFolder != null)
		{
			_parent = new ServerWebFolder(_spFolder.ParentFolder, null);
		}
	}
}
