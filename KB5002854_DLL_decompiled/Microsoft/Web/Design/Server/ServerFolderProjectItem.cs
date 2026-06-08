using System.Collections;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design.Server;

internal class ServerFolderProjectItem : ServerProjectItem, IFPACWebFolderProjectItem
{
	private ArrayList _newChildren;

	private IServerWebFolderProjectItem FolderItem => (IServerWebFolderProjectItem)_item;

	internal ServerFolderProjectItem(ServerWebApplication webApplication, IServerWebFolderProjectItem item)
		: base(webApplication, (IServerWebProjectItem)item)
	{
	}

	IFPACWebProjectItemEnum IFPACWebFolderProjectItem.Children()
	{
		return new ServerProjectItemEnum(_webApplication, FolderItem.Children, _newChildren);
	}

	IFPACWebProjectItem IFPACWebFolderProjectItem.AddDocument(string pszName, byte[] pbContent, int lContent)
	{
		if (_newChildren == null)
		{
			_newChildren = new ArrayList();
		}
		return _webApplication.AddDocument(this, pszName, pbContent, _newChildren);
	}

	IFPACWebFolderProjectItem IFPACWebFolderProjectItem.AddFolder(string pszName)
	{
		if (_newChildren == null)
		{
			_newChildren = new ArrayList();
		}
		return _webApplication.AddFolder(this, pszName, _newChildren);
	}
}
