using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal abstract class PageParser
{
	private const string ASSEMBLY = "assembly";

	private const string TAGPREFIX = "tagprefix";

	private const string NAMESPACE = "namespace";

	private const string TAGNAME = "tagname";

	private const string SRC = "src";

	private static AssemblyNamespace _assemblyNamespaceHtmlControls;

	private static AssemblyNamespace _assemblyNamespaceWebControls;

	private static readonly int RegisterDirectivesMax;

	internal static WebPartPageUserException ConfigException;

	private static Dictionary<Type, Type> _tagMappings;

	protected bool _getControlUsingAspNetParser;

	protected int _currentServerControlsMax = SafeModeSettings.SafeModeDefaults.MaxControls;

	protected Uri _pageUri;

	protected string _pageText;

	protected SPWeb _spWeb;

	protected Stack _serverControlStack;

	protected ListDictionary _listPrefixes;

	protected ListDictionary _userControlPrefixes;

	protected IServerDocumentDesigner _parsingDocumentDesigner;

	protected int LastRegisteredPrefixPosParsing;

	protected int LastUserControlPrefixPosParsing;

	private TagParser _currentTag;

	internal int _curTagPosition;

	private int _anchorPos;

	private int _serverControlsCount;

	protected StackEntry _lastStackEntry;

	protected string _stsPrefix;

	protected static Type ZoneType;

	protected static Type ThemeType;

	protected static Type UserControlType;

	public IServerDocumentDesigner ParsingDocumentDesigner => _parsingDocumentDesigner;

	protected TagParser CurrentTag => _currentTag;

	protected bool StackIsEmpty => _serverControlStack.Count == 0;

	protected StackEntry StackTop => (StackEntry)_serverControlStack.Peek();

	protected virtual bool IgnoreDuplicateAttributes => false;

	protected virtual bool ContinueParsing => true;

	protected int CurrentTagPosition => _curTagPosition;

	static PageParser()
	{
		RegisterDirectivesMax = 50;
		ZoneType = typeof(WebPartZone);
		ThemeType = typeof(Theme);
		UserControlType = typeof(UserControl);
		try
		{
			RegisterDirectivesMax = SafeModeSettings.SafeModeDefaults.MaxControls + Utility.ConfigSettings.MaxZoneParts;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			while (ex2 != null && !(ex2 is WebPartPageUserException))
			{
				ex2 = ex2.InnerException;
			}
			if (ex2 == null)
			{
				ex2 = ex;
			}
			string @string = SPResource.GetString("SafeModeCriticalEventHeader", ex2.Message);
			ULSEvent.eventULS5719.Send(@string);
			ConfigException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize"));
		}
	}

	public PageParser(Uri pageUri, string pageText, SPWeb spWeb)
	{
		if (_assemblyNamespaceHtmlControls == null)
		{
			_assemblyNamespaceHtmlControls = new AssemblyNamespace("System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.HtmlControls", loadAssembly: true);
		}
		if (_assemblyNamespaceWebControls == null)
		{
			_assemblyNamespaceWebControls = new AssemblyNamespace("System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", loadAssembly: true);
		}
		if (ConfigException != null)
		{
			throw ConfigException;
		}
		_pageUri = pageUri;
		_pageText = pageText;
		_spWeb = spWeb;
		_listPrefixes = new ListDictionary(CaseInsensitiveComparer.Default);
		_userControlPrefixes = new ListDictionary(CaseInsensitiveComparer.Default);
		_listPrefixes.Add("asp", _assemblyNamespaceWebControls);
	}

	public PageParser(Uri pageUri, string pageText, SPWeb spWeb, bool getControlUsingAspNetParser)
		: this(pageUri, pageText, spWeb)
	{
		_getControlUsingAspNetParser = getControlUsingAspNetParser;
	}

	protected void Parse(bool inDesign)
	{
		object value = null;
		try
		{
			if (HttpContext.Current != null)
			{
				value = HttpContext.Current.Items["designRender"];
				HttpContext.Current.Items["designRender"] = inDesign;
			}
			_serverControlStack = new Stack();
			int num = 0;
			bool flag = false;
			while (num < _pageText.Length)
			{
				if (!ContinueParsing)
				{
					flag = true;
					break;
				}
				_currentTag = null;
				num = _pageText.IndexOf('<', num);
				if (num < 0)
				{
					break;
				}
				_curTagPosition = num;
				int num2 = ProcessLT(num);
				num = ((num2 != num) ? (_anchorPos = num2) : (num + 1));
			}
			if (!flag && _anchorPos < _pageText.Length - 1)
			{
				ProcessLiteral(_anchorPos, _pageText.Length - 1);
			}
			OnEndOfFile();
		}
		finally
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["designRender"] = value;
			}
		}
	}

	protected virtual void ProcessLiteral(int beginPos, int endPos)
	{
		string text = _pageText.Substring(beginPos, endPos - beginPos + 1);
		if (text.Length > 0 && HasNonWhiteSpaceChar(text))
		{
			AddControl(new LiteralControl(text), null, useAspNetToParseMarkup: false, null);
		}
	}

	private bool HasNonWhiteSpaceChar(string text)
	{
		if (text == null || text.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < text.Length; i++)
		{
			if (!char.IsWhiteSpace(text[i]))
			{
				return true;
			}
		}
		return false;
	}

	protected void ProcessCurrentLiteral()
	{
		ProcessLiteral(_anchorPos, CurrentTag.StartPos - 1);
	}

	protected virtual bool OnHtmlComment()
	{
		if (CurrentTag.IsServerInclude)
		{
			throw new WebPartPageUserException(SPResource.GetString("NoServerSideInclude"));
		}
		return false;
	}

	private int ProcessLTExclamation(int textPos)
	{
		TagParser tagParser = new TagParser(_pageText, textPos, IgnoreDuplicateAttributes);
		if (!tagParser.IsValidTag || !tagParser.IsHtmlComment)
		{
			return textPos;
		}
		_currentTag = tagParser;
		return TextPosFromConsumed(tagParser, OnHtmlComment());
	}

	private int ProcessLT(int textPos)
	{
		if (textPos + 1 < _pageText.Length)
		{
			return _pageText[textPos + 1] switch
			{
				'%' => ProcessLTPercent(textPos), 
				'/' => ProcessEndTag(textPos), 
				'!' => ProcessLTExclamation(textPos), 
				_ => ProcessBeginTag(textPos), 
			};
		}
		return textPos;
	}

	private int ProcessLTPercent(int textPos)
	{
		bool flag = false;
		TagParser tagParser = new TagParser(_pageText, textPos, IgnoreDuplicateAttributes);
		if (!tagParser.IsValidTag || !tagParser.IsAsp || (!tagParser.IsDirective && !tagParser.IsAspComment))
		{
			if (tagParser.IsValidTag)
			{
				_currentTag = tagParser;
				_currentTag = tagParser;
				return TextPosFromConsumed(tagParser, OnScriptTag());
			}
			return OnInvalidASPBlock(textPos);
		}
		_currentTag = tagParser;
		if (tagParser.IsAspComment)
		{
			return TextPosFromConsumed(tagParser, OnAspComment());
		}
		if (!tagParser.ParseName())
		{
			flag = OnUnknownDirective();
			return TextPosFromConsumed(tagParser, flag);
		}
		if (tagParser.CompareName("register") == 0)
		{
			if (!tagParser.ParseAttributes())
			{
				return TextPosFromConsumed(tagParser, OnBadDirective());
			}
			flag = OnRegisterDirective();
		}
		else if (tagParser.CompareName("page") == 0)
		{
			if (!tagParser.ParseAttributes())
			{
				return TextPosFromConsumed(tagParser, OnBadDirective());
			}
			flag = OnPageDirective();
		}
		else if (tagParser.CompareName("master") == 0)
		{
			if (!tagParser.ParseAttributes())
			{
				return TextPosFromConsumed(tagParser, OnBadDirective());
			}
			flag = OnMasterDirective();
		}
		else
		{
			flag = OnUnknownDirective();
		}
		return TextPosFromConsumed(tagParser, flag);
	}

	private int ProcessBeginTag(int textPos)
	{
		TagParser tagParser = new TagParser(_pageText, textPos, IgnoreDuplicateAttributes);
		if (!tagParser.IsValidTag)
		{
			return textPos;
		}
		if (!tagParser.ParseName())
		{
			return textPos;
		}
		_currentTag = tagParser;
		return TextPosFromConsumed(tagParser, OnBeginTag());
	}

	private int ProcessEndTag(int textPos)
	{
		TagParser tagParser = new TagParser(_pageText, textPos, IgnoreDuplicateAttributes);
		if (!tagParser.IsValidTag || !tagParser.IsEndTag)
		{
			return textPos;
		}
		if (!tagParser.ParseName())
		{
			return textPos;
		}
		_currentTag = tagParser;
		return TextPosFromConsumed(tagParser, OnEndTag());
	}

	private int TextPosFromConsumed(TagParser tagParser, bool consumed)
	{
		if (!consumed)
		{
			return tagParser.StartPos;
		}
		return tagParser.EndPos + 1;
	}

	protected abstract bool OnAspComment();

	protected abstract bool OnPageDirective();

	protected abstract bool OnMasterDirective();

	protected abstract bool OnUnknownDirective();

	protected virtual bool OnBadDirective()
	{
		throw new WebPartPageUserException(SPResource.GetString("BadAspx"));
	}

	protected virtual int OnInvalidASPBlock(int textPos)
	{
		return textPos;
	}

	protected abstract bool OnRegisterDirective();

	protected virtual bool OnScriptTag()
	{
		throw new WebPartPageUserException(SPResource.GetString("NoServerScriptAllowed"));
	}

	protected virtual bool OnBeginTag()
	{
		TagParser currentTag = CurrentTag;
		Control control = null;
		if (currentTag.ContainsRunAt && !currentTag.ParseAttributes())
		{
			throw new WebPartPageUserException(SPResource.GetString("BadAspx"));
		}
		if (!currentTag.ContainsRunAt || string.Compare((string)currentTag.Attributes["runat"], "server", ignoreCase: true) != 0)
		{
			if (!StackIsEmpty)
			{
				StackEntry stackTop = StackTop;
				if (currentTag.CompareName(stackTop.tagParser.Name) == 0)
				{
					stackTop.repeatCount++;
				}
			}
			return false;
		}
		if (currentTag.CompareName("script") == 0)
		{
			return OnScriptTag();
		}
		Type type = ObtainControlType(currentTag.Name, currentTag.Attributes);
		if (type != null && ++_serverControlsCount > _currentServerControlsMax)
		{
			throw new MaxServerControlsExceededException(SPResource.GetString("TooManyServerControls"));
		}
		if (OnBeforeCreateInstance(type))
		{
			bool useAspNetToParseMarkup = false;
			if (type != null)
			{
				if (_getControlUsingAspNetParser && (!type.IsSubclassOf(typeof(WebPart)) || SPWebPartManager.GetEffectiveWebPartType(type, SerializationTarget.Designer) == EffectiveWebPartType.AspNet || ChildrenAsPropertiesSet(type)))
				{
					useAspNetToParseMarkup = true;
					control = PlaceHolderAspNetMarkupControl.GetPlaceHolderControl();
				}
				else
				{
					control = CreateInstanceOfType(type, currentTag);
				}
			}
			if (control is HtmlGenericControl)
			{
				if (currentTag.CompareName("object") == 0)
				{
					control = new LiteralControl(string.Empty);
				}
				else if (!currentTag.Attributes.Contains("tagname"))
				{
					((HtmlGenericControl)control).TagName = currentTag.Name;
				}
			}
			if (control == null)
			{
				throw new WebPartPageUserException(SPResource.GetString("BadControl", currentTag.Name));
			}
			bool flag = !currentTag.IsEmpty;
			if (flag && control is HtmlControl && !(control is HtmlContainerControl))
			{
				flag = false;
			}
			if (flag)
			{
				PushControl(control, currentTag, useAspNetToParseMarkup);
			}
			else
			{
				AddControl(control, currentTag, useAspNetToParseMarkup, null);
			}
		}
		return true;
	}

	protected virtual bool OnEndTag()
	{
		if (StackIsEmpty)
		{
			return false;
		}
		StackEntry stackTop = StackTop;
		if (stackTop.tagParser.CompareName(CurrentTag) != 0)
		{
			return false;
		}
		if (stackTop.repeatCount > 0)
		{
			stackTop.repeatCount--;
			return false;
		}
		if (ShouldProcessCurrentLiteralOnEndTag())
		{
			ProcessCurrentLiteral();
		}
		stackTop.tagParser.MatchingTag = CurrentTag;
		CurrentTag.MatchingTag = stackTop.tagParser;
		if (!StackIsEmpty)
		{
			PopControl();
		}
		AddControl(stackTop.control, stackTop.tagParser, stackTop.useAspNetToParseMarkup, stackTop.DefaultPropertyChildTag);
		return true;
	}

	protected virtual bool ShouldProcessCurrentLiteralOnEndTag()
	{
		return true;
	}

	protected virtual void OnEndOfFile()
	{
		if (!StackIsEmpty)
		{
			throw new WebPartPageUserException(SPResource.GetString("BadAspx"));
		}
	}

	protected virtual bool OnBeforeCreateInstance(Type t)
	{
		return true;
	}

	private Control CreateInstanceOfType(Type type, TagParser tagParser)
	{
		Control control = SafeControls.SafeControl.CreateControl(_spWeb, _pageUri, type);
		ProcessCurrentLiteral();
		tagParser.Attributes.Remove("runat");
		if (control is WebPartZone && !(tagParser.Attributes["ID"] is string { Length: >=1 }))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("NoIDForWebPartZone"));
		}
		SafeControls.SafeControl.ApplyAttributes(control, tagParser.Attributes);
		return control;
	}

	protected virtual void PushControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup)
	{
		StackEntry stackEntry = new StackEntry(control, beginTag);
		if (useAspNetToParseMarkup || (!StackIsEmpty && StackTop.useAspNetToParseMarkup))
		{
			stackEntry.useAspNetToParseMarkup = true;
		}
		_serverControlStack.Push(stackEntry);
	}

	private Control PopControl()
	{
		_lastStackEntry = StackTop;
		return ((StackEntry)_serverControlStack.Pop()).control;
	}

	protected virtual void AddControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup, TagParser childTag)
	{
		if (!StackIsEmpty)
		{
			StackEntry stackTop = StackTop;
			Control control2 = stackTop.control;
			((IParserAccessor)control2).AddParsedSubObject((object)control);
		}
		else
		{
			AddControlToPage(control);
		}
	}

	protected virtual void AddControlToPage(Control control)
	{
	}

	internal static void RegisterTagPrefixes(ListDictionary listPrefixes, IServerDocumentDesigner documentDesigner, ref int lastRegisteredPos)
	{
		DictionaryEntry[] array = new DictionaryEntry[listPrefixes.Count];
		listPrefixes.CopyTo(array, 0);
		int num = lastRegisteredPos;
		while (num < array.Length)
		{
			string text = (string)array[num].Key;
			int num2 = text.IndexOf(':');
			if (num2 > 0)
			{
				text = text.Substring(0, num2);
			}
			if (string.Compare(text, "asp", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				RegisterDirectiveSuffix suffix = (RegisterDirectiveSuffix)array[num].Value;
				AddRegisterDirectives(documentDesigner, text, suffix);
			}
			num++;
			lastRegisteredPos++;
		}
	}

	internal static void AddRegisterDirectives(IServerDocumentDesigner documentDesigner, string tagPrefix, RegisterDirectiveSuffix suffix)
	{
		if (suffix is AssemblyNamespace)
		{
			documentDesigner.AddCustomControlRegisterDirective(tagPrefix, ((AssemblyNamespace)suffix).Namespace, ((AssemblyNamespace)suffix).AssemblyName);
		}
		else
		{
			documentDesigner.AddUserControlRegisterDirective(tagPrefix, ((TagNameSrc)suffix).TagName, ((TagNameSrc)suffix).Src);
		}
	}

	internal static IServerDocumentDesigner CreateAndInitializeDocumentDesigner(string pageUrl, SPWeb web, string contextUrl, List<RegisterDirectiveData> registerDirectiveDataList, MarkupOption markupOption, IServerWebApplication webApplication)
	{
		PermissionSet permissionSet = new PermissionSet(PermissionState.None);
		permissionSet.AddPermission(new ReflectionPermission(ReflectionPermissionFlag.MemberAccess));
		permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode | SecurityPermissionFlag.ControlEvidence | SecurityPermissionFlag.ControlPolicy | SecurityPermissionFlag.ControlPrincipal));
		FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.None);
		fileIOPermission.AllFiles = FileIOPermissionAccess.PathDiscovery;
		permissionSet.AddPermission(fileIOPermission);
		permissionSet.Assert();
		IServerDocumentDesigner val;
		try
		{
			val = ServerDocumentDesignerFactory.CreateDocumentDesigner(pageUrl, web.Url, contextUrl, webApplication);
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
		if (markupOption.ShouldGetPreview())
		{
			val.IncludeDesignerAttributes = true;
		}
		else
		{
			val.IncludeDesignerAttributes = false;
		}
		SPPageParserNativeProvider.AddAssemblyReferences(web, val);
		if (registerDirectiveDataList != null && registerDirectiveDataList.Count > 0)
		{
			foreach (RegisterDirectiveData registerDirectiveData in registerDirectiveDataList)
			{
				AddRegisterDirectives(val, registerDirectiveData.TagPrefix, registerDirectiveData.RegisterDirectiveSuffix);
			}
		}
		return val;
	}

	protected string GetVSMarkup(TagParser beginTag)
	{
		return _pageText.Substring(beginTag.StartPos, CurrentTag.EndPos - beginTag.StartPos + 1);
	}

	protected Control ParseVSAttributeMarkupAsControl(TagParser beginTag, SPWebPartManager manager)
	{
		Control control = null;
		string vSMarkup = GetVSMarkup(beginTag);
		if (LastRegisteredPrefixPosParsing < _listPrefixes.Count)
		{
			RegisterTagPrefixes(_listPrefixes, _parsingDocumentDesigner, ref LastRegisteredPrefixPosParsing);
		}
		string text = null;
		Exception e = null;
		try
		{
			EditingPageParser.VerifyControlOnSafeList(vSMarkup, null, _spWeb, blockServerSideIncludes: true);
		}
		catch (SafeControls.UnsafeControlException ex)
		{
			ULS.SendTraceTag(539068486u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ParseVSAttributeMarkupAsControl catch exception on VerifyControlOnSafeList Exception: {0}", ex);
		}
		try
		{
			using (new AllowUnsafeControlsOverride())
			{
				control = _parsingDocumentDesigner.ParseControl(vSMarkup);
			}
		}
		catch (SafeControls.UnsafeControlException ex2)
		{
			e = ex2;
			text = ex2.Message;
		}
		catch (Exception ex3)
		{
			e = ex3;
			text = WebPartPageResource.GetString("WebPartMarkupNotDeserialized");
		}
		if (control == null && text == null)
		{
			text = WebPartPageResource.GetString("WebPartMarkupNotDeserialized");
		}
		if (text != null)
		{
			control = new ErrorWebPart(manager, null, e, logError: true, text);
		}
		return control;
	}

	protected void AddWebPartToList(Control control, TagParser beginTag, ArrayList webPartList)
	{
		if (beginTag.Attributes != null && beginTag.Attributes["__WebPartId"] != null)
		{
			try
			{
				if (control is WebPart)
				{
					(control as WebPart).StorageKeyInternal = new Guid(beginTag.Attributes["__WebPartId"].ToString());
				}
			}
			catch
			{
			}
		}
		webPartList.Add(control);
	}

	internal static RegisterDirectiveSuffix CreateRegisterDirectiveSuffix(string ns, string assembly, string tagName, string src, Uri pageUri)
	{
		RegisterDirectiveSuffix registerDirectiveSuffix = null;
		if (tagName != null && src != null)
		{
			return new TagNameSrc(tagName, src);
		}
		try
		{
			return new AssemblyNamespace(assembly, ns, loadAssembly: true);
		}
		catch (FileNotFoundException)
		{
			throw new WebPartPageUserException(SPResource.GetString("RegisterDirectiveFileNotFound", assembly));
		}
		catch (FileLoadException)
		{
			throw new WebPartPageUserException(SPResource.GetString("RegisterDirectiveFileNotFound", assembly));
		}
	}

	internal static RegisterDirectiveSuffix GetRegisterDirectiveSuffix(IDictionary attribs, Uri pageUri, ref string tagPrefix)
	{
		string text = (string)attribs["assembly"];
		tagPrefix = (string)attribs["tagprefix"];
		string text2 = (string)attribs["namespace"];
		string text3 = (string)attribs["tagname"];
		string text4 = (string)attribs["src"];
		text = ((text != null) ? SPHttpUtility.HtmlDecode(text).Trim() : null);
		tagPrefix = ((tagPrefix != null) ? SPHttpUtility.HtmlDecode(tagPrefix).Trim() : null);
		text2 = ((text2 != null) ? SPHttpUtility.HtmlDecode(text2).Trim() : null);
		text3 = ((text3 != null) ? SPHttpUtility.HtmlDecode(text3).Trim() : null);
		text4 = ((text4 != null) ? SPHttpUtility.HtmlDecode(text4).Trim() : null);
		if (tagPrefix == null || tagPrefix.Length == 0 || ContainsWhiteSpace(tagPrefix))
		{
			throw new WebPartPageUserException(SPResource.GetString("RegisterDirective"));
		}
		foreach (string key in attribs.Keys)
		{
			switch (key.ToLower(CultureInfo.InvariantCulture))
			{
			case "assembly":
			case "tagprefix":
			case "namespace":
			case "tagname":
			case "src":
				continue;
			}
			throw new WebPartPageUserException(SPResource.GetString("UnknownDirectiveOrAttributes"));
		}
		bool flag = false;
		if (tagPrefix != null && ((text2 == null && text == null && !string.IsNullOrWhiteSpace(text3) && !string.IsNullOrWhiteSpace(text4)) || (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrEmpty(text) && text3 == null && text4 == null)))
		{
			flag = true;
		}
		if (!flag)
		{
			throw new WebPartPageUserException(SPResource.GetString("RegisterDirective"));
		}
		return CreateRegisterDirectiveSuffix(text2, text, text3, text4, pageUri);
	}

	protected void AddRegisterDirective(TagParser tagParser)
	{
		IDictionary attributes = tagParser.Attributes;
		string tagPrefix = null;
		RegisterDirectiveSuffix registerDirectiveSuffix = GetRegisterDirectiveSuffix(attributes, _pageUri, ref tagPrefix);
		if (_listPrefixes.Count >= RegisterDirectivesMax)
		{
			throw new WebPartPageUserException(SPResource.GetString("TooManyRegisterDirectives"));
		}
		try
		{
			if (!(registerDirectiveSuffix is AssemblyNamespace) && _listPrefixes.Contains(tagPrefix))
			{
				string key = tagPrefix + ":" + ((TagNameSrc)registerDirectiveSuffix).TagName;
				if (!_userControlPrefixes.Contains(key))
				{
					_userControlPrefixes.Add(key, registerDirectiveSuffix);
				}
			}
			else
			{
				_listPrefixes.Add(tagPrefix, registerDirectiveSuffix);
			}
			if (_stsPrefix == null && registerDirectiveSuffix is AssemblyNamespace && string.Compare(((AssemblyNamespace)registerDirectiveSuffix).Namespace, "Microsoft.SharePoint.WebPartPages", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				_stsPrefix = tagPrefix;
			}
		}
		catch (ArgumentException)
		{
			throw new WebPartPageUserException(SPResource.GetString("RegisterDirectiveDuplicatePrefix", tagPrefix));
		}
	}

	protected Type ObtainControlType(string tagName, IDictionary attributeBag)
	{
		int num = tagName.IndexOf(':');
		if (num < 0)
		{
			return ObtainHtmlControlType(tagName, attributeBag);
		}
		string key = tagName.Substring(0, num);
		string type = tagName.Substring(num + 1);
		object obj = _listPrefixes[key];
		if (obj != null)
		{
			if (obj is AssemblyNamespace)
			{
				AssemblyNamespace assemblyNamespace = (AssemblyNamespace)obj;
				return GetControlType(assemblyNamespace.Assembly, assemblyNamespace.GetTypeName(type), throwOnTypeNotFound: false);
			}
			return UserControlType;
		}
		return null;
	}

	internal static Type GetControlType(string assemblyQualifiedName, string typeFullName, bool throwOnTypeNotFound)
	{
		Assembly assembly = SPAssemblyLoader.Load(assemblyQualifiedName);
		return GetControlType(assembly, typeFullName, throwOnTypeNotFound);
	}

	internal static Type GetControlType(Assembly assembly, string typeFullName, bool throwOnTypeNotFound)
	{
		if (_tagMappings == null)
		{
			Dictionary<Type, Type> dictionary = new Dictionary<Type, Type>();
			if (ConfigurationManager.GetSection("system.web/pages") is PagesSection { TagMapping: { Count: >0 } tagMapping })
			{
				foreach (TagMapInfo item in tagMapping)
				{
					Type type = BuildManager.GetType(item.TagType, throwOnError: false, ignoreCase: false);
					Type type2 = BuildManager.GetType(item.MappedTagType, throwOnError: false, ignoreCase: false);
					if (null != type && null != type2)
					{
						dictionary.Add(type, type2);
					}
					else if (null == type)
					{
						ULS.SendTraceTag(959473780u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping tagType {0}:{1}.", string.Empty, item.TagType);
					}
					else
					{
						ULS.SendTraceTag(959473781u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping mappedTagType {0}.", item.MappedTagType);
					}
				}
			}
			_tagMappings = dictionary;
		}
		Type type3 = assembly.GetType(typeFullName, throwOnTypeNotFound, ignoreCase: true);
		if (null != type3 && _tagMappings.TryGetValue(type3, out var value))
		{
			type3 = value;
		}
		return type3;
	}

	internal static bool ContainsWhiteSpace(string s)
	{
		foreach (char c in s)
		{
			if (char.IsWhiteSpace(c))
			{
				return true;
			}
		}
		return false;
	}

	private Type ObtainHtmlControlTypeInput(IDictionary attributeBag)
	{
		Type type = null;
		bool flag = true;
		string text = (string)attributeBag["type"];
		if (text == null)
		{
			return typeof(HtmlInputText);
		}
		switch (text.ToLower())
		{
		case "button":
			type = typeof(HtmlInputButton);
			break;
		case "submit":
		case "reset":
			flag = false;
			type = typeof(HtmlInputButton);
			break;
		case "image":
			type = typeof(HtmlInputImage);
			break;
		case "checkbox":
			type = typeof(HtmlInputCheckBox);
			break;
		case "radio":
			type = typeof(HtmlInputRadioButton);
			break;
		case "hidden":
			type = typeof(HtmlInputHidden);
			break;
		case "file":
			type = typeof(HtmlInputFile);
			break;
		case "password":
			flag = false;
			type = typeof(HtmlInputText);
			break;
		case "text":
			type = typeof(HtmlInputText);
			break;
		default:
			throw new WebPartPageUserException(SPResource.GetString("InvalidInput"));
		}
		if (flag)
		{
			attributeBag.Remove("type");
		}
		return type;
	}

	private bool ChildrenAsPropertiesSet(Type type)
	{
		object[] customAttributes = type.GetCustomAttributes(typeof(ParseChildrenAttribute), inherit: true);
		if (customAttributes.Length != 0)
		{
			ParseChildrenAttribute parseChildrenAttribute = customAttributes[0] as ParseChildrenAttribute;
			return parseChildrenAttribute.ChildrenAsProperties;
		}
		return false;
	}

	private Type ObtainHtmlControlType(string tagName, IDictionary attributeBag)
	{
		switch (tagName.ToLower())
		{
		case "a":
			return typeof(HtmlAnchor);
		case "button":
			return typeof(HtmlButton);
		case "form":
			return typeof(HtmlForm);
		case "img":
			return typeof(HtmlImage);
		case "textarea":
			return typeof(HtmlTextArea);
		case "select":
			return typeof(HtmlSelect);
		case "table":
			return typeof(HtmlTable);
		case "tr":
			return typeof(HtmlTableRow);
		case "td":
		case "th":
			return typeof(HtmlTableCell);
		case "input":
			return ObtainHtmlControlTypeInput(attributeBag);
		default:
			return typeof(HtmlGenericControl);
		}
	}
}
