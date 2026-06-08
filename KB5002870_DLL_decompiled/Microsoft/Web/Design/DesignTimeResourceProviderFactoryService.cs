using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using Microsoft.Web.Design.Interop;
using Microsoft.Web.Design.ResourceClassNames;

namespace Microsoft.Web.Design;

internal class DesignTimeResourceProviderFactoryService : IDesignTimeResourceProviderFactoryService
{
	private const string APP_LOCALRESOURCES = "App_LocalResources";

	private const string APP_GLOBALRESOURCES = "App_GlobalResources";

	private DocumentDesigner _documentDesigner;

	private CultureInfo _cultureInfo = CultureInfo.InvariantCulture;

	private DefaultDesignTimeResourceProviderFactory _resFactory;

	private static Hashtable _cachedResourceProviderHash = new Hashtable();

	private static readonly Regex EvalRegex = new Regex("\\G\\s*<%\\s*\\$\\s*(?<expressionPrefix>.*):(?<code>.*)?%>\\s*\\z", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.Singleline | RegexOptions.CultureInvariant);

	internal IServiceProvider ServiceProvider => _documentDesigner.DesignerHost;

	protected virtual bool ReadOnlyResources => false;

	internal CultureInfo Culture
	{
		get
		{
			return _cultureInfo;
		}
		set
		{
			_cultureInfo = value;
		}
	}

	public DesignTimeResourceProviderFactoryService(DocumentDesigner documentDesigner)
	{
		_documentDesigner = documentDesigner;
	}

	internal IResourceProvider GetCachedGlobalResourceProvider(string classKey)
	{
		if (string.IsNullOrEmpty(classKey))
		{
			return null;
		}
		ResourceProviderCache resourceProviderCache = (ResourceProviderCache)_cachedResourceProviderHash[classKey];
		if (resourceProviderCache != null && ServiceProvider.GetService(typeof(IDesignTimeResourceService)) is IDesignTimeResourceService designTimeResourceService && resourceProviderCache.modifiedTime == designTimeResourceService.GetResourceDateTime(classKey, Thread.CurrentThread.CurrentUICulture))
		{
			return resourceProviderCache.resourceProvider;
		}
		return null;
	}

	internal void SetCachedGlobalResourceProvider(string classKey, IResourceProvider resourceProvider)
	{
		if (string.IsNullOrEmpty(classKey) || resourceProvider == null || !(ServiceProvider.GetService(typeof(IDesignTimeResourceService)) is IDesignTimeResourceService designTimeResourceService))
		{
			return;
		}
		lock (_cachedResourceProviderHash)
		{
			ResourceProviderCache resourceProviderCache = new ResourceProviderCache();
			resourceProviderCache.modifiedTime = designTimeResourceService.GetResourceDateTime(classKey, Thread.CurrentThread.CurrentUICulture);
			resourceProviderCache.resourceProvider = resourceProvider;
			_cachedResourceProviderHash[classKey] = resourceProviderCache;
		}
	}

	internal void GeneratePageResource()
	{
		IDesignTimeResourceWriter designTimeResourceWriter = null;
		try
		{
			DesignTimeResourceProviderFactory designTimeResourceProviderFactory = ControlDesigner.GetDesignTimeResourceProviderFactory(_documentDesigner.DesignerHost);
			designTimeResourceWriter = designTimeResourceProviderFactory.CreateDesignTimeLocalResourceWriter(_documentDesigner);
			if (designTimeResourceWriter == null)
			{
				throw new InvalidOperationException(SR.GetString(SR.Ids.NoResourceWriter, CultureInfo.CurrentUICulture));
			}
			if (designTimeResourceProviderFactory is DefaultDesignTimeResourceProviderFactory)
			{
				string resXFile = GetResXFile(null, create: true);
				if (resXFile == null)
				{
					throw new InvalidOperationException(SR.GetString(SR.Ids.NoResourceWriter, CultureInfo.CurrentUICulture));
				}
			}
			LocalizeTagAttributes(designTimeResourceWriter);
			_documentDesigner.Document.GetPageAttributes(out var attributeNames, out var attributeValues);
			LocalizePageDirectiveAttributes(attributeNames, attributeValues, designTimeResourceWriter);
			LocalizePageTitle(attributeNames, attributeValues, designTimeResourceWriter);
			designTimeResourceWriter.Generate();
			designTimeResourceWriter.Close();
			designTimeResourceWriter = null;
			UpdateResXFile();
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			if (designTimeResourceWriter != null)
			{
				designTimeResourceWriter.Close();
				designTimeResourceWriter = null;
			}
		}
	}

