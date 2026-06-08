using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.RegularExpressions;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

internal class EditingPageParser : PageParser
{
	internal enum ExpandableElementType
	{
		NotExpandable,
		Head,
		Html,
		BodyOrForm,
		ClosingContent,
		ClosingForm,
		WebPart,
		WebPartZone,
		WebPartManager,
		V2Previewable,
		Error,
		VSAttributeSerializable,
		HasByteOrderMark,
		EmbeddedFormField
	}

	internal class ExpandableElement
	{
		public TagParser TagParser;

		public ExpandableElementType Type;

		public string Preview;

		public string ErrorMessage;

		public Control Control;

		public ArrayList ChildWebParts;

		public SPWebPartConnectionCollection ChildConnections;

		public TagParser DefaultPropertyChildTag;

		public string DefaultPropertyChildTagName;

		private Dictionary<Control, IServerElementDesigner> _webPartDesignerData;

		public IServerElementDesigner ElementDesigner;

		public Dictionary<Control, IServerElementDesigner> WebPartDesignerData
		{
			get
			{
				if (_webPartDesignerData == null)
				{
					_webPartDesignerData = new Dictionary<Control, IServerElementDesigner>();
				}
				return _webPartDesignerData;
			}
		}

		public ExpandableElement(TagParser _tagParser, Control _control, ExpandableElementType _type, TagParser _childTag)
		{
			TagParser = _tagParser;
			Control = _control;
			Type = _type;
			DefaultPropertyChildTag = _childTag;
		}

		public ExpandableElement(TagParser _tagParser, ExpandableElementType _type)
			: this(_tagParser, null, _type, null)
		{
		}

		public ExpandableElement(TagParser _tagParser, Control _control, ExpandableElementType _type)
			: this(_tagParser, _control, _type, null)
		{
		}

		public ExpandableElement(TagParser _tagParser, ExpandableElementType _type, TagParser _childTag)
			: this(_tagParser, null, _type, _childTag)
		{
		}
	}

	private const int isServerTag = 1;

	private const int inScriptTag = 2;

	private const string MetaTag = "\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />";

	private const string MetaTagPlusHead = "<head>\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />\r\n</head>\r\n";

	public const string IsWebPartAttribute = "WebPart";

	public const string StorageKeyAttribute = "__WebPartId";

	public const string ID = "ID";

	public const string ExpandedXmlAttribute = "__designer:ExpandedXmlDef";

	public const string DesignerAttribute = "__AllowXSLTEditing";

	public const string PreviewAttribute = "__Preview";

	public const string PreviewDir = "__expr-val-dir";

	public const string ErrorAttribute = "__Error";

	public const string VSDesignerPreviewAttribute = "__designer:Preview";

	public const string VSDesignerErrorAttribute = "__designer:Error";

	public const string VSDesignerIsClosedAttributge = "__designer:IsClosed";

	public const string MarkupTypeAttribute = "__MarkupType";

	public const string HeightAttribute = "Height";

	public const string WidthAttribute = "Width";

	public const string XMLMarkup = "xmlmarkup";

	public const string VSAttributeMarkup = "vsattributemarkup";

	public const string ZoneTemplateTag = "ZoneTemplate";

	public const string SPWebPartConnectionsTag = "SPWebPartConnections";

	public const string OrphanedPartsZoneId = "__WebPartPageLibraryZone__";

	public const string InsertedProxyWebPartManagerId = "__ProxyWebPartManagerForConnections__";

	private static readonly Regex AssemblyRegex = new Regex("^[a-zA-Z_][a-zA-Z0-9_.\\s,-=]*$", RegexOptions.Compiled);

	private static readonly Regex NamespaceRegex = new Regex("^[a-zA-Z_][a-zA-Z0-9_]*(\\.[a-zA-Z_][a-zA-Z0-9_]*)*$", RegexOptions.Compiled);

	private static readonly string XslTagPrefix = "xsl";

	private static readonly string MsoTagPrefix = "mso";

	private static readonly string SoapTagPrefix = "soap";

	private static readonly string SharePointTagPrefix = "sharepoint";

	private static readonly string WssucTagPrefix = "wssuc";

	private static readonly string WssucwTagPrefix = "wssucw";

	private static readonly string SPWebcontrolsNamespace = "Microsoft.SharePoint.WebControls";

	private static readonly string SPAssembly = "Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static readonly string SharePointWebControlsTagPrefix = "sharepointwebcontrols";

	private static readonly string PublishingWebControlsTagPrefix = "publishingwebcontrols";

	private static readonly string PublishingRibbonTagPrefix = "publishingribbon";

	private static readonly string PublishingWebControlsNamespace = "Microsoft.SharePoint.Publishing.WebControls";

	private static readonly string PublishingAssembly = "Microsoft.SharePoint.Publishing, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static readonly string ApplicationPagesTagPrefix = "applicationpages";

	private static readonly string ApplicationPagesNamespace = "Microsoft.SharePoint.ApplicationPages.WebControls";

	private static readonly string SPPortalWebcontrolsTagPrefix = "spswc";

	private static readonly string SPPortalWebcontrolsNamespace = "Microsoft.SharePoint.Portal.WebControls";

	private static readonly string SPPortalAssembly = "Microsoft.SharePoint.Portal, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static readonly string WebPartPagesTagPrefix = "webpartpages";

	private static readonly string WebPartPagesNamespace = "Microsoft.SharePoint.WebPartPages";

	private static readonly string SystemWebUINamespace = "System.Web.UI";

	private static readonly string SystemWebExtensionsAssembly = "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	private static readonly string RegisterTagPrefixPropertyKey = "RegisterTagPrefixJson";

	private static readonly ISet<string> AllowedTagPrefixesWhichAreNotWebControls = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { XslTagPrefix, MsoTagPrefix, SoapTagPrefix };

	private static readonly Lazy<IReadOnlyList<TagPrefixRegistration>> _farmTagPrefixes = new Lazy<IReadOnlyList<TagPrefixRegistration>>(LoadFromFarm);

	private static readonly IReadOnlyList<TagPrefixRegistration> EmptyTagPrefixList = new TagPrefixRegistration[0];

	internal static readonly Regex tagRegex = new TagRegex();

	internal static readonly Regex directiveRegex = new DirectiveRegex();

	internal static readonly Regex endtagRegex = new EndTagRegex();

	internal static readonly Regex aspCodeRegex = new AspCodeRegex();

	internal static readonly Regex aspExprRegex = new AspExprRegex();

	internal static readonly Regex aspEncodedExprRegex = new AspEncodedExprRegex();

	internal static readonly Regex databindExprRegex = new DatabindExprRegex();

	internal static readonly Regex commentRegex = new CommentRegex();

	internal static readonly Regex includeRegex = new IncludeRegex();

	internal static readonly Regex textRegex = new TextRegex();

	private static readonly HashSet<string> s_allowedDirectiveProperty = new HashSet<string> { "tagprefix", "namespace", "assembly" };

	private static char[] traversalChars = new char[1] { '.' };

	private SPLimitedWebPartManager _limitedManager;

	private ArrayList _expandableElements;

	private ArrayList _staticWebParts = new ArrayList();

	private ArrayList _orphanedParts;

	private string _autoRegDirectives = string.Empty;

	private int _autoRegDirectivesPos;

	private bool _metaTagPosFound;

	private bool _orphanedPartsZonePosFound;

	private int _nextPrefix;

	private ExpandableElement _lastZoneElement;

	private bool _firstZoneElement = true;

	private bool _dynamicConnectionsAlreadyInsertedInsideWebPartManager;

	private ExpandableElement _lastClosingContentElem;

	private IServerDocumentDesigner _documentDesigner;

	private SPBehaviorInternal _behavior;

	private bool _parseComplete;

	private int LastRegisteredPrefixPos;

	private int LastUserControlPrefixPos;

	private Dictionary<Control, IServerElementDesigner> _orphanedWebPartDesignerData;

	private bool _attachedToMasterPage;

	private bool _isMasterPage;

	internal Dictionary<Control, IServerElementDesigner> OrphanedWebPartDesignerData
	{
		get
		{
			if (_orphanedWebPartDesignerData == null)
			{
				_orphanedWebPartDesignerData = new Dictionary<Control, IServerElementDesigner>();
			}
			return _orphanedWebPartDesignerData;
		}
	}

	protected override bool IgnoreDuplicateAttributes => true;

