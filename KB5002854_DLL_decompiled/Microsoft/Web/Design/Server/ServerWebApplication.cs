using System;
using System.Collections;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Web;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design.Server;

internal sealed class ServerWebApplication : IFPACWebApplication, ITypeApplication
{
	private const string WEB_CONFIG_KEY = "~configurl/web.config";

	private IServerWebApplication _webApplication;

	private ServerDocument _document;

	private Hashtable _projectItems = new Hashtable();

	internal bool InteractiveMode => ((IServerDocumentDesigner)_document).InteractiveMode;

	internal ServerDocument Document => _document;

	internal ServerWebApplication(IServerWebApplication webApplication, ServerDocument document)
	{
		_webApplication = webApplication;
		_document = document;
	}

	internal IFPACWebProjectItem CreateFPACProjectItem(object item)
	{
		IFPACWebProjectItem iFPACWebProjectItem = null;
		IServerWebProjectItem serverWebProjectItem = item as IServerWebProjectItem;
		if (serverWebProjectItem != null)
		{
			iFPACWebProjectItem = _projectItems[serverWebProjectItem.AppRelativeUrl] as IFPACWebProjectItem;
			if (iFPACWebProjectItem != null)
			{
				return iFPACWebProjectItem;
			}
		}
		if (item is IServerWebFolderProjectItem item2)
		{
			iFPACWebProjectItem = new ServerFolderProjectItem(this, item2);
		}
		else if (serverWebProjectItem != null)
		{
			iFPACWebProjectItem = new ServerProjectItem(this, serverWebProjectItem);
		}
		if (iFPACWebProjectItem != null)
		{
			_projectItems[iFPACWebProjectItem.AppRelativeUrl()] = iFPACWebProjectItem;
		}
		return iFPACWebProjectItem;
	}

	internal IFPACWebProjectItem AddDocument(IFPACWebProjectItem folder, string pszName, byte[] pbContent, ArrayList newChildren)
	{
		if (!InteractiveMode)
		{
			throw new InvalidOperationException();
		}
		object[] parameters = new object[3]
		{
			folder.Name(),
			pszName,
			pbContent
		};
		WriteResponseMethod("AddDocument", parameters);
		IFPACWebProjectItem iFPACWebProjectItem = new NewServerProjectItem(this, pszName, folder, pbContent);
		_projectItems[iFPACWebProjectItem.AppRelativeUrl()] = iFPACWebProjectItem;
		newChildren.Add(iFPACWebProjectItem);
		return iFPACWebProjectItem;
	}

	internal IFPACWebFolderProjectItem AddFolder(IFPACWebProjectItem folder, string pszName, ArrayList newChildren)
	{
		if (!InteractiveMode)
		{
			throw new InvalidOperationException();
		}
		object[] parameters = new object[2]
		{
			folder.Name(),
			pszName
		};
		WriteResponseMethod("AddFolder", parameters);
		IFPACWebProjectItem iFPACWebProjectItem = new NewServerFolderProjectItem(this, pszName, folder);
		_projectItems[iFPACWebProjectItem.AppRelativeUrl()] = iFPACWebProjectItem;
		newChildren.Add(iFPACWebProjectItem);
		return (IFPACWebFolderProjectItem)iFPACWebProjectItem;
	}

	internal Configuration OpenWebConfiguration()
	{
		if (_webApplication != null)
		{
			return _webApplication.OpenWebConfiguration();
		}
		return null;
	}

	internal IResourceReader GetResourceReader(string fileName)
	{
		if (_webApplication != null)
		{
			return _webApplication.GetResourceReader(fileName);
		}
		return null;
	}

	public void CheckTypeForSafeControls(Type controlType)
	{
		if (_webApplication != null)
		{
			_webApplication.CheckTypeForSafeControls(controlType);
		}
	}

	internal bool CheckMarkupForSafeControls(string controlMarkup, RegisterDirectiveManager registerDirectiveManager, bool blockPropertyTraversal = false)
	{
		if (_webApplication != null)
		{
			if (blockPropertyTraversal)
			{
				return ((IServerNestableWebApplication)_webApplication).CheckMarkupForSafeControls(controlMarkup, registerDirectiveManager, blockPropertyTraversal);
			}
			return _webApplication.CheckMarkupForSafeControls(controlMarkup, registerDirectiveManager);
		}
		return true;
	}

	internal DateTime GetResourceDateTime(string fileName)
	{
		if (_webApplication != null)
		{
			return _webApplication.GetResourceModifiedTime(fileName);
		}
		return DateTime.MinValue;
	}