	public void Dispose()
	{
		_documentDesigner = null;
		_resFactory = null;
	}

	DesignTimeResourceProviderFactory IDesignTimeResourceProviderFactoryService.GetFactory()
	{
		if (_resFactory == null)
		{
			_resFactory = new DefaultDesignTimeResourceProviderFactory(this, ReadOnlyResources);
		}
		return _resFactory;
	}

	private static bool IsControlLocalizable(Control control)
	{
		IWebElement element = ElementDesigner.GetElement(control);
		if (element == null || control is ContentPlaceHolder)
		{
			return false;
		}
		int indexRegion = -1;
		ElementDesigner elementDesigner = ElementDesigner.GetElementDesigner(control);
		ElementDesigner elementDesigner2 = element.GetParentDesigner(out indexRegion) as ElementDesigner;
		ControlDesigner controlDesigner = ((elementDesigner2 == null) ? null : (elementDesigner2.Designer as ControlDesigner));
		if (elementDesigner == null || elementDesigner2 == null || indexRegion < 0 || elementDesigner2.Control == null || elementDesigner2.Control is ContentPlaceHolder || elementDesigner2.Control is Content || controlDesigner == null || !controlDesigner.ReadOnly)
		{
			return true;
		}
		return false;
	}

	private void LocalizeTagAttributes(IDesignTimeResourceWriter resWriter)
	{
		ComponentCollection allComponents = _documentDesigner.AllComponents;
		foreach (IComponent item in allComponents)
		{
			if (_documentDesigner.DesignerHost.GetDesigner(item) is ControlDesigner controlDesigner && IsControlLocalizable(item as Control))
			{
				controlDesigner.Localize(resWriter);
			}
		}
	}

	private bool GetMetaLocalizeValue(string val)
	{
		if (val != null && bool.TryParse(val, out var result))
		{
			return result;
		}
		return true;
	}

