using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPageParserFilter : PageParserFilter
{
	private static readonly HashSet<string> supportedTypes = SPPageParserFilterStringLiterals.supportedTypes;

	private static readonly HashSet<string> supportedSimplePropertyNames = SPPageParserFilterStringLiterals.supportedSimplePropertyNames;

	private static readonly HashSet<string> supportedBoundPropertyNames = SPPageParserFilterStringLiterals.supportedBoundPropertyNames;

	private static ReadOnlyCollection<string> additionalSupportedSimplePropertyNames = SPFarm.Local.GetGenericAllowedListValues(SPFarm.WebPartSupportedSimplePropertyNamesListName);

	private static ReadOnlyCollection<string> additionalSupportedBoundPropertyNames = SPFarm.Local.GetGenericAllowedListValues(SPFarm.WebPartSupportedBoundPropertyNamesListName);

	private static string[] _directivesAllowed = new string[11]
	{
		"page", "control", "master", "mastertype", "register", "previouspage", "previouspagetype", "reference", "assembly", "import",
		"implements"
	};

	private static string[] _pageAttributesAllowed = new string[31]
	{
		"autoeventwireup", "buffer", "classname", "clienttarget", "codebehind", "codepage", "compileroptions", "contenttype", "culture", "debug",
		"description", "enabletheming", "enableviewstate", "errorpage", "explicit", "inherits", "language", "lcid", "linepragmas", "maincontentid",
		"maintainscrollpositiononpostback", "masterpagefile", "responsencoding", "smartnavigation", "strict", "stylesheettheme", "targetschema", "theme", "title", "uiculture",
		"warninglevel"
	};

	private static string[] _controlAttributesAllowed = new string[14]
	{
		"autoeventwireup", "classname", "codebehind", "compileroptions", "debug", "description", "enableviewstate", "explicit", "inherits", "language",
		"linepragmas", "strict", "targetschema", "warninglevel"
	};

	private static string[] _masterAttributesAllowed = new string[17]
	{
		"autoeventwireup", "classname", "compileroptions", "codebehind", "debug", "description", "enabletheming", "enableviewstate", "explicit", "inherits",
		"language", "linepragmas", "masterpagefile", "strict", "targetschema", "title", "warninglevel"
	};

	private static string[] _masterTypeAttributesAllowed = new string[2] { "typename", "virtualpath" };

	private static string[] _registerAttributesAllowed = new string[5] { "assembly", "namespace", "src", "tagprefix", "tagname" };

	private static string[] _previousPageAttributesAllowed = new string[2] { "typename", "virtualpath" };

	private static string[] _previousPageTypeAttributesAllowed = new string[2] { "typename", "virtualpath" };

	private static string[] _referenceAttributesAllowed = new string[3] { "control", "page", "virtualpath" };

	private static string[] _assemblyAttributesAllowed = new string[2] { "name", "src" };

	private static string[] _importAttributesAllowed = new string[1] { "namespace" };

	private static string[] _implementsAttributesAllowed = new string[1] { "interface" };

	private SafeControls _safeControls;

	private string _cacheKey;

	private bool _isAppWeb;

	private PageParserSettings _pageParserSettings;

	private SafeModeDefaults _safeModeDefaults;

	private bool _exclusion;

	private bool _IsMasterPage;

	private bool _pageContainsWebPartZones;

	private bool _ignoreClassName;

	private List<string> _allowedUserControlVirtualPaths;

	private List<Type> _allowUserControlTypes;

	private static Dictionary<string, Dictionary<string, string>> _allowedDirectives;

	public override bool AllowCode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Exclusion)
			{
				return true;
			}
			return _pageParserSettings.AllowServerSideScript;
		}
	}

	private bool Exclusion
	{
		get
		{
			if (_exclusion && base.CalledFromParseControl)
			{
				_pageParserSettings = PageParserSettings.DefaultSettings;
				_safeModeDefaults = SafeModeSettings.SafeModeDefaults;
				_safeControls = SPContext.Current.Web.SafeControls;
				_cacheKey = null;
				_ignoreClassName = true;
				ULS.SendTraceTag(594879056u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Changing value of exclude");
				return false;
			}
			return _exclusion;
		}
	}

	public override int NumberOfControlsAllowed
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Exclusion)
			{
				return -1;
			}
			return _safeModeDefaults.MaxControls;
		}
	}

	public override int TotalNumberOfDependenciesAllowed
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Exclusion)
			{
				return -1;
			}
			return _safeModeDefaults.TotalFileDependencies;
		}
	}

	public override int NumberOfDirectDependenciesAllowed
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Exclusion)
			{
				return -1;
			}
			return _safeModeDefaults.DirectFileDependencies;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Initialize()
	{
		if (SPRequestModule.IsExcludedPath(base.VirtualPath))
		{
			if (SPRequestModule.IsUntrustedLayoutsPath(base.VirtualPath))
			{
				_pageParserSettings = PageParserSettings.DefaultSettings;
				_safeModeDefaults = SafeModeSettings.SafeModeDefaults;
				_safeControls = SPContext.Current.Web.SafeControls;
				_cacheKey = null;
				_ignoreClassName = true;
			}
			else
			{
				_exclusion = true;
				_pageParserSettings = null;
				_safeControls = null;
			}
		}
		else
		{
			_pageParserSettings = SPVirtualFile.GetEffectivePageParserSettings(base.VirtualPath, out _safeControls, out _cacheKey, out _isAppWeb);
			_safeModeDefaults = SafeModeSettings.SafeModeDefaults;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void ParseComplete(ControlBuilder rootBuilder)
	{
		if (_pageContainsWebPartZones && _IsMasterPage)
		{
			throw new WebPartPageUserException(SPResource.GetString("WebpartZoneNotAllowedOnMaster"));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override CompilationMode GetCompilationMode(CompilationMode current)
	{
		if (Exclusion)
		{
			return current;
		}
		return _pageParserSettings.CompilationMode;
	}

	private bool AllowObjectDataSourceObject(ControlBuilder childBuilder)
	{
		if (TryGetObjectPersistedData(childBuilder, out var objectPersistedData) && objectPersistedData != null && objectPersistedData.AllPropertyEntries != null)
		{
			foreach (PropertyEntry allPropertyEntry in objectPersistedData.AllPropertyEntries)
			{
				if (string.Compare(allPropertyEntry.Name, "TypeName", StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (!(allPropertyEntry is SimplePropertyEntry simplePropertyEntry))
					{
						ULS.SendTraceTag(593883235u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Object data source is not a simple property: {0}", allPropertyEntry.Type);
						return false;
					}
					string text = simplePropertyEntry.Value as string;
					if (!supportedTypes.Contains(text))
					{
						ULS.SendTraceTag(593883264u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Object data source type name is not safe: {0}", text);
						return false;
					}
				}
			}
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool AllowControl(Type controlType, ControlBuilder childBuilder)
	{
		try
		{
			bool flag = false;
			string unsafeErrorMessage = null;
			if (Exclusion)
			{
				flag = true;
			}
			else
			{
				if (IsTypeOrSubclass(typeof(WebPartZoneBase), controlType))
				{
					_pageContainsWebPartZones = true;
				}
				if (IsTypeOrSubclass(typeof(ObjectTagBuilder), childBuilder.GetType()))
				{
					flag = false;
				}
				else if ((IsTypeOrSubclass(typeof(Control), controlType) || !_safeModeDefaults.ControlCompatMode) && (!_pageParserSettings.AllowUnsafeControls || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls))
				{
					flag = _safeControls.IsSafeControl(_isAppWeb, controlType, out unsafeErrorMessage);
					if (flag)
					{
						Type[] genericArguments = controlType.GetGenericArguments();
						foreach (Type type in genericArguments)
						{
							try
							{
								flag = AllowControl(type, childBuilder);
								if (!flag)
								{
									break;
								}
							}
							catch
							{
								ULS.SendTraceTag(539066894u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "AllowControl failed on templateType: {0} in ControlType VirtualPath: {1}", type, controlType);
								throw;
							}
						}
					}
					if (!flag && IsTypeOrSubclass(typeof(UserControl), controlType) && _allowedUserControlVirtualPaths != null)
					{
						if (_allowUserControlTypes == null)
						{
							_allowUserControlTypes = new List<Type>(_allowedUserControlVirtualPaths.Count);
							foreach (string allowedUserControlVirtualPath in _allowedUserControlVirtualPaths)
							{
								Type compiledType = BuildManager.GetCompiledType(allowedUserControlVirtualPath);
								_allowUserControlTypes.Add(compiledType);
							}
						}
						foreach (Type allowUserControlType in _allowUserControlTypes)
						{
							if (controlType.Equals(allowUserControlType))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						flag = AllowControlProperties(controlType, childBuilder);
					}
				}
				else
				{
					if (IsTypeOrSubclass(typeof(ObjectDataSource), controlType) && !AllowObjectDataSourceObject(childBuilder))
					{
						LogAllowControlFalse();
						return false;
					}
					if ((!_pageParserSettings.AllowUnsafeControls || AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls) && !_safeControls.IsSafeControl(_isAppWeb, controlType, out var _))
					{
						ULS.SendTraceTag(2744449u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Allowing ControlCompatMode=true class on page. Class: {0}, VirtualPath: {1}, TagName: {2}", controlType.AssemblyQualifiedName, base.VirtualPath, childBuilder.TagName);
					}
					flag = true;
				}
			}
			if (!flag && unsafeErrorMessage != null)
			{
				throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlPageParserFilterError", controlType.FullName, unsafeErrorMessage));
			}
			if (!flag)
			{
				LogAllowControlFalse();
			}
			return flag;
		}
		catch
		{
			LogAllowControlFalse();
			throw;
		}
	}

	private static void LogAllowControlFalse()
	{
		ULS.SendTraceTag(592257427u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "AllowControl returned false or threw an exception");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool AllowBaseType(Type baseType)
	{
		_IsMasterPage = IsTypeOrSubclass(typeof(MasterPage), baseType);
		string unsafeErrorMessage = null;
		bool flag = false;
		flag = Exclusion || (_pageParserSettings.AllowUnsafeControls && !AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls) || _safeControls.IsSafeControl(_isAppWeb, baseType, out unsafeErrorMessage);
		if (!flag && unsafeErrorMessage != null)
		{
			throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeBaseTypePageParserFilterError", baseType.FullName, unsafeErrorMessage));
		}
		return flag;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool AllowVirtualReference(string referenceVirtualPath, VirtualReferenceType referenceType)
	{
		bool flag = false;
		if (Exclusion)
		{
			flag = SPRequestModule.IsExcludedPath(referenceVirtualPath);
		}
		else
		{
			switch (referenceType)
			{
			case VirtualReferenceType.Page:
				flag = !SPRequestModule.IsExcludedPath(referenceVirtualPath);
				break;
			case VirtualReferenceType.Master:
				flag = !SPRequestModule.IsExcludedPath(referenceVirtualPath);
				break;
			case VirtualReferenceType.UserControl:
				flag = (_pageParserSettings.AllowUnsafeControls && !AllowUnsafeControlsOverride.AlwaysBlockUnsafeControls) || _safeControls.IsSafeControl(_isAppWeb, referenceVirtualPath);
				if (flag)
				{
					if (_allowedUserControlVirtualPaths == null)
					{
						_allowedUserControlVirtualPaths = new List<string>(10);
					}
					_allowedUserControlVirtualPaths.Add(referenceVirtualPath);
					_allowUserControlTypes = null;
				}
				break;
			default:
				flag = false;
				break;
			}
		}
		return flag;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool AllowServerSideInclude(string includeVirtualPath)
	{
		if (Exclusion)
		{
			return SPRequestModule.IsExcludedPath(includeVirtualPath);
		}
		string message = SPResource.GetString("FileNotFound");
		throw new FileNotFoundException(message);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PreprocessDirective(string directiveName, IDictionary attributes)
	{
		if (Exclusion || directiveName == null)
		{
			return;
		}
		Dictionary<string, Dictionary<string, string>> allowedDirectives = GetAllowedDirectives();
		if (allowedDirectives.TryGetValue(directiveName, out var value))
		{
			if (attributes == null)
			{
				return;
			}
			string text = directiveName.ToUpperInvariant();
			if (string.Equals("PAGE", text))
			{
				attributes.Remove("enableviewstatemac");
			}
			foreach (DictionaryEntry attribute in attributes)
			{
				string text2 = (string)attribute.Key;
				if (value.ContainsKey(text2))
				{
					continue;
				}
				bool flag = false;
				string text3 = text2.ToUpperInvariant();
				string text4;
				if (text3.StartsWith("META:"))
				{
					flag = true;
				}
				else if ((text4 = text) != null && text4 == "PAGE")
				{
					switch (text3)
					{
					case "ENABLESESSIONSTATE":
						flag = _pageParserSettings.AllowServerSideScript;
						break;
					case "TRACE":
					case "TRACEMODE":
						flag = _safeModeDefaults.AllowPageLevelTrace;
						break;
					}
				}
				if (!flag)
				{
					throw new WebPartPageUserException(SPResource.GetString("DirectiveAttributeNotAllowed", text2, directiveName));
				}
			}
			switch (text)
			{
			case "PAGE":
			case "MASTER":
			case "CONTROL":
				if (attributes["classname"] == null && !_ignoreClassName)
				{
					string value2 = MakeValidClassName(_cacheKey);
					if (!string.IsNullOrEmpty(value2))
					{
						attributes["classname"] = value2;
					}
				}
				break;
			}
			return;
		}
		throw new WebPartPageUserException(SPResource.GetString("DirectiveNotAllowed", directiveName));
	}

	private bool AllowControlParameterObject(ControlBuilder childBuilder)
	{
		if (TryGetObjectPersistedData(childBuilder, out var objectPersistedData) && objectPersistedData != null && objectPersistedData.AllPropertyEntries != null)
		{
			foreach (PropertyEntry allPropertyEntry in objectPersistedData.AllPropertyEntries)
			{
				if (string.Compare(allPropertyEntry.Name, "PropertyName", StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (!(allPropertyEntry is SimplePropertyEntry simplePropertyEntry))
					{
						ULS.SendTraceTag(594031247u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "ControlParameter PropertyName is not a simple property: {0}", allPropertyEntry.Type);
						return false;
					}
					string text = simplePropertyEntry.Value as string;
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(594031248u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "ControlParameter PropertyName value type is not a string: {0}", simplePropertyEntry.Value.GetType());
						return false;
					}
					if (text.IndexOf("InitializationSettings", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("ConnectionString", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						ULS.SendTraceTag(594031250u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Control parameter using disallowed property: {0}", text);
						return false;
					}
					if (text.Contains("."))
					{
						ULS.SendTraceTag(594031249u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Control parameter using . in PropertyName: {0}", text);
						return false;
					}
				}
			}
		}
		ULS.SendTraceTag(594031246u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Safe use of control parameter is parsed");
		return true;
	}

	private static bool TryGetObjectPersistedData(ControlBuilder childBuilder, out ObjectPersistData objectPersistedData)
	{
		bool result = false;
		objectPersistedData = null;
		if (childBuilder != null)
		{
			try
			{
				objectPersistedData = childBuilder.GetObjectPersistData();
				result = true;
			}
			catch (NullReferenceException)
			{
				objectPersistedData = null;
			}
		}
		return result;
	}

	private bool AllowControlProperties(Type controlType, ControlBuilder childBuilder)
	{
		if ((IsTypeOrSubclass(typeof(DataBoundControl), controlType) || IsTypeOrSubclass(typeof(Repeater), controlType)) && TryGetObjectPersistedData(childBuilder, out var objectPersistedData) && objectPersistedData != null && objectPersistedData.AllPropertyEntries != null)
		{
			foreach (PropertyEntry allPropertyEntry in objectPersistedData.AllPropertyEntries)
			{
				string name = allPropertyEntry.Name;
				if (string.Compare(name, "SelectMethod", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "UpdateMethod", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "InsertMethod", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "DeleteMethod", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ULS.SendTraceTag(2495004u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Modelbinding on control is not allowed. Control: {0}, Method: {1}", controlType, name);
					return false;
				}
			}
		}
		if (IsTypeOrSubclass(typeof(ControlParameter), controlType) && !AllowControlParameterObject(childBuilder))
		{
			return false;
		}
		char[] anyOf = new char[2] { '-', '.' };
		if (TryGetObjectPersistedData(childBuilder, out var objectPersistedData2) && objectPersistedData2 != null && objectPersistedData2.AllPropertyEntries != null)
		{
			foreach (PropertyEntry allPropertyEntry2 in objectPersistedData2.AllPropertyEntries)
			{
				if (allPropertyEntry2.Name.IndexOfAny(anyOf) >= 0)
				{
					bool flag = false;
					if (!string.IsNullOrEmpty(allPropertyEntry2.Name) && DoesPropertyContainSegment(allPropertyEntry2, "AppRelativeVirtualPath"))
					{
						ULS.SendTraceTag(592261770u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Blocking control with property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", childBuilder.TagName, allPropertyEntry2.Name, allPropertyEntry2.GetType().Name);
						return false;
					}
					if (!string.IsNullOrEmpty(allPropertyEntry2.Name) && DoesPropertyContainSegment(allPropertyEntry2, "Page"))
					{
						ULS.SendTraceTag(592261769u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Blocking control with Page property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", childBuilder.TagName, allPropertyEntry2.Name, allPropertyEntry2.GetType().Name);
						return false;
					}
					if (((allPropertyEntry2 is SimplePropertyEntry) ? ((!string.IsNullOrEmpty(allPropertyEntry2.Name) && (supportedSimplePropertyNames.Contains(allPropertyEntry2.Name) || (additionalSupportedSimplePropertyNames != null && additionalSupportedSimplePropertyNames.Contains(allPropertyEntry2.Name)))) ? 1 : 0) : ((!(allPropertyEntry2 is ComplexPropertyEntry) && !(allPropertyEntry2 is TemplatePropertyEntry) && allPropertyEntry2 is BoundPropertyEntry && ((!string.IsNullOrEmpty(allPropertyEntry2.Name) && (supportedBoundPropertyNames.Contains(allPropertyEntry2.Name) || (additionalSupportedBoundPropertyNames != null && additionalSupportedBoundPropertyNames.Contains(allPropertyEntry2.Name)))) ? 1 : 0) != 0) ? 1 : 0)) == 0)
					{
						ULS.SendTraceTag(594588176u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Blocking control with property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", childBuilder.TagName, allPropertyEntry2.Name, allPropertyEntry2.GetType().Name);
						return false;
					}
					ULS.SendTraceTag(594588175u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Allowing control with property traversal markup. [tagName: {0}][propName: {1}][type: {2}]", childBuilder.TagName, allPropertyEntry2.Name, allPropertyEntry2.GetType().Name);
				}
			}
		}
		return true;
	}

	private bool DoesPropertyContainSegment(PropertyEntry prop, string segment)
	{
		string[] source = prop.Name.Split('-', '.');
		return source.Any((string p) => p.Equals(segment, StringComparison.InvariantCultureIgnoreCase));
	}

	private bool IsTypeOrSubclass(Type typeBase, Type typeOrSubclass)
	{
		if (!typeOrSubclass.Equals(typeBase))
		{
			return typeOrSubclass.IsSubclassOf(typeBase);
		}
		return true;
	}

	private static string MakeValidClassName(string cacheKey)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(cacheKey))
		{
			if (char.IsDigit(cacheKey[0]))
			{
				stringBuilder.Append('_');
			}
			for (int i = 0; i < cacheKey.Length; i++)
			{
				if (char.IsLetterOrDigit(cacheKey[i]))
				{
					stringBuilder.Append(cacheKey[i]);
				}
				else
				{
					stringBuilder.Append('_');
				}
			}
		}
		return stringBuilder.ToString();
	}

	private Dictionary<string, Dictionary<string, string>> GetAllowedDirectives()
	{
		if (_allowedDirectives == null)
		{
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>(_directivesAllowed.Length, StringComparer.OrdinalIgnoreCase);
			string[][] array = new string[11][]
			{
				_pageAttributesAllowed, _controlAttributesAllowed, _masterAttributesAllowed, _masterTypeAttributesAllowed, _registerAttributesAllowed, _previousPageAttributesAllowed, _previousPageTypeAttributesAllowed, _referenceAttributesAllowed, _assemblyAttributesAllowed, _importAttributesAllowed,
				_implementsAttributesAllowed
			};
			for (int i = 0; i < _directivesAllowed.Length; i++)
			{
				dictionary.Add(_directivesAllowed[i], MakeDirectiveAttributesDictionary(array[i]));
			}
			_allowedDirectives = dictionary;
		}
		return _allowedDirectives;
	}

	private Dictionary<string, string> MakeDirectiveAttributesDictionary(string[] allowedAttributes)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(allowedAttributes.Length, StringComparer.OrdinalIgnoreCase);
		foreach (string key in allowedAttributes)
		{
			dictionary.Add(key, null);
		}
		return dictionary;
	}
}