	internal string GetPreviewsForEditableRegion(Uri pageUri, string editableRegionText, IServerDocumentDesigner serverDocumentDesigner)
	{
		if (_webApplication != null)
		{
			return _webApplication.GetPreviewsForEditableRegion(pageUri, editableRegionText, serverDocumentDesigner);
		}
		return editableRegionText;
	}

	internal void SetDesignerContext(string pageUrl)
	{
		if (_webApplication != null && !string.IsNullOrEmpty(pageUrl))
		{
			_webApplication.SetDesignerContext(pageUrl);
		}
	}

	bool ITypeApplication.IsTypeAllowRemoteDesigner(Type type)
	{
		if (_webApplication != null)
		{
			return _webApplication.IsTypeAllowRemoteDesigner(type);
		}
		return false;
	}

	bool ITypeApplication.IsUserControlAllowRemoteDesigner(string src)
	{
		if (_webApplication != null)
		{
			return _webApplication.IsUserControlAllowRemoteDesigner(src);
		}
		return false;
	}

	IFPACWebProjectItem IFPACWebApplication.RootProjectItem()
	{
		if (_projectItems[""] is IFPACWebProjectItem result)
		{
			return result;
		}
		if (_webApplication != null)
		{
			return CreateFPACProjectItem(_webApplication.RootFolder);
		}
		NewServerFolderProjectItem newServerFolderProjectItem = new NewServerFolderProjectItem(this, "/", null);
		_projectItems[""] = newServerFolderProjectItem;
		return newServerFolderProjectItem;
	}

	IFPACWebProjectItem IFPACWebApplication.AddDocument(IFPACWebFolderProjectItem pFolderProjectItem, string pszName, byte[] pbContent, int lContent)
	{
		return pFolderProjectItem.AddDocument(pszName, pbContent, lContent);
	}

	IFPACWebFolderProjectItem IFPACWebApplication.AddFolder(IFPACWebFolderProjectItem pFolderProjectItem, string pszName)
	{
		return pFolderProjectItem.AddFolder(pszName);
	}

	IFPACWebProjectItem IFPACWebApplication.GetProjectItemFromUrl(string pszUrl)
	{
		if (_projectItems[pszUrl] is IFPACWebProjectItem result)
		{
			return result;
		}
		if (_webApplication != null)
		{
			return CreateFPACProjectItem(_webApplication.GetProjectItemFromUrl(pszUrl));
		}
		if (pszUrl == ((IWebDocument)_document).GetAppRelativeUrl())
		{
			NewServerProjectItem newServerProjectItem = new NewServerProjectItem(this, pszUrl, ((IFPACWebApplication)this).RootProjectItem(), new byte[0]);
			_projectItems[pszUrl] = newServerProjectItem;
			return newServerProjectItem;
		}
		return null;
	}

	string IFPACWebApplication.GetCacheDirectory()
	{
		return GetHashCode().ToString(CultureInfo.InvariantCulture);
	}

	string IFPACWebApplication.GetUniqueFileInCacheDirectory()
	{
		throw new NotSupportedException();
	}

	string IFPACWebApplication.GetConfigFile(string pszPath, bool bIsWrite)
	{
		if (bIsWrite)
		{
			return null;
		}
		string path = HttpContext.Current.Server.MapPath("/web.config");
		if (!File.Exists(path))
		{
			return null;
		}
		return "~configurl/web.config";
	}

	string IFPACWebApplication.GetConfigContent(string pszFile, bool bIsWrite)
	{
		if (pszFile.Equals("~configurl/web.config"))
		{
			StreamReader streamReader = new StreamReader(File.OpenRead(HttpContext.Current.Server.MapPath("~/web.config")));
			return streamReader.ReadToEnd();
		}
		if (File.Exists(pszFile))
		{
			StreamReader streamReader2 = new StreamReader(File.OpenRead(pszFile));
			return streamReader2.ReadToEnd();
		}
		return string.Empty;
	}

	int IFPACWebApplication.GetWebConfigurationChangeStamp()
	{
		return 0;
	}

	void IFPACWebApplication.OnAfterConfigFileWrite(string pszFile, string pszConfigBuffer)
	{
		throw new NotSupportedException();
	}

	void IFPACWebApplication.Dispose()
	{
	}

	internal void WriteResponseMethod(string methodName, object[] parameters)
	{
		_document.WriteResponseMethod("(Web)", methodName, parameters);
	}

	internal IDisposable AddAlwaysBlockUnsafeControlOverride()
	{
		if (_webApplication != null)
		{
			return _webApplication.AddAllowUnsafeControlsOverride();
		}
		return null;
	}
}