	private static IReadOnlyList<TagPrefixRegistration> LoadFromFarm()
	{
		//IL_007d: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			return EmptyTagPrefixList;
		}
		string text = local.Properties[RegisterTagPrefixPropertyKey] as string;
		if (string.IsNullOrEmpty(text))
		{
			return EmptyTagPrefixList;
		}
		try
		{
			ULS.SendTraceTag(503842845u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Read farm-level TagPrefix registrations from property '{0}'. JSON value: {1}.", RegisterTagPrefixPropertyKey, text);
			List<TagPrefixRegistration> list = JsonConvert.DeserializeObject<List<TagPrefixRegistration>>(text);
			return list ?? EmptyTagPrefixList;
		}
		catch (JsonException ex)
		{
			JsonException ex2 = ex;
			ULS.SendTraceTag(503849217u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load farm-level TagPrefix registrations from property '{0}' due to invalid JSON. Error: {1}", RegisterTagPrefixPropertyKey, ((Exception)(object)ex2).Message);
			return EmptyTagPrefixList;
		}
	}

	private static bool IsAssemblyNamespaceValid(string assemblyName, string namespaceName)
	{
		if (!string.IsNullOrEmpty(assemblyName) && !string.IsNullOrEmpty(namespaceName) && AssemblyRegex.IsMatch(assemblyName))
		{
			return NamespaceRegex.IsMatch(namespaceName);
		}
		return false;
	}

	internal static bool VerifySPDControlMarkup(string dscXml)
	{
		ULS.SendTraceTag(590914693u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VerifySPDControlMarkup: (Should not be called) Verify control markup to determine if to ignore Parser filter.");
		return false;
	}

	internal static void VerifyControlOnSafeList(string dscXml, RegisterDirectiveManager registerDirectiveManager, SPWeb web, bool blockServerSideIncludes = false, bool blockPropertyTraversal = false)
	{
		Hashtable hashtable = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
		Hashtable hashtable2 = new Hashtable();
		List<string> list = new List<string>();
		InitializeRegisterTable(hashtable, registerDirectiveManager);
		ParseStringInternal(dscXml, hashtable2, hashtable, list, blockPropertyTraversal);
		foreach (object value in hashtable.Values)
		{
			ArrayList arrayList = (ArrayList)value;
			foreach (Triplet item4 in arrayList)
			{
				if (string.IsNullOrEmpty((string)item4.Third))
				{
					string assemblyName = (string)item4.Second;
					string namespaceName = (string)item4.First;
					if (!IsAssemblyNamespaceValid(assemblyName, namespaceName))
					{
						ULS.SendTraceTag(504656268u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Register directive(s) contains invalid values");
						throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe"));
					}
				}
			}
		}
		if (blockServerSideIncludes && list.Count > 0)
		{
			ULS.SendTraceTag(42059668u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VerifyControlOnSafeList: Blocking control XML due to unsafe server side includes");
			throw new ArgumentException("Unsafe server-side includes", "dscXml");
		}
		foreach (DictionaryEntry item5 in hashtable2)
		{
			Tuple<string, string, bool, bool> tuple = (Tuple<string, string, bool, bool>)item5.Value;
			string item = tuple.Item1;
			string text = tuple.Item2.ToLower(CultureInfo.InvariantCulture);
			bool item2 = tuple.Item3;
			bool item3 = tuple.Item4;
			if (hashtable.ContainsKey(text))
			{
				ArrayList arrayList2 = (ArrayList)hashtable[text];
				string unsafeErrorMessage = null;
				bool flag = false;
				int i = 0;
				for (int count = arrayList2.Count; i < count; i++)
				{
					Triplet triplet2 = (Triplet)arrayList2[i];
					string text2 = (string)triplet2.Third;
					if (!string.IsNullOrEmpty(text2))
					{
						string strA = (string)triplet2.First;
						if (string.Compare(strA, item, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
						{
							string urlServerRelative = text2;
							urlServerRelative = NormalizeControlSrcPath(web, urlServerRelative);
							if (!web.SafeControls.IsSafeControl(web.IsAppWeb, urlServerRelative))
							{
								throw new SafeControls.UnsafeControlException(SPResource.GetString("UserControlNotSafeControl", text2, web.Url));
							}
							flag = true;
						}
						continue;
					}
					string text3 = (string)triplet2.First + "." + item;
					string text4 = (string)triplet2.Second;
					Type type = null;
					try
					{
						type = PageParser.GetControlType(text4, text3, throwOnTypeNotFound: true);
					}
					catch (Exception ex)
					{
						if (!(ex is TypeLoadException) && !(ex is FileNotFoundException) && !(ex is BadImageFormatException))
						{
							throw;
						}
						if (i < count - 1 || flag)
						{
							continue;
						}
						ULS.SendTraceTag(504656267u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping tagType {0}:{1} tagPrefix={2} controlName={3}", text4, text3, text, item);
						throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe"));
					}
					if (!web.SafeControls.IsSafeControl(web.IsAppWeb, type, blockPropertyTraversal, item3, out unsafeErrorMessage))
					{
						if (blockPropertyTraversal && item3)
						{
							ULS.SendTraceTag(539813467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unsafe control={0} for having property traversal char in attribute value.", type.AssemblyQualifiedName);
							throw new SafeControls.UnsafeControlException(unsafeErrorMessage);
						}
						if (item2 || type.IsSubclassOf(typeof(Control)))
						{
							throw new SafeControls.UnsafeControlException(unsafeErrorMessage);
						}
					}
					else
					{
						flag = true;
					}
				}
				continue;
			}
			ULS.SendTraceTag(504656266u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping tagType {0}:{1}.", text, item);
			throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe"));
		}
	}

	private static string NormalizeControlSrcPath(SPWeb web, string urlServerRelative)
	{
		if (urlServerRelative.StartsWith("~"))
		{
			urlServerRelative = urlServerRelative.Substring(1);
		}
		if (!string.IsNullOrEmpty(urlServerRelative))
		{
			string text = urlServerRelative;
			try
			{
				Uri baseUri = new Uri("http://localhost");
				urlServerRelative = new Uri(baseUri, urlServerRelative).AbsolutePath;
				if (!string.Equals(urlServerRelative, text, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(503317127u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Path was normalized in control Src: '" + text + "' normalized to '" + urlServerRelative + "'");
				}
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(503317126u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Malformed URI in control Src blocked as unsafe: '" + text + "'");
				throw new SafeControls.UnsafeControlException(SPResource.GetString("UserControlNotSafeControl", text, web.ID));
			}
		}
		return urlServerRelative;
	}

	private static void EnsureNamespacesRegisteredFromFarm(Hashtable typeNames)
	{
		IReadOnlyList<TagPrefixRegistration> value = _farmTagPrefixes.Value;
		if (value == null || value.Count == 0)
		{
			return;
		}
		foreach (TagPrefixRegistration item in value)
		{
			if (item != null && !string.IsNullOrEmpty(item.TagPrefix) && !string.IsNullOrEmpty(item.Namespace) && !string.IsNullOrEmpty(item.Assembly))
			{
				EnsureNamespaceRegistered(typeNames, item.TagPrefix, item.Namespace, item.Assembly);
			}
		}
	}

	private static bool IsTagPrefixWhiteListed(string szControlPrefix, string szControlName = "")
	{
		bool flag = !string.IsNullOrEmpty(szControlPrefix) && AllowedTagPrefixesWhichAreNotWebControls.Contains(szControlPrefix);
		bool flag2 = false;
		if (!flag)
		{
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				flag2 = local.ContainsGenericAllowedListValue(SPFarm.AllowedTagPrefixesWhichAreNotWebControlsListName, szControlPrefix);
			}
			if (flag2)
			{
				ULS.SendTraceTag(503849216u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping security validation for tagType {0}:{1} because its tag prefix {0} is allow-listed by admin in the farm configuration list {2}", szControlPrefix, szControlName, SPFarm.AllowedTagPrefixesWhichAreNotWebControlsListName);
			}
		}
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	private static void InitializeRegisterTable(Hashtable typeNames, RegisterDirectiveManager registerDirectiveManager)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new Triplet("System.Web.UI.WebControls", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", string.Empty));
		arrayList.Add(new Triplet(SystemWebUINamespace, SystemWebExtensionsAssembly, string.Empty));
		typeNames["asp"] = arrayList;
		if (registerDirectiveManager != null)
		{
			foreach (RegisterDirective item in (RegisterDirectiveCollection)registerDirectiveManager.AllDirectives)
			{
				RegisterDirective val = item;
				string text = val.TagPrefix;
				if (!string.IsNullOrEmpty(text))
				{
					text = text.ToLower(CultureInfo.InvariantCulture);
				}
				if (text.Equals(XslTagPrefix, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(504234701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Registration of the xsl tagPrefix found");
					throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe"));
				}
				if (text.Equals(MsoTagPrefix, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(504234700u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Registration of the mso tagPrefix found");
					throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe"));
				}
				if (IsTagPrefixWhiteListed(text))
				{
					ULS.SendTraceTag(503849187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Registration of the {0} tagPrefix found", text);
					throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe"));
				}
				if (val.IsUserControl)
				{
					string src = val.Src;
					string tagName = val.TagName;
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(src) && !string.IsNullOrEmpty(tagName))
					{
						if (!typeNames.ContainsKey(text))
						{
							typeNames[text] = new ArrayList();
						}
						arrayList = (ArrayList)typeNames[text];
						arrayList.Add(new Triplet(tagName, string.Empty, src));
						string text2 = val.Namespace;
						string assembly = val.Assembly;
						if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(assembly))
						{
							ULS.SendTraceTag(503317518u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Register directive has both Src and Namespace/Assembly attributes");
							arrayList.Add(new Triplet(text2, assembly, string.Empty));
						}
					}
					continue;
				}
				string text3 = val.Namespace;
				string assembly2 = val.Assembly;
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(assembly2))
				{
					if (!typeNames.ContainsKey(text))
					{
						typeNames[text] = new ArrayList();
					}
					arrayList = (ArrayList)typeNames[text];
					arrayList.Add(new Triplet(text3, assembly2, string.Empty));
				}
			}
		}
		EnsureNamespaceRegistered(typeNames, SharePointTagPrefix, SPWebcontrolsNamespace, SPAssembly);
		EnsureNamespaceRegistered(typeNames, SharePointWebControlsTagPrefix, SPWebcontrolsNamespace, SPAssembly);
		EnsureNamespaceRegistered(typeNames, PublishingWebControlsTagPrefix, PublishingWebControlsNamespace, PublishingAssembly);
		EnsureNamespaceRegistered(typeNames, ApplicationPagesTagPrefix, ApplicationPagesNamespace, SPAssembly);
		EnsureNamespaceRegistered(typeNames, SPPortalWebcontrolsTagPrefix, SPPortalWebcontrolsNamespace, SPPortalAssembly);
		EnsureNamespaceRegistered(typeNames, WssucTagPrefix, SPWebcontrolsNamespace, SPAssembly);
		EnsureNamespaceRegistered(typeNames, WssucwTagPrefix, SPWebcontrolsNamespace, SPAssembly);
		EnsureNamespaceRegistered(typeNames, PublishingRibbonTagPrefix, PublishingWebControlsNamespace, PublishingAssembly);
		EnsureNamespaceRegistered(typeNames, WebPartPagesTagPrefix, WebPartPagesNamespace, SPAssembly);
		EnsureNamespacesRegisteredFromFarm(typeNames);
	}

	private static void EnsureNamespaceRegistered(Hashtable typeNames, string tagPrefix, string namespaceName, string assemblyName)
	{
		ArrayList arrayList = (ArrayList)(typeNames.ContainsKey(tagPrefix) ? ((ArrayList)typeNames[tagPrefix]) : (typeNames[tagPrefix] = new ArrayList()));
		arrayList.Add(new Triplet(namespaceName, assemblyName, string.Empty));
	}

	private static void HandleDirectiveMatch(Match match, Hashtable typeNames)
	{
		CaptureCollection captures = match.Groups["attrname"].Captures;
		CaptureCollection captures2 = match.Groups["attrval"].Captures;
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		for (int i = 0; i < captures.Count; i++)
		{
			string strA = captures[i].ToString();
			string text6 = SPHttpUtility.HtmlDecode(captures2[i].ToString())?.Trim();
			if (string.Compare(strA, "tagprefix", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text = text6;
				if (!string.IsNullOrEmpty(text))
				{
					text = text.ToLower(CultureInfo.InvariantCulture);
				}
			}
			else if (string.Compare(strA, "namespace", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text2 = text6;
			}
			else if (string.Compare(strA, "assembly", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text3 = text6;
			}
			else if (string.Compare(strA, "tagname", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text4 = text6;
			}
			else if (string.Compare(strA, "src", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text5 = text6;
			}
		}
		if (string.IsNullOrWhiteSpace(text) || PageParser.ContainsWhiteSpace(text))
		{
			return;
		}
		if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5))
		{
			if (!typeNames.ContainsKey(text))
			{
				typeNames[text] = new ArrayList();
			}
			ArrayList arrayList = (ArrayList)typeNames[text];
			arrayList.Add(new Triplet(text4, string.Empty, text5));
		}
		if (!string.IsNullOrEmpty(text3) || !string.IsNullOrEmpty(text2))
		{
			if (!string.IsNullOrEmpty(text5))
			{
				ULS.SendTraceTag(503317517u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Register directive has both Src and Namespace/Assembly attributes");
			}
			if (!typeNames.ContainsKey(text))
			{
				typeNames[text] = new ArrayList();
			}
			ArrayList arrayList2 = (ArrayList)typeNames[text];
			arrayList2.Add(new Triplet(text2, text3, string.Empty));
		}
	}

	internal static bool ParseSPDStringInternals(string text)
	{
		int num = 0;
		int num2 = text.LastIndexOf('>');
		bool flag = false;
		do
		{
			Match match;
			if ((match = textRegex.Match(text, num)).Success)
			{
				num = match.Index + match.Length;
			}
			if (num == text.Length)
			{
				break;
			}
			if ((match = directiveRegex.Match(text, num)).Success)
			{
				try
				{
					CaptureCollection captures = match.Groups["attrname"].Captures;
					if (captures.Count > 0 && string.Compare(captures[0].ToString(), "register", StringComparison.OrdinalIgnoreCase) != 0)
					{
						return false;
					}
					for (int i = 1; i < captures.Count; i++)
					{
						string text2 = captures[i].ToString();
						if (!s_allowedDirectiveProperty.Contains(text2.ToLowerInvariant()))
						{
							return false;
						}
					}
				}
				catch (Exception)
				{
					return false;
				}
			}
			else if (num2 > num && (match = tagRegex.Match(text, num)).Success)
			{
				try
				{
					string value = match.Groups["tagname"].Value;
					value = value.Trim().ToLowerInvariant();
					if (value.Contains("objectdatasource"))
					{
						flag = true;
					}
				}
				catch (Exception)
				{
					return false;
				}
				if (flag)
				{
					ULS.SendTraceTag(595096256u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "SPD markup {0} is not supported.", text);
					throw new NotSupportedException("asp:objectdatasource is not supported");
				}
			}
			num = ((match != null && match.Success) ? (match.Index + match.Length) : (num + 1));
		}
		while (num != text.Length);
		return true;
	}

	private static void ParseStringInternal(string text, Hashtable controls, Hashtable typeNames, IList<string> includes, bool blockPropertyTraversal)
	{
		Stack<string> tags = new Stack<string>();
		BitVector32 flags = new BitVector32(0);
		int num = 0;
		int num2 = text.LastIndexOf('>');
		do
		{
			Match match;
			if ((match = textRegex.Match(text, num)).Success)
			{
				num = match.Index + match.Length;
			}
			if (num == text.Length)
			{
				break;
			}
			bool flag = false;
			if (!flags[2] && (match = directiveRegex.Match(text, num)).Success)
			{
				try
				{
					HandleDirectiveMatch(match, typeNames);
				}
				catch (Exception)
				{
				}
			}
			else if ((match = includeRegex.Match(text, num)).Success)
			{
				try
				{
					Group obj = match.Groups["filename"];
					includes.Add(obj.Value);
				}
				catch (Exception)
				{
				}
			}
			else if (!(match = commentRegex.Match(text, num)).Success && (flags[2] || !(match = aspExprRegex.Match(text, num)).Success) && (flags[2] || !(match = aspEncodedExprRegex.Match(text, num)).Success) && (flags[2] || !(match = databindExprRegex.Match(text, num)).Success) && !(match = aspCodeRegex.Match(text, num)).Success)
			{
				if (!flags[2] && num2 > num && (match = tagRegex.Match(text, num)).Success)
				{
					try
					{
						if (!HandleTagMatch(match, controls, blockPropertyTraversal, flags, tags))
						{
							flag = true;
						}
					}
					catch (Exception)
					{
					}
				}
				else if ((match = endtagRegex.Match(text, num)).Success && !HandleEndTagMatch(match, flags, tags))
				{
					flag = true;
				}
			}
			num = ((match != null && match.Success && !flag) ? (match.Index + match.Length) : (num + 1));
		}
		while (num != text.Length);
	}

	private static bool MaybeTerminateControl(string tagName, Stack<string> tags)
	{
		if (tags == null || tags.Count == 0)
		{
			return true;
		}
		string strA = tags.Peek();
		if (string.Compare(strA, tagName, StringComparison.OrdinalIgnoreCase) == 0)
		{
			tags.Pop();
			return true;
		}
		return false;
	}

	private static bool HandleEndTagMatch(Match match, BitVector32 flags, Stack<string> tags)
	{
		string value = match.Groups["tagname"].Value;
		if (flags[2])
		{
			if (string.Compare(value, "script", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			flags[2] = false;
			return true;
		}
		return MaybeTerminateControl(value, tags);
	}

	private static bool HandleTagMatch(Match match, Hashtable controls, bool blockPropertyTraversal, BitVector32 flags, Stack<string> tags = null)
	{
		CaptureCollection captures = match.Groups["attrname"].Captures;
		CaptureCollection captures2 = match.Groups["attrval"].Captures;
		bool flag = false;
		int num = -1;
		string empty = string.Empty;
		string text = string.Empty;
		string text2 = string.Empty;
		bool flag2 = false;
		bool flag3 = false;
		empty = match.Groups["tagname"].Value;
		num = empty.IndexOf(':');
		if (num > 0 && num < empty.Length - 1)
		{
			text = empty.Substring(num + 1);
			text2 = empty.Substring(0, num);
			if (!text2.Equals(XslTagPrefix, StringComparison.OrdinalIgnoreCase) && !text2.Equals(MsoTagPrefix, StringComparison.OrdinalIgnoreCase) && !IsTagPrefixWhiteListed(text2, text))
			{
				flag3 = true;
			}
		}
		for (int i = 0; i < captures.Count; i++)
		{
			string strA = captures[i].ToString();
			string text3 = captures2[i].ToString();
			if (!flag2 && string.Compare(strA, "runat", StringComparison.OrdinalIgnoreCase) == 0 && !string.IsNullOrEmpty(text3))
			{
				flag2 = true;
			}
			if (blockPropertyTraversal && !flag && !string.IsNullOrEmpty(text3) && (text3.IndexOfAny(traversalChars) >= 0 || SPHttpUtility.HtmlDecode(text3).IndexOfAny(traversalChars) >= 0))
			{
				flag = true;
			}
		}
		bool flag4 = (flags[1] = flag2 || flag3);
		if (flag4 || (flag && blockPropertyTraversal))
		{
			if (num > 0 && num < empty.Length - 1)
			{
				controls[empty] = new Tuple<string, string, bool, bool>(text, text2, flag2, flag);
			}
			string value = match.Groups["tagname"].Value;
			bool success = match.Groups["empty"].Success;
			if (string.Compare(value, "script", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (!success)
				{
					flags[2] = true;
				}
			}
			else if (!success)
			{
				tags?.Push(value);
			}
			return true;
		}
		return false;
	}

	private void InitCommon(Uri pageUri)
	{
		_currentServerControlsMax = SafeModeSettings.SafeModeDefaults.MaxControls * 2;
		_isMasterPage = pageUri.AbsoluteUri.EndsWith(".master");
		_expandableElements = new ArrayList();
	}

	public EditingPageParser(Uri pageUri, string editableRegionText, SPWeb spWeb)
		: base(pageUri, editableRegionText, spWeb, getControlUsingAspNetParser: true)
	{
		_behavior = SPBehaviorInternal.Version3;
		InitCommon(pageUri);
	}

	public EditingPageParser(Uri pageUri, string pageText, SPWeb spWeb, SPLimitedWebPartManager limitedManager, SPBehaviorInternal behavior)
		: base(pageUri, pageText, spWeb, behavior == SPBehaviorInternal.Version3)
	{
		if (limitedManager == null)
		{
			throw new ArgumentNullException("manager");
		}
		_limitedManager = limitedManager;
		_behavior = behavior;
		InitCommon(pageUri);
		_orphanedParts = new ArrayList(limitedManager.WebParts.Count);
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in limitedManager.WebParts)
		{
			_orphanedParts.Add(webPart);
		}
		if (limitedManager.WebParts.Count - limitedManager.WebPartManager.ClosedWebPartCount > Utility.ConfigSettings.MaxZoneParts * 2)
		{
			string text = WebPartPageResource.GetString("TooManyWebParts");
			ULSEvent.eventULS5770.Send(limitedManager.WebPartManager.FullUrl.ToString(), text);
			throw new MaxZonePartsExceededException(text);
		}
	}

	private bool IsTagRegistered(string name)
	{
		if (_parseComplete)
		{
			if (LastRegisteredPrefixPos < _listPrefixes.Count)
			{
				PageParser.RegisterTagPrefixes(_listPrefixes, _documentDesigner, ref LastRegisteredPrefixPos);
			}
			if (LastUserControlPrefixPos < _userControlPrefixes.Count)
			{
				PageParser.RegisterTagPrefixes(_userControlPrefixes, _documentDesigner, ref LastUserControlPrefixPos);
			}
			return _documentDesigner.IsTagRegistered(name);
		}
		if (LastRegisteredPrefixPosParsing < _listPrefixes.Count)
		{
			PageParser.RegisterTagPrefixes(_listPrefixes, _parsingDocumentDesigner, ref LastRegisteredPrefixPosParsing);
		}
		if (LastUserControlPrefixPosParsing < _userControlPrefixes.Count)
		{
			PageParser.RegisterTagPrefixes(_userControlPrefixes, _parsingDocumentDesigner, ref LastUserControlPrefixPosParsing);
		}
		return _parsingDocumentDesigner.IsTagRegistered(name);
	}

	private void UpdateListPrefixesIfNecessary(IServerDocumentDesigner serverDocumentDesigner)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		RegisterDirectiveManager registerDirectiveManager = serverDocumentDesigner.GetRegisterDirectiveManager();
		if (registerDirectiveManager == null)
		{
			return;
		}
		foreach (RegisterDirective pageDirective in registerDirectiveManager.PageDirectives)
		{
			RegisterDirective val = pageDirective;
			if (!val.IsImplicit && !_listPrefixes.Contains(val.TagPrefix))
			{
				_listPrefixes.Add(val.TagPrefix, PageParser.CreateRegisterDirectiveSuffix(val.Namespace, val.Assembly, val.TagName, val.Src, _pageUri));
			}
		}
		LastRegisteredPrefixPos = _listPrefixes.Count;
	}

	public string RenderForEdit()
	{
		IServerDocumentDesigner val = null;
		IServerDocumentDesigner val2 = null;
		string text = null;
		if (UseVSAttributeMarkup())
		{
			ServerWebApplication webApplication = new ServerWebApplication(_spWeb, _limitedManager, _pageUri);
			val2 = PageParser.CreateAndInitializeDocumentDesigner(_pageUri.AbsolutePath, _spWeb, _pageUri.AbsolutePath, null, MarkupOption.PropertiesOnly, (IServerWebApplication)(object)webApplication);
			val = PageParser.CreateAndInitializeDocumentDesigner(_pageUri.AbsolutePath, _spWeb, _pageUri.AbsolutePath, null, MarkupOption.PreviewAndProperties, (IServerWebApplication)(object)webApplication);
			if (SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(_spWeb, _pageUri.OriginalString);
			}
		}
		try
		{
			return RenderForEdit(val2, val, ParseLevel.Outer);
		}
		finally
		{
			if (val2 != null)
			{
				val2.Destroy();
			}
			if (val != null)
			{
				val.Destroy();
			}
		}
	}

	public string RenderForEdit(IServerDocumentDesigner parsingDocumentDesigner, IServerDocumentDesigner serverDocumentDesigner, ParseLevel parseLevel)
	{
		if (UseVSAttributeMarkup())
		{
			UpdateListPrefixesIfNecessary(serverDocumentDesigner);
			_parsingDocumentDesigner = parsingDocumentDesigner;
			_documentDesigner = serverDocumentDesigner;
		}
		try
		{
			try
			{
				Parse(inDesign: true);
			}
			catch (SafeControls.UnsafeControlException)
			{
				throw;
			}
			catch
			{
			}
			_parseComplete = true;
			bool flag = false;
			if (parseLevel == ParseLevel.Outer)
			{
				_ = _limitedManager.WebPartManager;
				foreach (System.Web.UI.WebControls.WebParts.WebPart orphanedPart in _orphanedParts)
				{
					_ = orphanedPart;
					if (_stsPrefix == null)
					{
						_stsPrefix = GenerateNextPrefix();
						Type typeFromHandle = typeof(Microsoft.SharePoint.WebPartPages.WebPart);
						_listPrefixes.Add(_stsPrefix, new AssemblyNamespace(typeFromHandle.Assembly, typeFromHandle.Namespace));
						_autoRegDirectives = _autoRegDirectives.Insert(0, "<%@ Register TagPrefix=\"" + _stsPrefix + "\" Namespace=\"" + typeFromHandle.Namespace + "\" Assembly=\"" + typeFromHandle.Assembly.FullName + "\" %>\r\n");
					}
				}
				if (_lastZoneElement != null && _orphanedParts.Count > 0)
				{
					_lastZoneElement.ChildWebParts.AddRange(_orphanedParts);
					flag = true;
				}
			}
			if (UseVSAttributeMarkup())
			{
				if (LastRegisteredPrefixPos < _listPrefixes.Count)
				{
					PageParser.RegisterTagPrefixes(_listPrefixes, _documentDesigner, ref LastRegisteredPrefixPos);
				}
				try
				{
					foreach (ExpandableElement expandableElement3 in _expandableElements)
					{
						TagParser tagParser = expandableElement3.TagParser;
						if (IsTagRegistered(tagParser.Name) && ((expandableElement3.ChildWebParts == null && (expandableElement3.Type == ExpandableElementType.VSAttributeSerializable || (expandableElement3.Type == ExpandableElementType.WebPart && VSAttributeSerializable(expandableElement3.Control)))) || expandableElement3.Type == ExpandableElementType.WebPartZone))
						{
							expandableElement3.ElementDesigner = _documentDesigner.CreateElementDesigner((IServerElementMarkup)(object)new ServerElementMarkupTag(tagParser), false);
						}
						if (expandableElement3.ChildWebParts == null)
						{
							continue;
						}
						foreach (System.Web.UI.WebControls.WebParts.WebPart childWebPart in expandableElement3.ChildWebParts)
						{
							if (VSAttributeSerializable(childWebPart))
							{
								if (childWebPart is Microsoft.SharePoint.WebPartPages.WebPart)
								{
									((Microsoft.SharePoint.WebPartPages.WebPart)childWebPart)._serializeAll = true;
									TypeDescriptor.AddAttributes(childWebPart, new ParseChildrenAttribute(childrenAsProperties: true));
								}
								CreateAndRegisterWebPartTag(childWebPart.GetType());
								IServerElementDesigner value = _documentDesigner.AddControlToZone((Control)childWebPart, (string)expandableElement3.TagParser.Attributes["ID"], true);
								expandableElement3.WebPartDesignerData.Add(childWebPart, value);
							}
						}
					}
					if (_lastZoneElement == null && _orphanedParts.Count > 0 && parseLevel == ParseLevel.Outer)
					{
						foreach (System.Web.UI.WebControls.WebParts.WebPart orphanedPart2 in _orphanedParts)
						{
							if (VSAttributeSerializable(orphanedPart2))
							{
								if (orphanedPart2 is Microsoft.SharePoint.WebPartPages.WebPart)
								{
									((Microsoft.SharePoint.WebPartPages.WebPart)orphanedPart2)._serializeAll = true;
									TypeDescriptor.AddAttributes(orphanedPart2, new ParseChildrenAttribute(childrenAsProperties: true));
								}
								CreateAndRegisterWebPartTag(orphanedPart2.GetType());
								IServerElementDesigner value2 = _documentDesigner.AddControlToZone((Control)orphanedPart2, "__WebPartPageLibraryZone__", true);
								OrphanedWebPartDesignerData.Add(orphanedPart2, value2);
							}
						}
					}
					_documentDesigner.OnLoadComplete(true);
				}
				catch
				{
				}
			}
			StringBuilder stringBuilder = new StringBuilder(_pageText.Length * 2);
			int num = 0;
			foreach (ExpandableElement expandableElement4 in _expandableElements)
			{
				TagParser tagParser2 = expandableElement4.TagParser;
				stringBuilder.Append(_pageText.Substring(num, tagParser2.StartPos - num));
				if (expandableElement4.Type == ExpandableElementType.WebPart && !VSAttributeSerializable(expandableElement4.Control) && !tagParser2.ContainsAttribute("WebPart"))
				{
					tagParser2.AddAttribute("WebPart", "true");
					if (expandableElement4.ErrorMessage != null)
					{
						tagParser2.ModifyAttribute("__Error", expandableElement4.ErrorMessage);
					}
				}
				if (expandableElement4.Type == ExpandableElementType.WebPart && VSAttributeSerializable(expandableElement4.Control))
				{
					AddAttributesToMarkup(tagParser2, expandableElement4.Control, bAddWebPartId: false, string.Empty, _spWeb);
				}
				else if (IsV2PreviewableType(expandableElement4) && (expandableElement4.Type != ExpandableElementType.WebPart || !VSAttributeSerializable(expandableElement4.Control)) && !tagParser2.ContainsAttribute("__Preview"))
				{
					expandableElement4.Preview = GetControlDesignTimeHtml(expandableElement4.Control);
					tagParser2.AddAttribute("__Preview", expandableElement4.Preview);
				}
				else if (expandableElement4.Type == ExpandableElementType.Html && tagParser2.Attributes != null)
				{
					string text = tagParser2.Attributes["dir"] as string;
					if (!string.IsNullOrEmpty(text))
					{
						text = _documentDesigner.EvaluateExpression(text);
						if (!string.IsNullOrEmpty(text))
						{
							tagParser2.ModifyAttribute("__expr-val-dir", text);
						}
					}
				}
				if (expandableElement4.Type == ExpandableElementType.Error)
				{
					tagParser2.ModifyAttribute("__Error", expandableElement4.ErrorMessage);
				}
				if (!_isMasterPage)
				{
					if (expandableElement4.Type == ExpandableElementType.BodyOrForm)
					{
						if (!_metaTagPosFound)
						{
							stringBuilder.Append("<head>\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />\r\n</head>\r\n");
						}
					}
					else if (parseLevel == ParseLevel.Outer && !flag && _lastZoneElement == null && _orphanedParts.Count > 0 && ((!_attachedToMasterPage && expandableElement4.Type == ExpandableElementType.ClosingForm) || (_attachedToMasterPage && expandableElement4.Type == ExpandableElementType.ClosingContent && _lastClosingContentElem == expandableElement4)))
					{
						RenderOrphanedPartsZone(stringBuilder, _orphanedParts);
						flag = true;
					}
				}
				if (expandableElement4.Type == ExpandableElementType.WebPartZone && !_isMasterPage)
				{
					if (_firstZoneElement)
					{
						_firstZoneElement = false;
						if (!_dynamicConnectionsAlreadyInsertedInsideWebPartManager && _attachedToMasterPage && GetChildConnections().Count > 0)
						{
							CreateProxyWebPartManagerWithConnections(stringBuilder);
						}
					}
					WriteBeginTag(stringBuilder, expandableElement4, tagParser2);
					foreach (System.Web.UI.WebControls.WebParts.WebPart childWebPart2 in expandableElement4.ChildWebParts)
					{
						if (childWebPart2 is Microsoft.SharePoint.WebPartPages.WebPart)
						{
							Microsoft.SharePoint.WebPartPages.WebPart webPart4 = childWebPart2 as Microsoft.SharePoint.WebPartPages.WebPart;
							string text2 = expandableElement4.TagParser.Attributes["FrameType"] as string;
							if (webPart4.ChromeType == PartChromeType.Default && text2 != null)
							{
								try
								{
									FrameType frameType = (FrameType)Enum.Parse(typeof(FrameType), text2, ignoreCase: false);
									webPart4.SetEffectiveChromeType(Microsoft.SharePoint.WebPartPages.WebPart.ConvertToAspPartChromeType(frameType));
								}
								catch
								{
								}
							}
						}
						RenderChildWebPart(stringBuilder, childWebPart2, expandableElement4);
					}
					num = WriteEndTag(stringBuilder, expandableElement4, tagParser2);
				}
				else if (expandableElement4.Type == ExpandableElementType.WebPartManager && expandableElement4.ChildConnections != null && expandableElement4.ChildConnections.Count > 0 && UseVSAttributeMarkup() && !_isMasterPage)
				{
					WriteBeginTag(stringBuilder, expandableElement4, tagParser2);
					stringBuilder.Append(GetConnectionMarkup(expandableElement4));
					num = WriteEndTag(stringBuilder, expandableElement4, tagParser2);
				}
				else if (expandableElement4.Type == ExpandableElementType.EmbeddedFormField)
				{
					ULS.SendTraceTag(1701984361u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Rendering expandable element for EmbeddedFormField.");
					WriteBeginTag(stringBuilder, expandableElement4, tagParser2);
					RenderFormFieldContent(stringBuilder, expandableElement4);
					num = WriteEndTag(stringBuilder, expandableElement4, tagParser2);
				}
				else
				{
					stringBuilder.Append(tagParser2.TagText);
					if (expandableElement4.Type == ExpandableElementType.Head && !_isMasterPage)
					{
						stringBuilder.Append("\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />");
					}
					else if (expandableElement4.Type == ExpandableElementType.HasByteOrderMark)
					{
						_autoRegDirectivesPos = stringBuilder.Length;
					}
					num = tagParser2.EndPos + 1;
				}
			}
			stringBuilder.Append(_pageText.Substring(num));
			if (parseLevel == ParseLevel.Outer && !_isMasterPage)
			{
				if (!flag && _orphanedParts.Count > 0)
				{
					RenderOrphanedPartsZone(stringBuilder, _orphanedParts);
					flag = true;
				}
				try
				{
					if (UseVSAttributeMarkup())
					{
						UpdateAutoRegisterDirectivesFromControlSerializerAddedRegisterDirectives();
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(959983974u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to get newly added register directives from Document Designer. Exception message : {0}\nException callstack : {1}", ex2.Message, ex2.StackTrace);
				}
				if (_autoRegDirectives.Length > 0)
				{
					stringBuilder.Insert(_autoRegDirectivesPos, _autoRegDirectives, 1);
				}
			}
			return stringBuilder.ToString();
		}
		catch (MaxServerControlsExceededException)
		{
			throw;
		}
		catch (IncorrectWebMethodException)
		{
			throw;
		}
		catch
		{
			throw new WebPartPageUserException(SPResource.GetString("GetWebPartPageDocumentError"));
		}
	}

	private void RenderFormFieldContent(StringBuilder output, ExpandableElement elem)
	{
		ULS.SendTraceTag(1701984362u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: RenderingFormFieldContent.");
		string text = ControlPersister.PersistInnerProperties(elem.Control, _documentDesigner.GetDesignerHost());
		if (_spWeb != null)
		{
			VerifyControlOnSafeList(text, null, _spWeb, blockServerSideIncludes: true);
		}
		ULS.SendTraceTag(1701984363u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Content of formfield - {0}", text);
		if (elem.ChildWebParts == null || elem.ChildWebParts.Count == 0)
		{
			ULS.SendTraceTag(1701984364u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: No webparts in form field control.");
			output.Append(text);
			return;
		}
		Dictionary<string, System.Web.UI.WebControls.WebParts.WebPart> dictionary = new Dictionary<string, System.Web.UI.WebControls.WebParts.WebPart>();
		foreach (System.Web.UI.WebControls.WebParts.WebPart childWebPart in elem.ChildWebParts)
		{
			dictionary[childWebPart.ID] = childWebPart;
			ULS.SendTraceTag(1701984365u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Found child webpart {0} in form field control.", childWebPart.ID);
		}
		text = Regex.Replace(text, "<div\\s+([^\\>]*\\s+)?class=\"ms-rtestate-read ms-rte-wpbox\"", "<div class=\"ms-rtestate-read ms-rte-wpbox\" ");
		int num = 6;
		int num2 = text.IndexOf("<div class=\"ms-rtestate-read ms-rte-wpbox", StringComparison.OrdinalIgnoreCase);
		int num3 = 0;
		while (num2 > 0)
		{
			int num4 = text.IndexOf("ms-rtestate-read ", num2 + "<div class=\"ms-rtestate-read ms-rte-wpbox".Length, StringComparison.OrdinalIgnoreCase);
			if (num4 < 0)
			{
				break;
			}
			num4 += "ms-rtestate-read ".Length;
			if (text.Length - num4 > 36)
			{
				string text2 = text.Substring(num4, 36);
				if (SPUtility.IsGuid(text2))
				{
					string text3 = "g_" + text2.Replace("-", "_");
					ULS.SendTraceTag(1701984366u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Found webpart {0} in wiki content.", text3);
					if (dictionary.ContainsKey(text3))
					{
						int i = text.IndexOf("vid_", num4 + 36, StringComparison.OrdinalIgnoreCase);
						if (i > 0)
						{
							for (; i < text.Length && text[i] != '>'; i++)
							{
							}
							if (i < text.Length)
							{
								i++;
							}
							ULS.SendTraceTag(1701984367u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Writing content till beginning of div tag {0}", text.Substring(num3, num2 - num3));
							output.Append(text.Substring(num3, num2 - num3));
							System.Web.UI.WebControls.WebParts.WebPart webPart2 = dictionary[text3];
							ULS.SendTraceTag(1701984368u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Rendering webpart {0} in wiki content.", text3);
							string text4 = RenderZoneWebPartForEdit(webPart2, elem) + "\r\n";
							ULS.SendTraceTag(1701984369u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Rendered version of webpart {0} - {1}", text3, text4);
							output.Append(text4);
							num4 = text.IndexOf("</div>", i, StringComparison.OrdinalIgnoreCase);
							if (num4 > 0)
							{
								i = num4 + num;
								num4 = text.IndexOf("</div>", i, StringComparison.OrdinalIgnoreCase);
								if (num4 > 0)
								{
									num4 += num;
								}
							}
							if (num4 < 0)
							{
								num4 = i;
							}
							num3 = num4;
						}
					}
				}
			}
			num2 = text.IndexOf("<div class=\"ms-rtestate-read ms-rte-wpbox", num4, StringComparison.OrdinalIgnoreCase);
		}
		if (num3 < text.Length)
		{
			ULS.SendTraceTag(1701984370u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Writing content till end {0}", text.Substring(num3, text.Length - num3));
			output.Append(text.Substring(num3, text.Length - num3));
		}
	}

	private void UpdateAutoRegisterDirectivesFromControlSerializerAddedRegisterDirectives()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		RegisterDirectiveManager registerDirectiveManager = _documentDesigner.GetRegisterDirectiveManager();
		foreach (RegisterDirective controlSerializerAddedRegisterDirective in registerDirectiveManager.ControlSerializerAddedRegisterDirectives)
		{
			RegisterDirective val = controlSerializerAddedRegisterDirective;
			if (string.Compare(val.TagPrefix, "asp", ignoreCase: true, CultureInfo.InvariantCulture) != 0 && val.IsCustomControl)
			{
				using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				val.GetHtml((TextWriter)stringWriter, false);
				_autoRegDirectives = _autoRegDirectives.Insert(0, stringWriter.ToString());
			}
		}
	}

	private string GetConnectionMarkup(ExpandableElement elem)
	{
		string empty = string.Empty;
		IDesignerHost designerHost = _documentDesigner.GetDesignerHost();
		if (designerHost == null)
		{
			return empty;
		}
		SPWebPartConnectionCollection connectionCollection = ((elem == null) ? GetChildConnections() : elem.ChildConnections);
		SPWebPartsConnectionBuilder component = new SPWebPartsConnectionBuilder(connectionCollection);
		empty = ControlPersister.PersistInnerProperties(component, designerHost);
		if (_spWeb != null)
		{
			VerifyControlOnSafeList(empty, null, _spWeb, blockServerSideIncludes: true);
		}
		return empty;
	}

	private void WriteBeginTag(StringBuilder output, ExpandableElement elem, TagParser tagParser)
	{
		if (tagParser.IsEmpty)
		{
			output.Append(tagParser.BeginTagText);
		}
		else
		{
			output.Append(tagParser.TagText);
		}
		if (elem.DefaultPropertyChildTag != null && !elem.DefaultPropertyChildTag.IsEmpty)
		{
			int length = elem.DefaultPropertyChildTag.MatchingTag.StartPos - tagParser.EndPos - 1;
			output.Append(_pageText.Substring(tagParser.EndPos + 1, length));
		}
		else if (elem.DefaultPropertyChildTagName != null)
		{
			output.Append("<" + elem.DefaultPropertyChildTagName + ">");
		}
	}

	private int WriteEndTag(StringBuilder output, ExpandableElement elem, TagParser tagParser)
	{
		if (elem.DefaultPropertyChildTagName != null)
		{
			output.Append("</" + elem.DefaultPropertyChildTagName + ">");
		}
		output.Append(tagParser.EndTagText);
		if (tagParser.IsEmpty)
		{
			return tagParser.EndPos + 1;
		}
		return tagParser.MatchingTag.EndPos + 1;
	}

	private void RenderChildWebPart(StringBuilder output, System.Web.UI.WebControls.WebParts.WebPart part, ExpandableElement elem)
	{
		if (part is Microsoft.SharePoint.WebPartPages.ErrorWebPart)
		{
			output.Append(RenderZoneErrorWebPart(part as Microsoft.SharePoint.WebPartPages.ErrorWebPart) + "\r\n");
		}
		else
		{
			output.Append(RenderZoneWebPartForEdit(part, elem) + "\r\n");
		}
	}

	private void CreateProxyWebPartManagerWithConnections(StringBuilder output)
	{
		output.Append("<" + _stsPrefix + ":SPProxyWebPartManager runat=\"server\" ID=\"__ProxyWebPartManagerForConnections__\">");
		output.Append("<SPWebPartConnections>");
		output.Append(GetConnectionMarkup(null));
		output.Append("</SPWebPartConnections>");
		output.Append("</" + _stsPrefix + ":SPProxyWebPartManager>");
	}

	private void RenderOrphanedPartsZone(StringBuilder output, ArrayList orphanedParts)
	{
		output.Append("<" + _stsPrefix + ":WebPartZone runat=\"server\" ID=\"__WebPartPageLibraryZone__\">");
		output.Append("<ZoneTemplate>");
		foreach (System.Web.UI.WebControls.WebParts.WebPart orphanedPart in orphanedParts)
		{
			RenderChildWebPart(output, orphanedPart, null);
		}
		output.Append("</ZoneTemplate>");
		output.Append("</" + _stsPrefix + ":WebPartZone>");
	}

	public ArrayList GetAllWebParts()
	{
		if (UseVSAttributeMarkup())
		{
			ServerWebApplication webApplication = new ServerWebApplication(_spWeb);
			_parsingDocumentDesigner = PageParser.CreateAndInitializeDocumentDesigner(_pageUri.AbsolutePath, _spWeb, _pageUri.AbsolutePath, null, MarkupOption.PreviewAndProperties, (IServerWebApplication)(object)webApplication);
		}
		try
		{
			Parse(inDesign: true);
		}
		catch
		{
		}
		ArrayList arrayList = new ArrayList(_staticWebParts);
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in _limitedManager.WebParts)
		{
			arrayList.Add(webPart);
		}
		return arrayList;
	}

	private ExpandableElementType GetExpandableElementType(Type controlType, TagParser tagParser)
	{
		if (controlType == null)
		{
			return ExpandableElementType.NotExpandable;
		}
		if (controlType.Equals(typeof(Microsoft.SharePoint.WebPartPages.ErrorWebPart)) || controlType.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.ErrorWebPart)))
		{
			return ExpandableElementType.Error;
		}
		if (controlType.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.WebPart)))
		{
			return ExpandableElementType.WebPart;
		}
		if (controlType.Equals(typeof(Microsoft.SharePoint.WebPartPages.WebPartZone)) || controlType.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.WebPartZone)))
		{
			return ExpandableElementType.WebPartZone;
		}
		if (controlType.Equals(typeof(SPWebPartManager)) || controlType.Equals(typeof(SPProxyWebPartManager)))
		{
			return ExpandableElementType.WebPartManager;
		}
		if (controlType.Equals(typeof(EmbeddedFormField)))
		{
			return ExpandableElementType.EmbeddedFormField;
		}
		if (UseVSAttributeMarkup() && tagParser != null && IsTagRegistered(tagParser.Name))
		{
			return ExpandableElementType.VSAttributeSerializable;
		}
		if (typeof(IDesignTimeHtmlProvider).IsAssignableFrom(controlType))
		{
			return ExpandableElementType.V2Previewable;
		}
		return ExpandableElementType.NotExpandable;
	}

	private bool IsV2PreviewableType(ExpandableElement elem)
	{
		if (elem.Type != ExpandableElementType.V2Previewable)
		{
			return elem.Type == ExpandableElementType.WebPart;
		}
		return true;
	}

	protected override bool OnAspComment()
	{
		return false;
	}

	protected override bool OnHtmlComment()
	{
		return false;
	}

	protected override bool OnMasterDirective()
	{
		return false;
	}

	protected override bool OnPageDirective()
	{
		if (base.CurrentTag.Attributes["MasterPageFile"] != null)
		{
			_attachedToMasterPage = true;
		}
		return false;
	}

	protected override bool OnUnknownDirective()
	{
		return false;
	}

	protected override bool OnBadDirective()
	{
		return false;
	}

	protected override bool OnRegisterDirective()
	{
		try
		{
			AddRegisterDirective(base.CurrentTag);
		}
		catch (Exception)
		{
		}
		return false;
	}

	protected override bool OnScriptTag()
	{
		return false;
	}

	private ExpandableElementType GetExpandableElementType(TagParser tagParser)
	{
		Type controlType = ObtainControlType(tagParser.Name, tagParser.Attributes);
		return GetExpandableElementType(controlType, tagParser);
	}

	private bool IsInterestingNonRunAtServerTagNoCheck(TagParser tagParser)
	{
		if (tagParser.CompareName("SPWebPartConnections") == 0)
		{
			return true;
		}
		if (tagParser.CompareName("ZoneTemplate") == 0)
		{
			return true;
		}
		return false;
	}

	private bool IsInterestingNonRunAtServerTag(TagParser tagParser)
	{
		if (tagParser.CompareName("SPWebPartConnections") == 0)
		{
			return GetExpandableElementType(base.StackTop.tagParser) == ExpandableElementType.WebPartManager;
		}
		if (tagParser.CompareName("ZoneTemplate") == 0)
		{
			return GetExpandableElementType(base.StackTop.tagParser) == ExpandableElementType.WebPartZone;
		}
		return false;
	}

	protected override bool OnBeginTag()
	{
		if (!_metaTagPosFound && base.CurrentTag.CompareName("head") == 0)
		{
			ExpandableElement value = new ExpandableElement(base.CurrentTag, ExpandableElementType.Head);
			_expandableElements.Add(value);
			_metaTagPosFound = true;
			return true;
		}
		if (base.StackIsEmpty && (base.CurrentTag.CompareName("body") == 0 || base.CurrentTag.CompareName("form") == 0))
		{
			ExpandableElement value2 = new ExpandableElement(base.CurrentTag, ExpandableElementType.BodyOrForm);
			_expandableElements.Add(value2);
			return true;
		}
		if (base.CurrentTag.CompareName("hasbyteordermark") == 0)
		{
			ExpandableElement value3 = new ExpandableElement(base.CurrentTag, ExpandableElementType.HasByteOrderMark);
			_expandableElements.Add(value3);
			return true;
		}
		if (base.CurrentTag.CompareName("html") == 0)
		{
			ExpandableElement value4 = new ExpandableElement(base.CurrentTag, ExpandableElementType.Html);
			_expandableElements.Add(value4);
			if (base.CurrentTag.ContainsRunAt && !base.CurrentTag.ParseAttributes())
			{
				throw new WebPartPageUserException(SPResource.GetString("BadAspx"));
			}
			return true;
		}
		if (!base.StackIsEmpty && IsInterestingNonRunAtServerTag(base.CurrentTag))
		{
			PushControl(null, base.CurrentTag, useAspNetToParseMarkup: false);
			return true;
		}
		try
		{
			return base.OnBeginTag();
		}
		catch (MaxServerControlsExceededException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			if (ex2 is WebPartPageUserException)
			{
				ExpandableElement expandableElement = new ExpandableElement(base.CurrentTag, ExpandableElementType.Error);
				expandableElement.ErrorMessage = ex2.Message;
				_expandableElements.Add(expandableElement);
			}
			_serverControlStack.Clear();
			return true;
		}
	}

	protected override bool OnEndTag()
	{
		if (!_orphanedPartsZonePosFound && base.CurrentTag.CompareName("form") == 0 && base.StackIsEmpty)
		{
			ExpandableElement value = new ExpandableElement(base.CurrentTag, ExpandableElementType.ClosingForm);
			_expandableElements.Add(value);
			_orphanedPartsZonePosFound = true;
		}
		else if (_attachedToMasterPage)
		{
			Type type = ObtainControlType(base.CurrentTag.Name, base.CurrentTag.Attributes);
			if (!_orphanedPartsZonePosFound && type == typeof(Content) && base.StackIsEmpty)
			{
				ExpandableElement expandableElement = new ExpandableElement(base.CurrentTag, ExpandableElementType.ClosingContent);
				_expandableElements.Add(expandableElement);
				_lastClosingContentElem = expandableElement;
				_orphanedPartsZonePosFound = true;
			}
		}
		return base.OnEndTag();
	}

	protected override bool ShouldProcessCurrentLiteralOnEndTag()
	{
		if (IsInterestingNonRunAtServerTagNoCheck(base.CurrentTag))
		{
			return false;
		}
		return true;
	}

	protected override void OnEndOfFile()
	{
	}

	protected override bool OnBeforeCreateInstance(Type t)
	{
		ExpandableElementType expandableElementType = GetExpandableElementType(t, base.CurrentTag);
		if (expandableElementType == ExpandableElementType.WebPartZone || expandableElementType == ExpandableElementType.WebPartManager)
		{
			_serverControlStack.Clear();
			if (!base.CurrentTag.IsEmpty)
			{
				PushControl(null, base.CurrentTag, useAspNetToParseMarkup: false);
			}
			else
			{
				AddControl(null, base.CurrentTag, useAspNetToParseMarkup: false, null);
			}
			return false;
		}
		return expandableElementType != ExpandableElementType.NotExpandable;
	}

	protected override void AddControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup, TagParser childTag)
	{
		if (!base.StackIsEmpty)
		{
			try
			{
				if (beginTag != null && IsInterestingNonRunAtServerTag(beginTag))
				{
					base.StackTop.DefaultPropertyChildTag = beginTag;
				}
				else if (!useAspNetToParseMarkup && !base.StackTop.useAspNetToParseMarkup)
				{
					base.AddControl(control, beginTag, useAspNetToParseMarkup, childTag);
				}
				return;
			}
			catch (Exception e)
			{
				if (!base.StackIsEmpty && base.StackTop.control is System.Web.UI.WebControls.WebParts.WebPart)
				{
					base.StackTop.control = new Microsoft.SharePoint.WebPartPages.ErrorWebPart((_limitedManager != null) ? _limitedManager.WebPartManager : null, null, e, logError: true);
				}
				_serverControlStack.Clear();
				return;
			}
		}
		ExpandableElement expandableElement = null;
		if (control == null)
		{
			switch (GetExpandableElementType(beginTag))
			{
			case ExpandableElementType.WebPartZone:
				expandableElement = new ExpandableElement(beginTag, ExpandableElementType.WebPartZone);
				expandableElement.DefaultPropertyChildTagName = "ZoneTemplate";
				expandableElement.ChildWebParts = GetZoneWebParts((string)beginTag.Attributes["ID"]);
				_expandableElements.Add(expandableElement);
				_lastZoneElement = expandableElement;
				break;
			case ExpandableElementType.WebPartManager:
				expandableElement = new ExpandableElement(beginTag, ExpandableElementType.WebPartManager, childTag);
				expandableElement.DefaultPropertyChildTagName = "SPWebPartConnections";
				if (!_dynamicConnectionsAlreadyInsertedInsideWebPartManager)
				{
					expandableElement.ChildConnections = GetChildConnections();
					_dynamicConnectionsAlreadyInsertedInsideWebPartManager = true;
				}
				_expandableElements.Add(expandableElement);
				break;
			}
			return;
		}
		if (useAspNetToParseMarkup)
		{
			control = ((!UseVSAttributeMarkup()) ? new LiteralControl(GetVSMarkup(beginTag)) : ParseVSAttributeMarkupAsControl(beginTag, (_limitedManager != null) ? _limitedManager.WebPartManager : null));
		}
		ExpandableElementType expandableElementType = GetExpandableElementType(control.GetType(), beginTag);
		if (expandableElementType != ExpandableElementType.NotExpandable)
		{
			expandableElement = new ExpandableElement(beginTag, control, expandableElementType);
			if (control is Microsoft.SharePoint.WebPartPages.ErrorWebPart)
			{
				expandableElement.ErrorMessage = ((Microsoft.SharePoint.WebPartPages.ErrorWebPart)control).ErrorMessage;
			}
			if (expandableElementType == ExpandableElementType.EmbeddedFormField && beginTag != null && (string)beginTag.Attributes["id"] == "WikiField")
			{
				ULS.SendTraceTag(1701984371u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Fetching Webparts from Wiki Zone for EmbeddedFormField element");
				expandableElement.ChildWebParts = GetZoneWebParts("wpz");
			}
			_expandableElements.Add(expandableElement);
			if (control is System.Web.UI.WebControls.WebParts.WebPart)
			{
				AddWebPartToList(control, beginTag, _staticWebParts);
			}
		}
	}

	private string GetControlDesignTimeHtml(Control control)
	{
		try
		{
			string result;
			if (control is Microsoft.SharePoint.WebPartPages.WebPart webPart)
			{
				result = webPart.GetFullDesignTimeHtml();
			}
			else
			{
				IDesignTimeHtmlProvider designTimeHtmlProvider = control as IDesignTimeHtmlProvider;
				result = designTimeHtmlProvider.GetDesignTimeHtml();
			}
			return result;
		}
		catch
		{
			return WebPartPageResource.GetString("DefWebPartDesignTimeHtml");
		}
	}

	private string RenderZoneErrorWebPart(Microsoft.SharePoint.WebPartPages.ErrorWebPart errorPart)
	{
		string text = null;
		string controlDesignTimeHtml = GetControlDesignTimeHtml(errorPart);
		text = errorPart.DesignText;
		if (text != null)
		{
			try
			{
				if (errorPart.RepresentedWebPartType != null)
				{
					string text2 = CreateAndRegisterWebPartTag(errorPart.RepresentedWebPartType);
					text = "<" + text2 + " runat=\"server\">" + text + "\r\n</" + text2 + ">";
				}
				int num = text.IndexOf('<');
				if (num >= 0)
				{
					TagParser tagParser = new TagParser(text, num, IgnoreDuplicateAttributes);
					if (tagParser.ParseName())
					{
						tagParser.ModifyAttribute("__WebPartId", "{" + errorPart.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) + "}");
						if (tagParser.ContainsAttribute("__MarkupType") && string.Compare((string)tagParser.Attributes["__MarkupType"], "vsattributemarkup", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
						{
							tagParser.ModifyAttribute("__designer:Preview", controlDesignTimeHtml);
							tagParser.ModifyAttribute("__designer:Error", errorPart.ErrorMessage);
						}
						else
						{
							if (_behavior == SPBehaviorInternal.Version3)
							{
								tagParser.ModifyAttribute("__MarkupType", "xmlmarkup");
							}
							tagParser.ModifyAttribute("__Preview", controlDesignTimeHtml);
							tagParser.ModifyAttribute("__Error", errorPart.ErrorMessage);
						}
						tagParser.ModifyAttribute("WebPart", "true");
						text = "\r\n" + tagParser.TagText + text.Substring(tagParser.EndPos + 1);
					}
				}
			}
			catch
			{
			}
		}
		return text;
	}

	internal static void AddAttributesToMarkup(TagParser tagParser, Control control, bool bAddWebPartId, string webPartId, SPWeb web)
	{
		tagParser.ModifyAttribute("__MarkupType", "vsattributemarkup");
		if (bAddWebPartId)
		{
			tagParser.ModifyAttribute("__WebPartId", webPartId);
		}
		if (control is DataFormWebPart { AllowXSLTEditing: not false } dataFormWebPart)
		{
			tagParser.ModifyAttribute("__AllowXSLTEditing", "true");
			if (dataFormWebPart is XsltListViewWebPart xsltListViewWebPart && web != null)
			{
				try
				{
					xsltListViewWebPart.expandForClient = true;
					xsltListViewWebPart._dataSource = null;
					xsltListViewWebPart.SingleDataSource.GetXPathNavigator();
					xsltListViewWebPart.ExpandXmlDefinition();
					XmlDocument xMLDom = xsltListViewWebPart.SingleDataSource.GetXMLDom((ResultContentType)0, xsltListViewWebPart.SPList);
					XmlNode listViewXmlDom = xsltListViewWebPart.ListViewXmlDom;
					XmlElement xmlElement = xMLDom.ImportNode(listViewXmlDom, deep: true) as XmlElement;
					xmlElement.SetAttribute("UIVersion", web.UIVersion.ToString(CultureInfo.InvariantCulture));
					xMLDom.FirstChild.InsertBefore(xmlElement, xMLDom.FirstChild.LastChild);
					XmlElement xmlElement2 = xMLDom.CreateElement("ParamBindings");
					XmlText newChild = xMLDom.CreateTextNode(xsltListViewWebPart.ParameterBindings);
					xmlElement2.AppendChild(newChild);
					xMLDom.FirstChild.InsertBefore(xmlElement2, xMLDom.FirstChild.LastChild);
					tagParser.ModifyAttribute("__designer:ExpandedXmlDef", xMLDom.OuterXml);
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							string text = SPUtility.CustomXsls();
							if (!string.IsNullOrEmpty(text))
							{
								tagParser.ModifyAttribute("__designer:CustomXsl", text);
							}
						}
					}
					catch
					{
						throw;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1681011815u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error while getting the webpart view and list data: " + ex.ToString());
				}
			}
		}
		tagParser.ModifyAttribute("WebPart", "true");
		Microsoft.SharePoint.WebPartPages.WebPart webPart = control as Microsoft.SharePoint.WebPartPages.WebPart;
		if (webPart != null)
		{
			if (!tagParser.ContainsAttribute("Height"))
			{
				tagParser.AddAttribute("Height", webPart.Height);
			}
			if (!tagParser.ContainsAttribute("Width"))
			{
				tagParser.AddAttribute("Width", webPart.Width);
			}
		}
		if (control is System.Web.UI.WebControls.WebParts.WebPart webPart2 && webPart == null)
		{
			tagParser.ModifyAttribute("__designer:IsClosed", webPart2.IsClosed ? "true" : "false");
		}
	}

	internal static string GetMarkupAfterTag(string fullMarkup, TagParser tagParser)
	{
		return fullMarkup.Substring(tagParser.EndPos + 1, fullMarkup.Length - tagParser.EndPos - 1);
	}

	private string RenderZoneWebPartForEdit(System.Web.UI.WebControls.WebParts.WebPart webPart, ExpandableElement elem)
	{
		if (VSAttributeSerializable(webPart))
		{
			IServerElementDesigner val = ((elem != null) ? elem.WebPartDesignerData[webPart] : OrphanedWebPartDesignerData[webPart]);
			string outerHtml = val.Markup.OuterHtml;
			TagParser tagParser = new TagParser(outerHtml, 0);
			string markupAfterTag = GetMarkupAfterTag(outerHtml, tagParser);
			AddAttributesToMarkup(tagParser, webPart, bAddWebPartId: true, GetWebPartIDAttributeValue(webPart), _spWeb);
			return tagParser.TagText + markupAfterTag;
		}
		StringBuilder stringBuilder = new StringBuilder();
		Type type = webPart.GetType();
		if (SPWebPartManager.GetEffectiveWebPartType(type, SerializationTarget.Designer, _behavior == SPBehaviorInternal.Version2) == EffectiveWebPartType.AspNet)
		{
			string message = SPResource.GetString("AspWebPartOnPageRequiresCallingNewWebMethod");
			throw new IncorrectWebMethodException(message);
		}
		Microsoft.SharePoint.WebPartPages.WebPart webPart2 = webPart as Microsoft.SharePoint.WebPartPages.WebPart;
		string controlDesignTimeHtml = GetControlDesignTimeHtml(webPart2);
		string text = CreateAndRegisterWebPartTag(type);
		string text2 = webPart2.WriteXml();
		int num = text2.IndexOf("?>");
		text2 = text2.Substring(num + 2);
		stringBuilder.Append("\r\n<" + text + " runat=\"server\" ");
		if (_behavior == SPBehaviorInternal.Version3)
		{
			stringBuilder.Append("__MarkupType=\"xmlmarkup\" ");
		}
		stringBuilder.Append("WebPart=\"true\" ");
		stringBuilder.Append("__WebPartId=\"" + GetWebPartIDAttributeValue(webPart) + "\" ");
		stringBuilder.Append("__Preview=\"" + SPHttpUtility.HtmlEncode(controlDesignTimeHtml) + "\" ");
		if (webPart2 is DataFormWebPart)
		{
			stringBuilder.Append("__AllowXSLTEditing=\"true\" ");
		}
		stringBuilder.Append(">" + text2 + "\r\n</" + text + ">");
		return stringBuilder.ToString();
	}

	private string GetWebPartIDAttributeValue(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		string text = WSSProps.GetStorageKeyAsString(webPart, _limitedManager.WebPartManager.AttachedProperties);
		if (text == null)
		{
			text = string.Empty;
		}
		return "{" + text.ToUpperInvariant() + "}";
	}

	private string CreateAndRegisterWebPartTag(Type type)
	{
		ArrayList arrayList = new ArrayList(_listPrefixes.Values);
		ArrayList arrayList2 = new ArrayList(_listPrefixes.Keys);
		string text = null;
		for (int i = 0; i < arrayList.Count; i++)
		{
			RegisterDirectiveSuffix registerDirectiveSuffix = (RegisterDirectiveSuffix)arrayList[i];
			if (registerDirectiveSuffix is AssemblyNamespace)
			{
				AssemblyNamespace assemblyNamespace = (AssemblyNamespace)registerDirectiveSuffix;
				if (type.Assembly == assemblyNamespace.Assembly && type.Namespace == assemblyNamespace.Namespace)
				{
					text = (string)arrayList2[i] + ":" + type.Name;
					break;
				}
			}
		}
		if (text == null)
		{
			string text2 = GenerateNextPrefix();
			AssemblyNamespace assemblyNamespace2 = new AssemblyNamespace(type.Assembly, type.Namespace);
			_listPrefixes.Add(text2, assemblyNamespace2);
			if (UseVSAttributeMarkup() && LastRegisteredPrefixPos < _listPrefixes.Count)
			{
				PageParser.RegisterTagPrefixes(_listPrefixes, _documentDesigner, ref LastRegisteredPrefixPos);
			}
			text = text2 + ":" + type.Name;
			_autoRegDirectives = _autoRegDirectives.Insert(0, "<%@ Register TagPrefix=\"" + text2 + "\" Namespace=\"" + assemblyNamespace2.Namespace + "\" Assembly=\"" + assemblyNamespace2.Assembly.FullName + "\"%>\r\n");
		}
		return text;
	}

	private string GenerateNextPrefix()
	{
		string text = null;
		do
		{
			text = "WpNs" + _nextPrefix++;
		}
		while (_listPrefixes.Contains(text));
		return text;
	}

	private ArrayList GetZoneWebParts(string zoneID)
	{
		ULS.SendTraceTag(1701984372u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: GetZoneWebParts for Zone {0}", zoneID);
		ArrayList arrayList = new ArrayList();
		int num = _orphanedParts.Count;
		while (num > 0)
		{
			num--;
			System.Web.UI.WebControls.WebParts.WebPart webPart = _orphanedParts[num] as System.Web.UI.WebControls.WebParts.WebPart;
			if (Microsoft.SharePoint.WebPartPages.WebPartZone.CompareZoneIDs(zoneID, _limitedManager.WebPartManager.GetZoneID(webPart)) == 0)
			{
				_orphanedParts.Remove(webPart);
				arrayList.Add(webPart);
				ULS.SendTraceTag(1701984373u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Added webpart {0} for Zone {1}", webPart.ID, zoneID);
			}
		}
		arrayList.Sort(new SPWebPartManager.WebPartOrderComparer());
		return arrayList;
	}

	private SPWebPartConnectionCollection GetChildConnections()
	{
		return _limitedManager.SPWebPartConnections;
	}

	private bool UseVSAttributeMarkup()
	{
		if (_behavior == SPBehaviorInternal.Version3)
		{
			return true;
		}
		return false;
	}

	private bool VSAttributeSerializable(Control control)
	{
		if (_behavior == SPBehaviorInternal.Version2)
		{
			return false;
		}
		if (control is System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			return SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) == EffectiveWebPartType.AspNet;
		}
		return true;
	}
}
