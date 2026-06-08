using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel.Design;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.Design;
using System.Windows.Forms;
using Microsoft.Web.Design.Interop;
using Microsoft.Win32;

namespace Microsoft.Web.Design;

internal class DesignTimeThemeService : IThemeResolutionService, IDisposable
{
	private const string RegisterTagPrefixString = "<%@ Register tagprefix=\"{0}\" Namespace=\"{1}\" Assembly=\"{2}\" %>";

	private const string RegisterTagPrefixCustomControlString = "<%@ Register tagprefix=\"{0}\" tagName=\"{1}\" src=\"{2}\" %>";

	private IWebDocument _document;

	private IDesignerHost _designerHost;

	private IDictionary _themeProviderCache;

	private string _globalThemePath;

	private string[] _availableThemes;

	private IDictionary _themes;

	private FileSystemWatcher _webAppThemeDirWatcher;

	private FileSystemWatcher _webAppThemeSubDirWatcher;

	private FileSystemWatcher _globalThemeDirWatcher;

	private string _configTheme;

	private Button _synchronizationControl;

	private bool _disposed;

	public string[] AvailableThemes
	{
		get
		{
			if (_availableThemes == null)
			{
				_availableThemes = new string[Themes.Count];
				Themes.Keys.CopyTo(_availableThemes, 0);
			}
			return _availableThemes;
		}
	}

	private string GlobalThemePath
	{
		get
		{
			if (_globalThemePath == null)
			{
				RegistryKey registryKey = null;
				RegistryKey registryKey2 = null;
				try
				{
					FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(typeof(HttpRuntime).Module.FullyQualifiedName);
					string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.0", new object[3] { versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart });
					string name = "Software\\Microsoft\\ASP.NET\\" + text.Substring(0, text.LastIndexOf('.') + 1) + "0";
					registryKey2 = Registry.LocalMachine.OpenSubKey(name);
					string empty = string.Empty;
					if (registryKey2 != null)
					{
						empty = (string)registryKey2.GetValue("Path");
					}
					else
					{
						string text2 = "v" + text.Substring(0, text.LastIndexOf('.'));
						registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\.NETFramework");
						string text3 = (string)registryKey.GetValue("InstallRoot");
						if (text3.EndsWith("\\"))
						{
							text3 = text3.Substring(0, text3.Length - 1);
						}
						empty = text3 + "\\" + text2;
					}
					_globalThemePath = empty + "\\asp.netclientfiles\\themes";
				}
				catch
				{
				}
				finally
				{
					registryKey2?.Close();
					registryKey?.Close();
				}
			}
			return _globalThemePath;
		}
	}

	internal IDictionary Themes
	{
		get
		{
			if (_themes == null)
			{
				_themes = new HybridDictionary(caseInsensitive: true);
				DirectoryInfo directoryInfo = new DirectoryInfo(GlobalThemePath);
				if (directoryInfo.Exists)
				{
					DirectoryInfo[] directories = directoryInfo.GetDirectories();
					for (int i = 0; i < directories.Length; i++)
					{
						_themes[directories[i].Name] = GetThemeDataFromDirectory(directories[i]);
					}
				}
				IWebApplication webApplication = (IWebApplication)_designerHost.GetService(typeof(IWebApplication));
				if (webApplication != null && webApplication.GetProjectItemFromUrl("~/App_Themes") is IFolderProjectItem folderProjectItem)
				{
					foreach (IProjectItem child in folderProjectItem.Children)
					{
						try
						{
							StringBuilder stringBuilder = new StringBuilder();
							RegisterTagDirectives(stringBuilder);
							ArrayList arrayList = new ArrayList();
							if (child is IFolderProjectItem folderProjectItem2)
							{
								foreach (IProjectItem child2 in folderProjectItem2.Children)
								{
									if (!(child2 is IDocumentProjectItem documentProjectItem))
									{
										continue;
									}
									try
									{
										string text = Path.GetExtension(child2.Name).ToLower(CultureInfo.CurrentCulture);
										if (text.Equals(".skin"))
										{
											StreamReader streamReader = new StreamReader(documentProjectItem.GetContents());
											try
											{
												stringBuilder.Append(streamReader.ReadToEnd());
											}
											finally
											{
												streamReader.Close();
											}
										}
										else if (text.Equals(".css"))
										{
											arrayList.Add(child2.PhysicalPath);
										}
									}
									catch
									{
									}
								}
							}
							_themes[child.Name] = new ThemeData(child.Name, child.PhysicalPath, stringBuilder.ToString(), (string[])arrayList.ToArray(typeof(string)));
						}
						catch
						{
						}
					}
				}
				EnsureFileSystemWatchers();
			}
			return _themes;
		}
	}

