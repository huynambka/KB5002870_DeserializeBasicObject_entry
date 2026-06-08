using System;
using System.Text;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design.Server;

internal class NewServerProjectItem : IFPACWebProjectItem
{
	protected ServerWebApplication _webApplication;

	private string _name;

	private IFPACWebProjectItem _parent;

	private byte[] _contents;

	private string _appRelativeUrl;

	private string _contentsAsString;

	private string AppRelativeUrl
	{
		get
		{
			if (_appRelativeUrl == null)
			{
				_appRelativeUrl = new Uri(new Uri(_parent.AppRelativeUrl()), _name).ToString();
			}
			return _appRelativeUrl;
		}
	}

	internal NewServerProjectItem(ServerWebApplication webApplication, string name, IFPACWebProjectItem parent, byte[] contents)
	{
		_webApplication = webApplication;
		_name = name;
		_parent = parent;
		_contents = contents;
	}

	string IFPACWebProjectItem.Name()
	{
		return _name;
	}

	IFPACWebProjectItem IFPACWebProjectItem.Parent()
	{
		return _parent;
	}

	string IFPACWebProjectItem.AppRelativeUrl()
	{
		return AppRelativeUrl;
	}

	string IFPACWebProjectItem.PhysicalPath(bool bRefresh)
	{
		throw new NotSupportedException();
	}

	string IFPACWebProjectItem.Contents()
	{
		if (_contents != null && _contentsAsString == null)
		{
			_contentsAsString = Encoding.UTF8.GetString(_contents);
		}
		return _contentsAsString;
	}

	void IFPACWebProjectItem.Open()
	{
		if (!_webApplication.InteractiveMode)
		{
			throw new InvalidOperationException();
		}
		object[] parameters = new object[1] { AppRelativeUrl };
		_webApplication.WriteResponseMethod("OpenProjectItem", parameters);
	}

	IFPACItemTypeResolutionService IFPACWebProjectItem.GetTypeResolutionService()
	{
		return _webApplication.Document.TypeResolutionService;
	}
}