	private bool IsTitleLocalizable()
	{
		string extension = Path.GetExtension(_documentDesigner.Document.GetAbsoluteUrl());
		if (string.Compare("master", extension, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return false;
		}
		return true;
	}

	private string GetExplicitExpression(string expression)
	{
		string result = null;
		if (!string.IsNullOrEmpty(expression))
		{
			Match match = EvalRegex.Match(expression);
			if (match.Success && string.Compare("resources", match.Groups["expressionPrefix"].Value, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				result = match.Groups["code"].Value.Trim();
			}
		}
		return result;
	}

	private void LocalizeExplicitExpression(IDesignTimeResourceWriter resWriter, string expression, object expressionValue, string metaKey, string errMsg)
	{
		if (resWriter == null || expression == null || expressionValue == null)
		{
			return;
		}
		ResourceExpressionFields resourceExpressionFields = ResourceExpressionBuilder.ParseExpression(expression);
		string resourceKey = resourceExpressionFields.ResourceKey;
		if (resourceKey == null)
		{
			return;
		}
		IResourceProvider resourceProvider = _resFactory.CreateDesignTimeLocalResourceProvider(_documentDesigner);
		if (resourceProvider == null)
		{
			return;
		}
		object obj;
		if (metaKey != null)
		{
			obj = resourceProvider.GetObject(metaKey, Culture);
			if (obj != null)
			{
				throw new InvalidOperationException(errMsg);
			}
		}
		obj = resourceProvider.GetObject(resourceKey, Culture);
		if (obj == null)
		{
			resWriter.AddResource(resourceKey, expressionValue);
		}
	}

	private string GetPageAttribute(string[] names, string[] values, string name)
	{
		if (names != null && values != null && name != null)
		{
			for (int i = 0; i < names.Length; i++)
			{
				if (string.Compare(names[i], name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return values[i];
				}
			}
		}
		return null;
	}

	private void LocalizePageDirectiveAttributes(string[] attributeNames, string[] attributeValues, IDesignTimeResourceWriter resWriter)
	{
		if (attributeNames == null || attributeValues == null)
		{
			return;
		}
		string text = (GetMetaLocalizeValue(GetPageAttribute(attributeNames, attributeValues, "meta:localize")) ? GetPageAttribute(attributeNames, attributeValues, "meta:resourcekey") : null);
		for (int i = 0; i < attributeNames.Length; i++)
		{
			string text2 = attributeNames[i];
			string expression = attributeValues[i];
			if (string.Compare("title", text2, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				continue;
			}
			string explicitExpression = GetExplicitExpression(expression);
			if (explicitExpression != null)
			{
				string errMsg = string.Empty;
				if (!string.IsNullOrEmpty(text))
				{
					text = text + "." + text2;
					errMsg = string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.CannotHaveMultipleBoundEntries, CultureInfo.CurrentUICulture), new object[2] { text2, "Page Directive" });
				}
				LocalizeExplicitExpression(resWriter, explicitExpression, string.Empty, text, errMsg);
			}
		}
	}

	private void LocalizePageTitle(string[] attributeNames, string[] attributeValues, IDesignTimeResourceWriter resWriter)
	{
		if (!IsTitleLocalizable())
		{
			return;
		}
		bool metaLocalizeValue = GetMetaLocalizeValue(GetPageAttribute(attributeNames, attributeValues, "meta:localize"));
		string text = (metaLocalizeValue ? GetPageAttribute(attributeNames, attributeValues, "meta:resourcekey") : null);
		string text2 = GetPageAttribute(attributeNames, attributeValues, "title");
		string pageAttribute = GetPageAttribute(attributeNames, attributeValues, "uiculture");
		string pageAttribute2 = GetPageAttribute(attributeNames, attributeValues, "culture");
		bool flag = false;
		if (!string.IsNullOrEmpty(text2))
		{
			string explicitExpression = GetExplicitExpression(text2);
			if (explicitExpression != null)
			{
				string empty = string.Empty;
				string errMsg = string.Empty;
				empty = _documentDesigner.Document.GetTitleElementContent();
				if (empty == null)
				{
					empty = string.Empty;
				}
				if (!string.IsNullOrEmpty(text))
				{
					text += ".Title";
					errMsg = string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.CannotHaveMultipleBoundEntries, CultureInfo.CurrentUICulture), new object[2] { "Title", "Page Directive" });
				}
				LocalizeExplicitExpression(resWriter, explicitExpression, empty, text, errMsg);
				return;
			}
		}
		if (!metaLocalizeValue)
		{
			return;
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = _documentDesigner.Document.GetTitleElementContent();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = resWriter.CreateResourceKey(null, new Microsoft.Web.Design.ResourceClassNames.Page());
			flag = true;
		}
		if (text2 != null && !string.IsNullOrEmpty(text))
		{
			if (string.IsNullOrEmpty(pageAttribute2))
			{
				_documentDesigner.Document.SetPageAttribute("Culture", "auto");
			}
			if (string.IsNullOrEmpty(pageAttribute))
			{
				_documentDesigner.Document.SetPageAttribute("UICulture", "auto");
			}
			if (flag)
			{
				_documentDesigner.Document.SetPageAttribute("meta:resourceKey", text);
			}
			text += ".Title";
			resWriter.AddResource(text, (object)text2);
		}
	}

