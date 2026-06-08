using System;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design.Server;

internal class ServerProjectItem : IFPACWebProjectItem
{
	protected IServerWebProjectItem _item;

	protected ServerWebApplication _webApplication;

	internal ServerProjectItem(ServerWebApplication webApplication, IServerWebProjectItem item)
	{
		_webApplication = webApplication;
		_item = item;
	}

	string IFPACWebProjectItem.Name()
	{
		return _item.Name;
	}

	IFPACWebProjectItem IFPACWebProjectItem.Parent()
	{
		return _webApplication.CreateFPACProjectItem(_item.Parent);
	}

	string IFPACWebProjectItem.AppRelativeUrl()
	{
		return _item.AppRelativeUrl;
	}

	string IFPACWebProjectItem.PhysicalPath(bool bRefresh)
	{
		throw new NotSupportedException();
	}

	string IFPACWebProjectItem.Contents()
	{
		return _item.Contents;
	}

	void IFPACWebProjectItem.Open()
	{
		if (!_webApplication.InteractiveMode)
		{
			throw new InvalidOperationException();
		}
		object[] parameters = new object[1] { _item.AppRelativeUrl };
		_webApplication.WriteResponseMethod("OpenProjectItem", parameters);
	}

	IFPACItemTypeResolutionService IFPACWebProjectItem.GetTypeResolutionService()
	{
		return _webApplication.Document.TypeResolutionService;
	}
}
