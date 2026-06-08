using System;
using System.IO;
using System.Web;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ServerWebFileFromFileSystem : IServerWebProjectItem
{
	private string _originalUrl;

	private string _physicalPath;

	private string _name;

	string IServerWebProjectItem.Name => _name;

	IServerWebProjectItem IServerWebProjectItem.Parent => null;

	string IServerWebProjectItem.AppRelativeUrl => _originalUrl;

	string IServerWebProjectItem.Contents
	{
		get
		{
			string text = null;
			using StreamReader streamReader = new StreamReader(File.OpenRead(_physicalPath));
			return streamReader.ReadToEnd();
		}
	}

	private ServerWebFileFromFileSystem(string originalUrl, string physicalPath)
	{
		_originalUrl = originalUrl;
		_physicalPath = physicalPath;
		int num = _originalUrl.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num >= 0)
		{
			_name = _originalUrl.Substring(num + 1);
		}
		else
		{
			_name = _originalUrl;
		}
	}

	internal static IServerWebProjectItem Create(string url)
	{
		if (url.StartsWith("_controltemplates/", StringComparison.OrdinalIgnoreCase) && url.EndsWith(".ascx"))
		{
			string text = HttpContext.Current.Server.MapPath("/" + url);
			if (File.Exists(text))
			{
				return (IServerWebProjectItem)(object)new ServerWebFileFromFileSystem(url, text);
			}
		}
		return null;
	}
}
