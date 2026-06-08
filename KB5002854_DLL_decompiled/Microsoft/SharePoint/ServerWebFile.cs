using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ServerWebFile : IServerWebProjectItem
{
	private SPFile _spFile;

	private ServerWebFolder _parent;

	string IServerWebProjectItem.Name => _spFile.Name;

	IServerWebProjectItem IServerWebProjectItem.Parent
	{
		get
		{
			EnsureParentFolder();
			return (IServerWebProjectItem)(object)_parent;
		}
	}

	string IServerWebProjectItem.AppRelativeUrl => SPResourcePath.GetDecodedUrlOrDefault(_spFile.Path);

	string IServerWebProjectItem.Contents
	{
		get
		{
			if (_spFile.ParentFolder == null || _spFile.ParentFolder.ParentWeb == null)
			{
				return string.Empty;
			}
			return _spFile.ParentFolder.ParentWeb.GetFileAsString(SPResourcePath.GetDecodedUrlOrDefault(_spFile.Path));
		}
	}

	internal ServerWebFile(SPFile file, ServerWebFolder parent)
	{
		_spFile = file;
		_parent = parent;
	}

	private void EnsureParentFolder()
	{
		if (_parent == null && _spFile.ParentFolder != null)
		{
			_parent = new ServerWebFolder(_spFile.ParentFolder, null);
		}
	}
}