	public DesignTimeThemeService(IDesignerHost designerHost, IWebDocument document)
	{
		_designerHost = designerHost;
		_document = document;
		_themeProviderCache = new HybridDictionary(caseInsensitive: true);
		_disposed = false;
		_synchronizationControl = new Button();
		_synchronizationControl.CreateControl();
	}

	private void ClearCaches()
	{
		_themeProviderCache.Clear();
		_availableThemes = null;
		_themes = null;
	}

	public void Dispose(bool disposing)
	{
		_disposed = true;
		if (_globalThemeDirWatcher != null)
		{
			_globalThemeDirWatcher.Dispose();
			_globalThemeDirWatcher = null;
		}
		if (_webAppThemeSubDirWatcher != null)
		{
			_webAppThemeSubDirWatcher.Dispose();
			_webAppThemeSubDirWatcher = null;
		}
		if (_webAppThemeDirWatcher != null)
		{
			_webAppThemeDirWatcher.Dispose();
			_webAppThemeDirWatcher = null;
		}
		_designerHost = null;
	}

	public void Dispose()
	{
		Dispose(disposing: false);
	}

	private void EnsureFileSystemWatchers()
	{
		if (_webAppThemeDirWatcher == null)
		{
			IWebApplication webApplication = (IWebApplication)_designerHost.GetService(typeof(IWebApplication));
			if (webApplication != null && webApplication.GetProjectItemFromUrl("~/") is IFolderProjectItem folderProjectItem)
			{
				EnsureDirWatcher(ref _webAppThemeDirWatcher, ((IProjectItem)folderProjectItem).PhysicalPath, "App_Themes");
			}
		}
		if (_webAppThemeSubDirWatcher == null)
		{
			IWebApplication webApplication2 = (IWebApplication)_designerHost.GetService(typeof(IWebApplication));
			if (webApplication2 != null && webApplication2.GetProjectItemFromUrl("~/App_Themes") is IFolderProjectItem folderProjectItem2)
			{
				EnsureSubDirWatcher(ref _webAppThemeSubDirWatcher, ((IProjectItem)folderProjectItem2).PhysicalPath);
			}
		}
		if (_globalThemeDirWatcher == null)
		{
			EnsureSubDirWatcher(ref _globalThemeDirWatcher, GlobalThemePath);
		}
	}

	private void EnsureDirWatcher(ref FileSystemWatcher watcher, string rootPath, string dirName)
	{
		try
		{
			watcher = new FileSystemWatcher(rootPath, dirName);
			watcher.IncludeSubdirectories = false;
			watcher.Created += OnThemesDirPresenceModified;
			watcher.Deleted += OnThemesDirPresenceModified;
			watcher.Renamed += OnThemesDirPresenceModified;
			watcher.SynchronizingObject = _synchronizationControl;
			watcher.EnableRaisingEvents = true;
		}
		catch (ArgumentException)
		{
		}
	}

	private void EnsureSubDirWatcher(ref FileSystemWatcher watcher, string dirPath)
	{
		try
		{
			watcher = new FileSystemWatcher(dirPath);
			watcher.IncludeSubdirectories = true;
			watcher.Changed += OnThemesDirModified;
			watcher.Created += OnThemesDirModified;
			watcher.Deleted += OnThemesDirModified;
			watcher.Renamed += OnThemesDirModified;
			watcher.SynchronizingObject = _synchronizationControl;
			watcher.EnableRaisingEvents = true;
		}
		catch (ArgumentException)
		{
		}
	}

	public ThemeProvider[] GetAllThemeProviders()
	{
		ThemeProvider[] array = new ThemeProvider[AvailableThemes.Length];
		for (int i = 0; i < AvailableThemes.Length; i++)
		{
			array[i] = GetThemeProviderInternal(AvailableThemes[i]);
		}
		return array;
	}

