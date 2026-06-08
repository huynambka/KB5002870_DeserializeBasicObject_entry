using System.Collections;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design.Server;

internal class NewServerFolderProjectItem : NewServerProjectItem, IFPACWebFolderProjectItem
{
	private ArrayList _children;

	internal NewServerFolderProjectItem(ServerWebApplication webApplication, string name, IFPACWebProjectItem parent)
		: base(webApplication, name, parent, null)
	{
	}

	IFPACWebProjectItemEnum IFPACWebFolderProjectItem.Children()
	{
		return new ServerProjectItemEnum(_webApplication, null, _children);
	}

	IFPACWebProjectItem IFPACWebFolderProjectItem.AddDocument(string pszName, byte[] pbContent, int lContent)
	{
		if (_children == null)
		{
			_children = new ArrayList();
		}
		return _webApplication.AddDocument(this, pszName, pbContent, _children);
	}

	IFPACWebFolderProjectItem IFPACWebFolderProjectItem.AddFolder(string pszName)
	{
		if (_children == null)
		{
			_children = new ArrayList();
		}
		return _webApplication.AddFolder(this, pszName, _children);
	}
}
