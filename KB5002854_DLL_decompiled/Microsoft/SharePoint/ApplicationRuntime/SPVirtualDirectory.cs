using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Hosting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPVirtualDirectory : VirtualDirectory
{
	private SPFolder _folder;

	private SPResourcePath _virtualPath;

	private bool _exists;

	private bool _initialized;

	public override IEnumerable Directories
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			object[] array = null;
			EnsureSPFolder(throwIfDontExist: true);
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			if (virtualPathProvider != null)
			{
				array = new object[_folder.SubFolders.Count];
				int num = 0;
				foreach (SPFolder subFolder in _folder.SubFolders)
				{
					array[num] = virtualPathProvider.GetDirectory(subFolder.ServerRelativeUrl);
					num++;
				}
			}
			else
			{
				array = new object[0];
			}
			return array;
		}
	}

	public override IEnumerable Files
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			object[] array = null;
			EnsureSPFolder(throwIfDontExist: true);
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			if (virtualPathProvider != null)
			{
				array = new object[_folder.Files.Count];
				int num = 0;
				foreach (SPFile file in _folder.Files)
				{
					array[num] = virtualPathProvider.GetFile(file.ServerRelativeUrl);
					num++;
				}
			}
			else
			{
				array = new object[0];
			}
			return array;
		}
	}

	public override IEnumerable Children
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			object[] array = null;
			EnsureSPFolder(throwIfDontExist: true);
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			if (virtualPathProvider != null)
			{
				array = new object[_folder.SubFolders.Count + _folder.Files.Count];
				int num = 0;
				foreach (SPFolder subFolder in _folder.SubFolders)
				{
					array[num] = virtualPathProvider.GetDirectory(subFolder.ServerRelativeUrl);
					num++;
				}
				foreach (SPFile file in _folder.Files)
				{
					array[num] = virtualPathProvider.GetFile(file.ServerRelativeUrl);
					num++;
				}
			}
			else
			{
				array = new object[0];
			}
			return array;
		}
	}

	internal bool Exists
	{
		get
		{
			EnsureSPFolder(throwIfDontExist: false);
			return _exists;
		}
	}

	public SPVirtualDirectory(string virtualPath)
		: base(virtualPath)
	{
		_virtualPath = SPResourcePath.FromDecodedUrl(virtualPath);
	}

	internal static bool DirectoryExists(string virtualPath)
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(current, allowCreate: true);
		if (requestData != null)
		{
			result = requestData.DirectoryExists(current, virtualPath);
		}
		return result;
	}

	internal static SPVirtualDirectory GetDirectory(string virtualPath)
	{
		HttpContext current = HttpContext.Current;
		SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(current, allowCreate: true);
		if (requestData == null)
		{
			string message = SPResource.GetString("DirectoryNotFoundExceptionMessage", virtualPath);
			throw new DirectoryNotFoundException(message);
		}
		return requestData.GetDirectory(current, virtualPath);
	}

	internal void EnsureSPFolder(bool throwIfDontExist)
	{
		if (!_initialized)
		{
			_initialized = true;
			_exists = false;
			if (!_virtualPath.DecodedUrl.EndsWith("/app_localresources", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					SecurityContext securityContext = null;
					HttpContext current = HttpContext.Current;
					SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(current, allowCreate: true);
					if (requestData == null)
					{
						string message = SPResource.GetString("DirectoryNotFoundExceptionMessage", _virtualPath);
						throw new DirectoryNotFoundException(message);
					}
					try
					{
						securityContext = SecurityContext.Impersonate(requestData.UserToken);
						SPWeb sPWeb = new SPWeb(requestData.GetSiteForRequestFile(), _virtualPath, bExactWebUrl: false);
						_folder = sPWeb.GetFolder(_virtualPath);
						if (_folder != null)
						{
							_exists = _folder.Exists;
						}
					}
					finally
					{
						securityContext?.Dispose();
					}
				}
				catch
				{
					throw;
				}
			}
		}
		if (!_exists && throwIfDontExist)
		{
			string message2 = SPResource.GetString("DirectoryNotFoundExceptionMessage", _virtualPath);
			throw new DirectoryNotFoundException(message2);
		}
	}
}