	internal ThemeData GetThemeDataFromDirectory(DirectoryInfo dir)
	{
		FileInfo[] files = dir.GetFiles();
		StringBuilder stringBuilder = new StringBuilder();
		RegisterTagDirectives(stringBuilder);
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < files.Length; i++)
		{
			string text = files[i].Extension.ToLower(CultureInfo.CurrentCulture);
			if (text.Equals(".skin"))
			{
				StreamReader streamReader = new StreamReader(files[i].FullName);
				stringBuilder.Append(streamReader.ReadToEnd());
			}
			else if (text.Equals(".css"))
			{
				arrayList.Add(files[i].FullName);
			}
		}
		return new ThemeData(dir.Name, dir.FullName, stringBuilder.ToString(), (string[])arrayList.ToArray(typeof(string)));
	}

	public ThemeProvider GetStylesheetThemeProvider()
	{
		ThemeProvider result = null;
		string text = _document.GetPageAttribute("STYLESHEETTHEME");
		if (text == null)
		{
			if (_configTheme == null)
			{
				_configTheme = string.Empty;
				if (_designerHost.GetService(typeof(IWebApplication)) is IWebApplication webApplication)
				{
					Configuration configuration = webApplication.OpenWebConfiguration(isReadOnly: true);
					if (configuration != null)
					{
						PagesSection pagesSection = (PagesSection)configuration.GetSection("system.web/pages");
						if (pagesSection != null)
						{
							_configTheme = pagesSection.StyleSheetTheme;
						}
					}
				}
			}
			text = _configTheme;
		}
		if (!string.IsNullOrEmpty(text))
		{
			result = GetThemeProviderInternal(text);
		}
		return result;
	}

	public ThemeProvider GetThemeProvider()
	{
		ThemeProvider result = null;
		string text = _document.GetPageAttribute("THEME");
		if (text == null && _designerHost.GetService(typeof(IWebApplication)) is IWebApplication webApplication)
		{
			Configuration configuration = webApplication.OpenWebConfiguration(isReadOnly: true);
			if (configuration != null)
			{
				PagesSection pagesSection = (PagesSection)configuration.GetSection("system.web/pages");
				if (pagesSection != null)
				{
					text = pagesSection.Theme;
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			result = GetThemeProviderInternal(text);
		}
		return result;
	}

	private ThemeProvider GetThemeProviderInternal(string themeName)
	{
		ThemeProvider themeProvider = (ThemeProvider)_themeProviderCache[themeName];
		if (themeProvider == null && Themes[themeName] is ThemeData themeData)
		{
			themeProvider = new ThemeProvider(_designerHost, themeData.Name, themeData.ThemeDefinition, themeData.CssFiles, themeData.Path);
			_themeProviderCache[themeName] = themeProvider;
		}
		return themeProvider;
	}

	private void RegisterTagDirectives(StringBuilder theme)
	{
		if (!(_designerHost.GetService(typeof(IWebApplication)) is IWebApplication webApplication))
		{
			return;
		}
		Configuration configuration = webApplication.OpenWebConfiguration(isReadOnly: true);
		if (configuration == null)
		{
			return;
		}
		PagesSection pagesSection = (PagesSection)configuration.GetSection("system.web/pages");
		if (pagesSection == null)
		{
			return;
		}
		foreach (TagPrefixInfo control in pagesSection.Controls)
		{
			if (string.IsNullOrEmpty(control.TagName))
			{
				theme.Append(string.Format(CultureInfo.InvariantCulture, "<%@ Register tagprefix=\"{0}\" Namespace=\"{1}\" Assembly=\"{2}\" %>", new object[3] { control.TagPrefix, control.Namespace, control.Assembly }));
			}
			else
			{
				theme.Append(string.Format(CultureInfo.InvariantCulture, "<%@ Register tagprefix=\"{0}\" tagName=\"{1}\" src=\"{2}\" %>", new object[3] { control.TagPrefix, control.TagName, control.Source }));
			}
		}
	}

	public void ResetThemeProvider(string themeName)
	{
		_themeProviderCache.Remove(themeName);
	}

	private void OnThemesDirPresenceModified(object source, FileSystemEventArgs e)
	{
		if (!_disposed)
		{
			if (_webAppThemeSubDirWatcher != null)
			{
				_webAppThemeSubDirWatcher.Dispose();
				_webAppThemeSubDirWatcher = null;
			}
			EnsureFileSystemWatchers();
			OnThemesDirModified(source, e);
		}
	}

	private void OnThemesDirModified(object source, FileSystemEventArgs e)
	{
		if (!_disposed)
		{
			ClearCaches();
		}
	}

	ThemeProvider IThemeResolutionService.GetThemeProvider()
	{
		return GetThemeProvider();
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
	}
}