	internal IResourceReader GetResourceReader(string classKey)
	{
		throw new NotImplementedException();
	}

	internal IResourceWriter GetResourceWriter(string classKey)
	{
		if (classKey == null)
		{
			string resXFile = GetResXFile(classKey, create: true);
			if (!string.IsNullOrEmpty(resXFile))
			{
				return new ResXResourceWriter(resXFile);
			}
		}
		return null;
	}

	private IProjectItem GetResXProjectItem(string classKey, bool create)
	{
		IWebApplication webApplication = _documentDesigner.DesignerHost.GetService(typeof(IWebApplication)) as IWebApplication;
		IProjectItem projectItem = null;
		if (webApplication != null)
		{
			string text = null;
			string text2 = null;
			if (classKey != null)
			{
				text = "App_GlobalResources";
				text2 = classKey + ".resx";
				projectItem = webApplication.RootProjectItem;
			}
			else
			{
				string appRelativeUrl = _documentDesigner.Document.GetAppRelativeUrl();
				text = "App_LocalResources";
				projectItem = webApplication.GetProjectItemFromUrl(appRelativeUrl);
				if (projectItem != null)
				{
					text2 = projectItem.Name + Culture.Name + ".resx";
					projectItem = projectItem.Parent;
				}
			}
			if (projectItem != null && projectItem is IFolderProjectItem)
			{
				IProjectItem projectItem2 = GetProjectItem(projectItem as IFolderProjectItem, text, recursive: false);
				if (create && projectItem2 == null)
				{
					projectItem2 = ((IFolderProjectItem)projectItem).AddFolder(text) as IProjectItem;
				}
				projectItem = projectItem2;
			}
			if (projectItem != null && projectItem is IFolderProjectItem)
			{
				IProjectItem projectItem3 = GetProjectItem(projectItem as IFolderProjectItem, text2, recursive: true);
				if (create && projectItem3 == null)
				{
					projectItem3 = ((IFolderProjectItem)projectItem).AddDocument(text2, new byte[1]) as IProjectItem;
				}
				projectItem = projectItem3;
			}
		}
		return projectItem;
	}

	private string GetResXFile(string classKey, bool create)
	{
		IProjectItem resXProjectItem = GetResXProjectItem(classKey, create);
		string text = null;
		if (resXProjectItem != null)
		{
			text = resXProjectItem.PhysicalPath;
			if (File.Exists(text) && text.Length > 260)
			{
				int num = 260;
				int num2 = 255;
				throw new PathTooLongException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.ResourceFileNameTooLong, CultureInfo.CurrentUICulture), new object[2]
				{
					num.ToString(CultureInfo.InvariantCulture),
					num2.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
		return text;
	}

	private void UpdateResXFile()
	{
		IProjectItem resXProjectItem = GetResXProjectItem(null, create: false);
		IDocumentProjectItem documentProjectItem = resXProjectItem as IDocumentProjectItem;
		if (resXProjectItem != null && documentProjectItem != null && resXProjectItem.Parent is IFolderProjectItem && documentProjectItem.GetContents() is MemoryStream memoryStream)
		{
			byte[] array = new byte[memoryStream.Length];
			memoryStream.Read(array, 0, (int)memoryStream.Length);
			((IFolderProjectItem)resXProjectItem.Parent).AddDocument(resXProjectItem.Name, array);
		}
	}

	private IProjectItem GetProjectItem(IFolderProjectItem root, string itemName, bool recursive)
	{
		if (root != null)
		{
			foreach (object child in root.Children)
			{
				if (child is IProjectItem projectItem)
				{
					if (string.Compare(((IProjectItem)child).Name, itemName, ignoreCase: true, CultureInfo.CurrentCulture) == 0)
					{
						return projectItem;
					}
					if (recursive && projectItem is IFolderProjectItem)
					{
						return GetProjectItem(projectItem as IFolderProjectItem, itemName, recursive);
					}
				}
			}
		}
		return null;
	}
}
