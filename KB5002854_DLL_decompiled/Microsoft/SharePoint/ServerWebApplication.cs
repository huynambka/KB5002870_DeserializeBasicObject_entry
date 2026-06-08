using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ServerWebApplication : IServerWebApplication, IServerNestableWebApplication
{
	private SPWeb _spWeb;

	private SPLimitedWebPartManager _limitedManager;

	private Uri _pageUri;

	private ServerWebFolder _rootFolder;

	private Configuration configuration;

	private SPLimitedWebPartManager LimitedManager
	{
		get
		{
			if (_limitedManager == null)
			{
				if (_pageUri == null)
				{
					SPWebPartManager sPWebPartManager = new SPWebPartManager();
					_limitedManager = sPWebPartManager.LimitedWebPartManager;
				}
				else
				{
					SPWeb sPWeb = _spWeb.Site.OpenWeb();
					if (_spWeb.AllowUnsafeUpdates)
					{
						sPWeb.AllowUnsafeUpdates = _spWeb.AllowUnsafeUpdates;
					}
					long bytes;
					SPWebPartManager webPartManagerInternal = sPWeb.GetWebPartManagerInternal(_pageUri, 0, PageView.Shared, forRender: false, includeHidden: true, out bytes);
					if (webPartManagerInternal != null)
					{
						_limitedManager = webPartManagerInternal.LimitedWebPartManager;
					}
				}
			}
			return _limitedManager;
		}
	}

	IServerWebFolderProjectItem IServerWebApplication.RootFolder => (IServerWebFolderProjectItem)(object)_rootFolder;

	string IServerWebApplication.WebUrl => _spWeb.Url;

	internal ServerWebApplication(SPWeb web)
		: this(web, null, null)
	{
	}

	internal ServerWebApplication(SPWeb web, SPLimitedWebPartManager limitedManager, Uri pageUri)
	{
		_spWeb = web;
		_limitedManager = limitedManager;
		_pageUri = ((_spWeb == null || pageUri == null) ? pageUri : _spWeb.GetFullUrlFromUrl(pageUri.AbsolutePath));
		_rootFolder = new ServerWebFolder(_spWeb.RootFolder, null);
		DesignerOverrides.Initialize();
	}

	IServerWebProjectItem IServerWebApplication.GetProjectItemFromUrl(string url)
	{
		try
		{
			IServerWebProjectItem val = ServerWebFileFromFileSystem.Create(url);
			if (val != null)
			{
				return val;
			}
			SPFile file = _spWeb.GetFile(url);
			if (file != null && file.Exists)
			{
				return (IServerWebProjectItem)(object)new ServerWebFile(file, null);
			}
			SPFolder folder = _spWeb.GetFolder(url);
			if (folder != null && folder.Exists)
			{
				return (IServerWebProjectItem)(object)new ServerWebFolder(folder, null);
			}
		}
		catch (ArgumentException)
		{
		}
		return null;
	}

	bool IServerWebApplication.IsTypeAllowRemoteDesigner(Type type)
	{
		return ((SPContext.Current == null) ? null : SPContext.Current.Web)?.SafeControls.ControlAllowRemoteDesigner(type) ?? false;
	}

	void IServerWebApplication.CheckTypeForSafeControls(Type controlType)
	{
		if (_spWeb != null && controlType != null)
		{
			string unsafeErrorMessage = null;
			if (!_spWeb.SafeControls.IsSafeControl(_spWeb.IsAppWeb, controlType, out unsafeErrorMessage))
			{
				throw new SafeControls.UnsafeControlException(unsafeErrorMessage);
			}
		}
	}

	bool IServerWebApplication.CheckMarkupForSafeControls(string controlMarkup, RegisterDirectiveManager registerDirectiveManager)
	{
		return ((IServerNestableWebApplication)this).CheckMarkupForSafeControls(controlMarkup, registerDirectiveManager, false);
	}

	bool IServerNestableWebApplication.CheckMarkupForSafeControls(string controlMarkup, RegisterDirectiveManager registerDirectiveManager, bool blockPropertyTraversal)
	{
		if (_spWeb != null)
		{
			EditingPageParser.VerifyControlOnSafeList(controlMarkup, registerDirectiveManager, _spWeb, blockServerSideIncludes: true, blockPropertyTraversal);
			return true;
		}
		return false;
	}

	IDisposable IServerWebApplication.AddAllowUnsafeControlsOverride()
	{
		return new AllowUnsafeControlsOverride();
	}

	bool IServerWebApplication.IsUserControlAllowRemoteDesigner(string path)
	{
		SPWeb sPWeb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
		if (sPWeb != null)
		{
			string text = path;
			if (text.StartsWith("~"))
			{
				text = text.Substring(1);
			}
			return sPWeb.SafeControls.AllowRemoteDesigner(text);
		}
		return false;
	}

	void IServerWebApplication.SetDesignerContext(string pageUrl)
	{
		if (_spWeb != null && !string.IsNullOrEmpty(pageUrl) && !pageUrl.StartsWith("unsaved://"))
		{
			Uri fullUrlFromUrl = _spWeb.GetFullUrlFromUrl(pageUrl);
			if (!(fullUrlFromUrl != null) || (!(_pageUri == null) && _pageUri.Equals(fullUrlFromUrl)))
			{
				return;
			}
			_pageUri = fullUrlFromUrl;
			_limitedManager = null;
			try
			{
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(_spWeb, pageUrl);
				}
				return;
			}
			catch
			{
				return;
			}
		}
		_pageUri = null;
		_limitedManager = null;
		if (_spWeb != null && SPContext.Current != null)
		{
			SPContext.Current.SetDesignTimeContext(_spWeb, null);
		}
	}

	Configuration IServerWebApplication.OpenWebConfiguration()
	{
		if (configuration == null)
		{
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					configuration = WebConfigurationManager.OpenWebConfiguration("/");
				});
			}
			catch
			{
			}
		}
		return configuration;
	}

	private string GetResourceFileName(string classKey)
	{
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		string text = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.resx", new object[2] { classKey, currentUICulture.Name }));
		if (!File.Exists(text))
		{
			currentUICulture = currentUICulture.Parent;
			text = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.{1}.ResX", new object[2] { classKey, currentUICulture.Name }));
			if (!File.Exists(text))
			{
				text = HttpContext.Current.Server.MapPath(string.Format(CultureInfo.InvariantCulture, "/App_GlobalResources/{0}.ResX", new object[1] { classKey }));
			}
		}
		return text;
	}

	IResourceReader IServerWebApplication.GetResourceReader(string classKey)
	{
		IResourceReader resourceReader = null;
		try
		{
			SecurityContext.RunAsProcess(delegate
			{
				string resourceFileName = GetResourceFileName(classKey);
				if (File.Exists(resourceFileName))
				{
					string fileContents = null;
					using (StreamReader streamReader = new StreamReader(resourceFileName))
					{
						fileContents = streamReader.ReadToEnd();
					}
					resourceReader = ResXResourceReader.FromFileContents(fileContents);
				}
			});
		}
		catch
		{
		}
		return resourceReader;
	}

	DateTime IServerWebApplication.GetResourceModifiedTime(string classKey)
	{
		DateTime time = DateTime.MinValue;
		try
		{
			SecurityContext.RunAsProcess(delegate
			{
				time = File.GetLastWriteTime(GetResourceFileName(classKey));
			});
		}
		catch
		{
		}
		return time;
	}

	string IServerWebApplication.GetPreviewsForEditableRegion(Uri pageUri, string editableRegionText, IServerDocumentDesigner serverDocumentDesigner)
	{
		EditingPageParser editingPageParser = ((LimitedManager == null) ? new EditingPageParser(pageUri, editableRegionText, _spWeb) : new EditingPageParser(pageUri, editableRegionText, _spWeb, LimitedManager, SPBehaviorInternal.Version3));
		IServerDocumentDesigner val = null;
		string empty = string.Empty;
		try
		{
			val = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, _spWeb, pageUri.AbsolutePath, null, MarkupOption.PropertiesOnly, (IServerWebApplication)(object)this);
			return editingPageParser.RenderForEdit(val, serverDocumentDesigner, ParseLevel.Inner);
		}
		finally
		{
			if (val != null)
			{
				val.Destroy();
			}
		}
	}
}
