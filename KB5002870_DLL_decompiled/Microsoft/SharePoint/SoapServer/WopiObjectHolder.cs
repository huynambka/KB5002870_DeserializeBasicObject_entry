using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class WopiObjectHolder : IDisposable
{
	private SPFolder _folder;

	private SPFile _file;

	public SPSite _site;

	private SPWeb _web;

	private bool _disposed;

	private bool _isFolder;

	private bool _isAttachment;

	private bool suppressLinksToStore;

	private bool _disposeSiteAndWeb;

	internal SPFile File
	{
		get
		{
			if (_isFolder)
			{
				throw new ArgumentException("accessed SPFile instead of SPFolder");
			}
			if (_disposed)
			{
				throw new ObjectDisposedException(null);
			}
			return _file;
		}
	}

	internal SPFolder Folder
	{
		get
		{
			if (!_isFolder)
			{
				throw new ArgumentException("accessed SPFolder instead of SPFile");
			}
			if (_disposed)
			{
				throw new ObjectDisposedException(null);
			}
			return _folder;
		}
	}

	internal SPWeb Web
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(null);
			}
			return _web;
		}
	}

	internal SPSite Site
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(null);
			}
			return _site;
		}
	}

	internal bool IsAttachment
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(null);
			}
			return _isAttachment;
		}
	}

	internal bool SuppressLinksToStore
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(null);
			}
			return suppressLinksToStore;
		}
	}

	public WopiPermissions Permissions { get; private set; }

	internal WopiTokenContext TokenContext { get; private set; }

	public WopiObjectHolder(SPSite site, SPWeb web, SPFile file, WopiPermissions perms, WopiTokenContext tokenContext, bool disposeSiteAndWeb)
	{
		_site = site;
		_web = web;
		_file = file;
		_disposed = false;
		_isFolder = false;
		Permissions = perms;
		TokenContext = tokenContext;
		_disposeSiteAndWeb = disposeSiteAndWeb;
		web.Request.IsAttachment(file.ServerRelativeUrl, ref _isAttachment);
	}

	public WopiObjectHolder(SPSite site, SPWeb web, SPFolder folder, WopiPermissions perms, WopiTokenContext tokenContext, bool disposeSiteAndWeb)
	{
		_site = site;
		_web = web;
		_folder = folder;
		_disposed = false;
		_isFolder = true;
		Permissions = perms;
		TokenContext = tokenContext;
		_disposeSiteAndWeb = disposeSiteAndWeb;
		_isAttachment = false;
	}

	private void setShadowObjectProperty()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			suppressLinksToStore = false;
			if (Site != null)
			{
				SPWeb val = ((_web == null || !_web.IsRootWeb) ? Site.RootWeb : _web);
				suppressLinksToStore = val.AllProperties.ContainsKey("ShadowTenant");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3483089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - could not read the Shadow property from the web property bag. Exception: {0}", new object[1] { ex });
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		if (_disposeSiteAndWeb)
		{
			if (_site != null)
			{
				_site.Dispose();
			}
			if (_web != null)
			{
				_web.Dispose();
			}
		}
		_disposed = true;
		GC.SuppressFinalize(this);
		_site = null;
		_web = null;
		_file = null;
		_folder = null;
	}
}
