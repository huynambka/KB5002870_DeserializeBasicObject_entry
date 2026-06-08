using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.OpenWebApplication;

internal static class WopiOM
{
	[DataContract]
	internal class HostNotesParameters
	{
		[DataMember]
		internal string Licenses;

		[DataMember]
		internal string LayoutsFolder;

		[DataMember]
		internal string ClientUrl;
	}

	[DataContract]
	[Serializable]
	internal class UserInfo
	{
		[DataMember(Name = "L")]
		internal string LicenseTokenGoodUntil;

		[DataMember(Name = "T")]
		internal string TenantId;

		[DataMember(Name = "U")]
		internal string UserId;

		[DataMember(Name = "V")]
		internal uint? PrivacyNoticeVersionSeen;

		public string Serialize()
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(UserInfo));
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, this);
			return Encoding.ASCII.GetString(memoryStream.ToArray());
		}
	}

	public const string WopiSrcParamName = "WOPISrc";

	public const string SessionContextParamName = "sc";

	public const string AccessTokenParamName = "access_token";

	public const string AccessTokenTtlParamName = "access_token_ttl";

	public const string TargetWopiSrcParamName = "WOPITarget";

	public const string TargetAccessTokenParamName = "target_access_token";

	public const string AccessTokenHeaderName = "X-AccessToken";

	public const string AccessTokenTtlHeaderName = "X-AccessTokenTtl";

	public const string TestFlightIdParamName = "wdtf";

	public const string UserIdFromFrameRequestParamName = "user_id";

	public const string OwnerIdFromFrameRequestParamName = "owner_id";

	public const string LoggableUserIdFromFrameRequestParamName = "loggable_user_id";

	public const string LoggableOwnerIdFromFrameRequestParamName = "loggable_owner_id";

	public const string AllowEarlyFeaturesParamName = "wdFR";

	public const string DiscoveryRoot = "wopi-discovery";

	public const string DiscoveryZone = "net-zone";

	public const string DiscoveryApp = "app";

	public const string DiscoveryAction = "action";

	public const string DiscoveryProofKey = "proof-key";

	public const string DiscoveryNameAttr = "name";

	public const string DiscoveryFavIconUrlAttr = "favIconUrl";

	public const string DiscoveryBootstrapperUrlAttr = "bootstrapperUrl";

	public const string DiscoveryStaticResourceOriginAttr = "staticResourceOrigin";

	public const string DiscoveryCheckLicenseAttr = "checkLicense";

	public const string DiscoveryExtAttr = "ext";

	public const string DiscoveryUseParentAttr = "useParent";

	public const string DiscoveryRequiresAttr = "requires";

	public const string DiscoveryProgIdAttr = "progid";

	public const string DiscoveryNewExtAttr = "newext";

	public const string DiscoveryNewProgIdAttr = "newprogid";

	public const string DiscoveryTargetExtAttr = "targetext";

	public const string DiscoveryDefaultAttr = "default";

	public const string DiscoveryUrlSrcAttr = "urlsrc";

	public const string DiscoveryValueAttr = "value";

	public const string DiscoveryModulusAttr = "modulus";

	public const string DiscoveryExponentAttr = "exponent";

	public const string DiscoveryOldValueAttr = "oldvalue";

	public const string DiscoveryOldModulusAttr = "oldmodulus";

	public const string DiscoveryOldExponentAttr = "oldexponent";

	public const string DiscoveryDefaultValue = "true";

	public const string DiscoveryTrueValue = "true";

	public const string DiscoveryNamespace = "";

	public const string HostBIEnabled = "HostBIEnabled";

	public const string HostExtendedBIEnabled = "HostExtendedBIEnabled";

	public const string HostLicenses = "HostLicenses";

	public const string HostLayoutsFolder = "HostLayoutsFolder";

	public const string HostClientUrl = "HostClientUrl";

	public const string HostMsFormEnabled = "HostMsFormEnabled";

	public const string WacDataParamName = "wd";

	public const int MaxWopiSrcLength = 1500;

	public static List<string> KnownWacDataParamNames = new List<string> { "ACTIVECELL", "ALLOWTYPING", "ALLOWINTERACTIVITY", "ITEM", "RANGE", "SHOWPAGESTATS", "DCHAT" };

	public static List<string> ReservedParamNames = new List<string>
	{
		"WOPISrc".ToUpperInvariant(),
		"access_token".ToUpperInvariant(),
		"WOPITarget".ToUpperInvariant(),
		"target_access_token".ToUpperInvariant()
	};

	public static Dictionary<string, WopiZone> ZoneMap = LoadZoneMap();

	public static Dictionary<string, WopiCapability> CapabilityMap = LoadCapabilityMap();

	public static Dictionary<string, WopiAction> ActionMap = LoadActionMap();

	public static Dictionary<WopiZone, string> ReverseZoneMap = LoadReverseZoneMap();

	public static Dictionary<WopiCapability, string> ReverseCapabilityMap = LoadReverseCapabilityMap();

	public static Dictionary<WopiAction, string> ReverseActionMap = LoadReverseActionMap();

	private static readonly string[] HttpTunnelVerbs = new string[4] { "GET", "PUT", "DELETE", "PATCH" };

	private static HashSet<string> EmbeddingPageParamNames = new HashSet<string> { "EMBEDDINGPAGEORIGIN", "EMBEDDINGPAGESESSIONINFO" };

	private static char[] _commaSplitList = new char[1] { ',' };

	private static char[] _urlSplit = new char[2] { '<', '>' };

	private static UTF7Encoding _utf7Encoding = new UTF7Encoding();

	private static ASCIIEncoding _asciiEncoding = new ASCIIEncoding();

	private static UTF8Encoding _utf8Encoding = new UTF8Encoding();

	private static readonly char[] UrlSplit = new char[2] { '<', '>' };

	public static Encoding DiscoveryXMLEncoding => new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private static Dictionary<string, WopiZone> LoadZoneMap()
	{
		Dictionary<string, WopiZone> dictionary = new Dictionary<string, WopiZone>(StringComparer.InvariantCultureIgnoreCase);
		dictionary["internal-http"] = WopiZone.InternalHttp;
		dictionary["internal-https"] = WopiZone.InternalHttps;
		dictionary["external-http"] = WopiZone.ExternalHttp;
		dictionary["external-https"] = WopiZone.ExternalHttps;
		return dictionary;
	}

	private static Dictionary<string, WopiCapability> LoadCapabilityMap()
	{
		Dictionary<string, WopiCapability> dictionary = new Dictionary<string, WopiCapability>(StringComparer.InvariantCultureIgnoreCase);
		dictionary["update"] = WopiCapability.Update;
		dictionary["cobalt"] = WopiCapability.Cobalt;
		dictionary["locks"] = WopiCapability.Locks;
		dictionary["containers"] = WopiCapability.Containers;
		return dictionary;
	}

	private static Dictionary<string, WopiAction> LoadActionMap()
	{
		Dictionary<string, WopiAction> dictionary = new Dictionary<string, WopiAction>(StringComparer.InvariantCultureIgnoreCase);
		dictionary["attend"] = WopiAction.Attend;
		dictionary["attendservice"] = WopiAction.AttendService;
		dictionary["convert"] = WopiAction.Convert;
		dictionary["edit"] = WopiAction.Edit;
		dictionary["editnew"] = WopiAction.EditNew;
		dictionary["embedview"] = WopiAction.EmbedView;
		dictionary["embededit"] = WopiAction.EmbedEdit;
		dictionary["embedpreview"] = WopiAction.EmbedPreview;
		dictionary["embedconfigurator"] = WopiAction.EmbedConfigurator;
		dictionary["mobileView"] = WopiAction.MobileView;
		dictionary["present"] = WopiAction.Present;
		dictionary["presentservice"] = WopiAction.PresentService;
		dictionary["view"] = WopiAction.View;
		dictionary["imagepreview"] = WopiAction.ImagePreview;
		dictionary["formsubmit"] = WopiAction.FormSubmit;
		dictionary["formedit"] = WopiAction.FormEdit;
		dictionary["formpreview"] = WopiAction.FormPreview;
		dictionary["interactivepreview"] = WopiAction.InteractivePreview;
		dictionary["rest"] = WopiAction.Rest;
		dictionary["syndicate"] = WopiAction.Syndicate;
		dictionary["legacywebservice"] = WopiAction.LegacyWebService;
		dictionary["rtc"] = WopiAction.RealTimeService;
		dictionary["preloadedit"] = WopiAction.PreloadEdit;
		dictionary["preloadview"] = WopiAction.PreloadView;
		dictionary["getinfo"] = WopiAction.GetInfo;
		dictionary["collab"] = WopiAction.Collab;
		dictionary["documentchat"] = WopiAction.DocumentChat;
		dictionary["preloadunifiedapp"] = WopiAction.PreloadUnifiedApp;
		dictionary["open"] = WopiAction.Open;
		return dictionary;
	}

	private static Dictionary<WopiZone, string> LoadReverseZoneMap()
	{
		Dictionary<WopiZone, string> dictionary = new Dictionary<WopiZone, string>();
		foreach (string key in ZoneMap.Keys)
		{
			dictionary[ZoneMap[key]] = key;
		}
		return dictionary;
	}

	private static Dictionary<WopiCapability, string> LoadReverseCapabilityMap()
	{
		Dictionary<WopiCapability, string> dictionary = new Dictionary<WopiCapability, string>();
		foreach (string key in CapabilityMap.Keys)
		{
			dictionary[CapabilityMap[key]] = key;
		}
		return dictionary;
	}

	private static Dictionary<WopiAction, string> LoadReverseActionMap()
	{
		Dictionary<WopiAction, string> dictionary = new Dictionary<WopiAction, string>();
		foreach (string key in ActionMap.Keys)
		{
			dictionary[ActionMap[key]] = key;
		}
		return dictionary;
	}

	public static List<WopiCapability> GetCapabilitiesList(string capabilities)
	{
		TryGetCapabilitiesList(capabilities, out var capabilityList);
		return capabilityList;
	}

	public static bool TryGetCapabilitiesList(string capabilities, out List<WopiCapability> capabilityList)
	{
		capabilityList = new List<WopiCapability>();
		if (string.IsNullOrEmpty(capabilities))
		{
			return true;
		}
		bool result = true;
		string[] array = capabilities.Split(_commaSplitList);
		string[] array2 = array;
		foreach (string key in array2)
		{
			if (CapabilityMap.TryGetValue(key, out var value))
			{
				capabilityList.Add(value);
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	public static string GetRequiresValue(List<WopiCapability> list)
	{
		if (list == null || list.Count < 1)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (WopiCapability item in list)
		{
			if (flag)
			{
				stringBuilder.Append(",");
			}
			else
			{
				flag = true;
			}
			stringBuilder.Append(ReverseCapabilityMap[item]);
		}
		return stringBuilder.ToString();
	}

	public static bool ParseDefaultAction(string attributeValue)
	{
		if (string.IsNullOrEmpty(attributeValue))
		{
			return false;
		}
		return attributeValue.Equals("true", StringComparison.InvariantCultureIgnoreCase);
	}

	public static bool ParseCheckLicenseAction(string attributeValue)
	{
		if (string.IsNullOrEmpty(attributeValue))
		{
			return false;
		}
		bool.TryParse(attributeValue, out var result);
		return result;
	}

	public static bool TryParseAction(string name, out WopiAction action)
	{
		action = WopiAction.Invalid;
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		foreach (string key in ActionMap.Keys)
		{
			if (key.Equals(name, StringComparison.InvariantCultureIgnoreCase))
			{
				action = ActionMap[key];
				return true;
			}
		}
		return false;
	}

	private static void ParseApp(XPathNavigator nav, WopiZone zone, DiscoveryData data)
	{
		string attribute = nav.GetAttribute("name", "");
		if (string.IsNullOrEmpty(attribute))
		{
			return;
		}
		string attribute2 = nav.GetAttribute("favIconUrl", "");
		string attribute3 = nav.GetAttribute("bootstrapperUrl", "");
		bool shouldCheckLicense = ParseCheckLicenseAction(nav.GetAttribute("checkLicense", ""));
		string attribute4 = nav.GetAttribute("staticResourceOrigin", "");
		List<string> staticResourceOrigin = null;
		if (!string.IsNullOrEmpty(attribute4))
		{
			staticResourceOrigin = attribute4.Split(' ').ToList();
		}
		if (!nav.MoveToChild("action", ""))
		{
			return;
		}
		do
		{
			if (!TryParseAction(nav.GetAttribute("name", ""), out var action))
			{
				continue;
			}
			string attribute5 = nav.GetAttribute("urlsrc", "");
			if (string.IsNullOrEmpty(attribute5))
			{
				continue;
			}
			string attribute6 = nav.GetAttribute("ext", "");
			string attribute7 = nav.GetAttribute("progid", "");
			if (!string.IsNullOrEmpty(attribute6) || !string.IsNullOrEmpty(attribute7))
			{
				bool result = false;
				string attribute8 = nav.GetAttribute("useParent", "");
				if (!string.IsNullOrEmpty(attribute8))
				{
					bool.TryParse(attribute8, out result);
				}
				string attribute9 = nav.GetAttribute("requires", "");
				List<WopiCapability> capabilityList = null;
				if (TryGetCapabilitiesList(attribute9, out capabilityList))
				{
					data.Actions.Add(new ActionEntry(zone, attribute, action, attribute6, attribute7, nav.GetAttribute("targetext", ""), attribute9, ParseDefaultAction(nav.GetAttribute("default", "")), attribute5, nav.GetAttribute("newext", ""), nav.GetAttribute("newprogid", ""), attribute2, attribute3, staticResourceOrigin, result, shouldCheckLicense));
				}
			}
		}
		while (nav.MoveToNext());
		nav.MoveToParent();
	}

	private static void ParseZone(XPathNavigator nav, DiscoveryData data)
	{
		string attribute = nav.GetAttribute("name", "");
		if (string.IsNullOrEmpty(attribute))
		{
			return;
		}
		foreach (string key in ZoneMap.Keys)
		{
			if (!key.Equals(attribute, StringComparison.InvariantCultureIgnoreCase))
			{
				continue;
			}
			if (nav.MoveToChild("app", ""))
			{
				do
				{
					ParseApp(nav, ZoneMap[key], data);
				}
				while (nav.MoveToNext());
				nav.MoveToParent();
			}
			break;
		}
	}

	private static void ParseProofKey(XPathNavigator nav, DiscoveryData data)
	{
		string attribute = nav.GetAttribute("oldvalue", "");
		string attribute2 = nav.GetAttribute("value", "");
		bool flag = true;
		try
		{
			if (!string.IsNullOrEmpty(attribute2))
			{
				Convert.FromBase64String(attribute2);
			}
			else
			{
				flag = false;
			}
			if (!string.IsNullOrEmpty(attribute))
			{
				Convert.FromBase64String(attribute);
			}
		}
		catch (FormatException)
		{
			flag = false;
		}
		if (flag)
		{
			data.ProofKeys = new ProofKeySet(attribute, attribute2);
		}
	}

	public static DiscoveryData ParseDiscoveryXml(string input, DiscoveryDataTypes dataTypes)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.XmlResolver = null;
		using StringReader input2 = new StringReader(input);
		using XmlReader reader = XmlReader.Create(input2, xmlReaderSettings);
		return ParseDiscoveryXml(reader, dataTypes);
	}

	public static DiscoveryData ParseDiscoveryXml(XmlReader reader, DiscoveryDataTypes dataTypes)
	{
		DiscoveryData discoveryData = new DiscoveryData();
		XPathDocument xPathDocument = new XPathDocument(reader);
		XPathNavigator xPathNavigator = xPathDocument.CreateNavigator();
		xPathNavigator.MoveToRoot();
		xPathNavigator.MoveToFirstChild();
		if (string.Compare(xPathNavigator.LocalName, "wopi-discovery", StringComparison.InvariantCultureIgnoreCase) != 0)
		{
			return discoveryData;
		}
		if ((dataTypes & DiscoveryDataTypes.Actions) != DiscoveryDataTypes.None && xPathNavigator.MoveToChild("net-zone", ""))
		{
			do
			{
				ParseZone(xPathNavigator, discoveryData);
			}
			while (xPathNavigator.MoveToNext());
			xPathNavigator.MoveToParent();
		}
		if ((dataTypes & DiscoveryDataTypes.ProofKeys) != DiscoveryDataTypes.None && xPathNavigator.MoveToChild("proof-key", ""))
		{
			ParseProofKey(xPathNavigator, discoveryData);
			xPathNavigator.MoveToParent();
		}
		return discoveryData;
	}

	private static void WriteActionXml(XmlWriter xmlWriter, ActionEntry action)
	{
		xmlWriter.WriteStartElement("action");
		xmlWriter.WriteAttributeString("name", ReverseActionMap[action.Action]);
		if (!string.IsNullOrEmpty(action.Extension))
		{
			xmlWriter.WriteAttributeString("ext", action.Extension);
		}
		if (!string.IsNullOrEmpty(action.ProgId))
		{
			xmlWriter.WriteAttributeString("progid", action.ProgId);
		}
		if (action.UseParent)
		{
			xmlWriter.WriteAttributeString("useParent", "true");
		}
		if (!string.IsNullOrEmpty(action.TargetExtension))
		{
			xmlWriter.WriteAttributeString("targetext", action.TargetExtension);
		}
		if (action.ClaimsDefault)
		{
			xmlWriter.WriteAttributeString("default", "true");
		}
		if (!string.IsNullOrEmpty(action.Requires))
		{
			xmlWriter.WriteAttributeString("requires", action.Requires);
		}
		if (!string.IsNullOrEmpty(action.NewExtension))
		{
			xmlWriter.WriteAttributeString("newext", action.NewExtension);
		}
		if (!string.IsNullOrEmpty(action.NewProgId))
		{
			xmlWriter.WriteAttributeString("newprogid", action.NewProgId);
		}
		xmlWriter.WriteAttributeString("urlsrc", action.UrlSrc);
		xmlWriter.WriteEndElement();
	}

	private static void WriteAppXml(XmlWriter xmlWriter, List<ActionEntry> matrix, int startIndex)
	{
		string app = matrix[startIndex].App;
		xmlWriter.WriteStartElement("app");
		xmlWriter.WriteAttributeString("name", app);
		xmlWriter.WriteAttributeString("favIconUrl", matrix[startIndex].FavIconUrl);
		if (!string.IsNullOrEmpty(matrix[startIndex].BootstrapperUrl))
		{
			xmlWriter.WriteAttributeString("bootstrapperUrl", matrix[startIndex].BootstrapperUrl);
		}
		List<string> staticResourceOrigin = matrix[startIndex].StaticResourceOrigin;
		if (staticResourceOrigin != null && staticResourceOrigin.Any())
		{
			xmlWriter.WriteAttributeString("staticResourceOrigin", string.Join(" ", staticResourceOrigin.ToArray()));
		}
		xmlWriter.WriteAttributeString("checkLicense", matrix[startIndex].ShouldCheckLicense.ToString(CultureInfo.InvariantCulture).ToLower());
		WopiZone zone = matrix[startIndex].Zone;
		for (int i = startIndex; i < matrix.Count && matrix[i].Zone == zone && matrix[i].App.Equals(app, StringComparison.Ordinal); i++)
		{
			WriteActionXml(xmlWriter, matrix[i]);
		}
		xmlWriter.WriteEndElement();
	}

	private static void WriteZoneXml(XmlWriter xmlWriter, List<ActionEntry> matrix, int startIndex)
	{
		WopiZone zone = matrix[startIndex].Zone;
		xmlWriter.WriteStartElement("net-zone");
		xmlWriter.WriteAttributeString("name", ReverseZoneMap[zone]);
		string value = string.Empty;
		for (int i = startIndex; i < matrix.Count && matrix[i].Zone == zone; i++)
		{
			if (!matrix[i].App.Equals(value, StringComparison.Ordinal))
			{
				WriteAppXml(xmlWriter, matrix, i);
				value = matrix[i].App;
			}
		}
		xmlWriter.WriteEndElement();
	}

	private static void WriteProofKeyXml(XmlWriter xmlWriter, ProofKeySet proofKeys)
	{
		xmlWriter.WriteStartElement("proof-key");
		xmlWriter.WriteAttributeString("oldvalue", proofKeys.Old);
		xmlWriter.WriteAttributeString("oldmodulus", proofKeys.OldModulus);
		xmlWriter.WriteAttributeString("oldexponent", proofKeys.OldExponent);
		xmlWriter.WriteAttributeString("value", proofKeys.Current);
		xmlWriter.WriteAttributeString("modulus", proofKeys.CurrentModulus);
		xmlWriter.WriteAttributeString("exponent", proofKeys.CurrentExponent);
		xmlWriter.WriteEndElement();
	}

	private static void WriteDiscoveryXml(XmlWriter xmlWriter, DiscoveryData data)
	{
		xmlWriter.WriteStartDocument();
		xmlWriter.WriteStartElement("wopi-discovery");
		WopiZone wopiZone = WopiZone.Invalid;
		List<ActionEntry> actions = data.Actions;
		for (int i = 0; i < actions.Count; i++)
		{
			if (actions[i].Zone != wopiZone)
			{
				WriteZoneXml(xmlWriter, actions, i);
				wopiZone = actions[i].Zone;
			}
		}
		if (data.ProofKeys != null)
		{
			WriteProofKeyXml(xmlWriter, data.ProofKeys);
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndDocument();
		xmlWriter.Flush();
	}

	public static void GenerateDiscoveryXml(DiscoveryData data, TextWriter textWriter)
	{
		GenerateDiscoveryXml(data, textWriter, doFormatting: false);
	}

	public static void GenerateDiscoveryXml(DiscoveryData data, TextWriter textWriter, bool doFormatting)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlWriterSettings.Encoding = DiscoveryXMLEncoding;
		if (doFormatting)
		{
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.IndentChars = "  ";
		}
		XmlWriter xmlWriter = XmlWriter.Create(textWriter, xmlWriterSettings);
		WriteDiscoveryXml(xmlWriter, data);
		xmlWriter.Close();
	}

	public static string GenerateDiscoveryXml(DiscoveryData data)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter textWriter = new StreamWriter(memoryStream);
		GenerateDiscoveryXml(data, textWriter);
		memoryStream.Position = 0L;
		using StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}

	public static string FixupExtension(string ext)
	{
		if (string.IsNullOrEmpty(ext))
		{
			return string.Empty;
		}
		if (ext[0] == '.')
		{
			ext = ext.Substring(1);
		}
		ext = ext.ToUpperInvariant();
		return ext;
	}

	public static bool DoesActionExistForExtension(List<ActionEntry> actionList, WopiZone zone, string ext, string progId, WopiAction action)
	{
		ext = FixupExtension(ext);
		foreach (ActionEntry action2 in actionList)
		{
			if (action2.Zone == zone && ((!string.IsNullOrEmpty(ext) && action2.FixedExtension.Equals(ext, StringComparison.InvariantCultureIgnoreCase)) || (!string.IsNullOrEmpty(progId) && action2.ProgId.Equals(progId, StringComparison.InvariantCultureIgnoreCase))) && action2.Action == action)
			{
				return true;
			}
		}
		return false;
	}

	public static List<WopiAction> GetActionsForExtension(List<ActionEntry> actionList, WopiZone zone, string ext)
	{
		ext = FixupExtension(ext);
		List<WopiAction> list = new List<WopiAction>();
		foreach (ActionEntry action in actionList)
		{
			if (action.Zone == zone && action.FixedExtension.Equals(ext, StringComparison.Ordinal))
			{
				list.Add(action.Action);
			}
		}
		return list;
	}

	public static ActionEntry GetActionEntryForDocType(List<ActionEntry> actionList, WopiZone zone, WopiAction wopiAction, string ext, string progId)
	{
		if (actionList == null || zone == WopiZone.Invalid || wopiAction == WopiAction.Invalid || (string.IsNullOrEmpty(ext) && string.IsNullOrWhiteSpace(progId)))
		{
			return null;
		}
		return actionList.Find(ActionEntry.FindActionEntry(string.Empty, zone, wopiAction, ext, progId, WopiCapability.Invalid));
	}

	public static WopiAction GetDefaultActionForExtension(List<ActionEntry> actionList, WopiZone zone, string ext, string progId)
	{
		if (actionList == null || zone == WopiZone.Invalid || (string.IsNullOrEmpty(ext) && string.IsNullOrWhiteSpace(progId)))
		{
			return WopiAction.Invalid;
		}
		ActionEntry defaultActionEntry = null;
		return GetDefaultActionForExtension(actionList, zone, ext, progId, ref defaultActionEntry);
	}

	public static WopiAction GetDefaultActionForExtension(List<ActionEntry> actionList, WopiZone zone, string ext, string progId, ref ActionEntry defaultActionEntry)
	{
		if (actionList == null)
		{
			return WopiAction.Invalid;
		}
		defaultActionEntry = null;
		ActionEntry actionEntry = null;
		ext = FixupExtension(ext);
		bool flag = false;
		foreach (ActionEntry action in actionList)
		{
			if (action.Zone == zone && action.ExtensionAndProgIdEquals(ext, progId, emptyIsMatch: false))
			{
				if (action.Action == WopiAction.View)
				{
					flag = true;
					actionEntry = action;
				}
				if (action.ClaimsDefault)
				{
					defaultActionEntry = action;
					return action.Action;
				}
			}
		}
		if (flag)
		{
			defaultActionEntry = actionEntry;
			return WopiAction.View;
		}
		return WopiAction.Invalid;
	}

	public static List<ActionEntry> FilterActionsToCapabilities(List<ActionEntry> actions, List<WopiCapability> capabilities)
	{
		List<ActionEntry> list = new List<ActionEntry>();
		foreach (ActionEntry action in actions)
		{
			bool flag = false;
			foreach (WopiCapability requiredCapability in action.RequiredCapabilities)
			{
				if (capabilities == null || !capabilities.Contains(requiredCapability))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(action);
			}
		}
		return list;
	}

	private static string ProcessSrcUrlPart(string part, WopiUrlData wacData)
	{
		int num = part.IndexOf('=');
		if (num < 0)
		{
			return string.Empty;
		}
		string text = part.Substring(num + 1);
		string text2 = string.Empty;
		if (text[text.Length - 1] == '&')
		{
			text = text.Substring(0, text.Length - 1);
			text2 = "&";
		}
		string text3 = part.Substring(0, num + 1);
		switch (text)
		{
		case "UI_LLCC":
			if (string.IsNullOrEmpty(wacData.UiCulture))
			{
				return string.Empty;
			}
			return text3 + SPHttpUtility.UrlKeyValueEncode(wacData.UiCulture) + text2;
		case "DC_LLCC":
			if (string.IsNullOrEmpty(wacData.DataCulture))
			{
				return string.Empty;
			}
			return text3 + SPHttpUtility.UrlKeyValueEncode(wacData.DataCulture) + text2;
		case "PERFSTATS":
			if (!wacData.ShowPageStats)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "EMBEDDED":
			if (!wacData.EmbeddedMode)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "DISABLE_ASYNC":
			if (!wacData.DisableAsyncNav)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "DISABLE_BROADCAST":
			if (!wacData.DisableBroadcast)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "FULLSCREEN":
			if (!wacData.Fullscreen)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "RECORDING":
			if (!wacData.Recording)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "THEME_ID":
			if (wacData.ThemeId == 0)
			{
				return string.Empty;
			}
			return text3 + wacData.ThemeId + text2;
		case "DISABLE_CHAT":
			if (!wacData.dchat)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "ACTIVITY_NAVIGATION_ID":
			if (string.IsNullOrEmpty(wacData.ActivityNavId))
			{
				return string.Empty;
			}
			return text3 + SPHttpUtility.UrlKeyValueEncode(wacData.ActivityNavId) + text2;
		case "BUSINESS_USER":
			if (!wacData.LicensedUser)
			{
				return string.Empty;
			}
			return text3 + "1" + text2;
		case "HOST_SESSION_ID":
			if (string.IsNullOrWhiteSpace(wacData.HostSessionId))
			{
				return string.Empty;
			}
			return text3 + SPHttpUtility.UrlKeyValueEncode(wacData.HostSessionId) + text2;
		default:
			return string.Empty;
		}
	}

	public static NameValueCollection ParseWacDataList(NameValueCollection queryStrings, bool includeEmbedPageParams = false)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		string[] allKeys = queryStrings.AllKeys;
		foreach (string text in allKeys)
		{
			if (!string.IsNullOrEmpty(text) && (text.StartsWith("wd", StringComparison.OrdinalIgnoreCase) || KnownWacDataParamNames.Contains(text.ToUpperInvariant()) || (includeEmbedPageParams && EmbeddingPageParamNames.Contains(text.ToUpperInvariant()))))
			{
				nameValueCollection.Add(text, queryStrings[text]);
			}
		}
		return nameValueCollection;
	}

	public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData)
	{
		return GenerateWacUrl(actionList, wacData, withAccessToken: true);
	}

	public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, bool withAccessToken)
	{
		return GenerateWacUrl(actionList, wacData, withAccessToken, applicationUrlOnly: false);
	}

	public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, bool withAccessToken, bool applicationUrlOnly)
	{
		ActionEntry actionEntry;
		return GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, withSessionContext: true, applicationUrlOnly);
	}

	public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, out ActionEntry actionEntry)
	{
		return GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken: true, withSessionContext: true);
	}

	public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, out ActionEntry actionEntry, bool withAccessToken)
	{
		return GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, withSessionContext: true);
	}

	public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, out ActionEntry actionEntry, bool withAccessToken, bool withSessionContext)
	{
		return GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, withSessionContext, applicationUrlOnly: false);
	}

	public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, out ActionEntry actionEntry, bool withAccessToken, bool withSessionContext, bool applicationUrlOnly)
	{
		actionEntry = actionList.Find(ActionEntry.FindUniqueActionEntry(wacData.Zone, wacData.Action, wacData.Extension, wacData.ProgId));
		if (actionEntry == null)
		{
			return string.Empty;
		}
		if (applicationUrlOnly)
		{
			return actionEntry.UrlSrc.Substring(0, actionEntry.UrlSrc.LastIndexOf('/'));
		}
		string[] array = actionEntry.UrlSrc.Split(_urlSplit);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			if (i % 2 == 0)
			{
				stringBuilder.Append(array[i]);
			}
			else
			{
				stringBuilder.Append(ProcessSrcUrlPart(array[i], wacData));
			}
		}
		string text = stringBuilder.ToString();
		if (!text.Contains("?"))
		{
			stringBuilder.Append("?");
		}
		else if (!text.EndsWith("&", StringComparison.Ordinal) && !text.EndsWith("?", StringComparison.Ordinal))
		{
			stringBuilder.Append("&");
		}
		stringBuilder.Append("WOPISrc");
		stringBuilder.Append("=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(wacData.WopiSrc));
		if (withAccessToken)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}", "access_token", SPHttpUtility.UrlKeyValueEncode(wacData.AccessToken), "access_token_ttl", wacData.AccessTokenTtl));
		}
		if (withSessionContext && !string.IsNullOrEmpty(wacData.SessionContext))
		{
			stringBuilder.Append("&");
			stringBuilder.Append("sc");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(wacData.SessionContext));
		}
		if (wacData.WacDataList != null)
		{
			string[] allKeys = wacData.WacDataList.AllKeys;
			foreach (string text2 in allKeys)
			{
				if (!string.IsNullOrEmpty(wacData.WacDataList[text2]))
				{
					stringBuilder.Append("&");
					stringBuilder.Append(text2);
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(wacData.WacDataList[text2]));
				}
			}
		}
		string text3 = stringBuilder.ToString();
		if (text3.Length > 2048)
		{
			if (withSessionContext && !string.IsNullOrEmpty(wacData.SessionContext))
			{
				return GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, withSessionContext: false);
			}
			throw new ArgumentException("does not yield a URL that is <= 2048 characters");
		}
		if (!Uri.IsWellFormedUriString(text3, UriKind.Absolute))
		{
			throw new ArgumentException(text3 + " is not a well formed URI");
		}
		return text3;
	}

	public static WopiUrlData DecomposeWopiUrl(List<ActionEntry> actionList, HttpRequest request, WopiAction currentAction, string extension, bool forceSsl = false)
	{
		return DecomposeWopiUrl(actionList, new HttpRequestWrapper(request), currentAction, extension, forceSsl);
	}

	public static WopiUrlData DecomposeWopiUrl(List<ActionEntry> actionList, HttpRequestBase request, WopiAction currentAction, string extension, bool forceSsl = false)
	{
		WopiUrlData data = new WopiUrlData();
		data.Zone = ZoneFromRequest(actionList, request, forceSsl);
		if (data.Zone == WopiZone.Invalid)
		{
			throw new DiscoveryEntryNotFoundException("Unable to determine zone from request");
		}
		data.Action = currentAction;
		data.WacDataList = ParseWacDataList(request.QueryString);
		data.AccessToken = GetAccessTokenFromRequest(request);
		data.AccessTokenTtl = GetAccessTokenTtlFromRequest(request);
		data.WopiSrc = request.QueryString["WOPISrc"];
		data.Extension = FixupExtension(extension);
		data.SessionContext = request.QueryString["sc"];
		data.UserIdFromFrameRequest = GetUserIdFromRequest(request);
		data.OwnerIdFromFrameRequest = GetOwnerIdFromRequest(request);
		data.FlightingAllowEarlyFeatures = GetAllowEarlyFeaturesFromRequest(request);
		TryFixupProgId(data);
		ActionEntry actionEntry = actionList.FirstOrDefault((ActionEntry entry) => IsActionEntryMatch(data, entry));
		if (actionEntry == null)
		{
			throw new DiscoveryEntryNotFoundException("Unable to determine discovery entry from request");
		}
		GetParameterizedArguments(request, data, actionEntry);
		return data;
	}

	internal static WopiZone ZoneFromRequest(List<ActionEntry> actionList, HttpRequest request, bool forceSsl)
	{
		return ZoneFromRequest(actionList, new HttpRequestWrapper(request), forceSsl);
	}

	internal static WopiZone ZoneFromRequest(List<ActionEntry> actionList, HttpRequestBase request, bool forceSsl)
	{
		string text = request.Url.Scheme;
		string host = request.Url.Host;
		if (forceSsl && string.Equals(text, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
		{
			text = Uri.UriSchemeHttps;
		}
		return ZoneFromSchemeAndHost(actionList, text, host);
	}

	internal static WopiZone ZoneFromSchemeAndHost(List<ActionEntry> actionList, string scheme, string host)
	{
		foreach (ActionEntry action in actionList)
		{
			Uri uri = new Uri(action.UrlSrc);
			if (string.Equals(uri.Host, host, StringComparison.OrdinalIgnoreCase) && string.Equals(uri.Scheme, scheme, StringComparison.OrdinalIgnoreCase))
			{
				return action.Zone;
			}
		}
		return WopiZone.Invalid;
	}

	public static string GetUtf7(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		lock (_utf7Encoding)
		{
			byte[] bytes = _utf7Encoding.GetBytes(s);
			return _asciiEncoding.GetString(bytes);
		}
	}

	public static string DecodeUtf7(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		lock (_utf7Encoding)
		{
			try
			{
				byte[] array = new byte[s.Length];
				for (int i = 0; i < s.Length; i++)
				{
					if (s[i] > '\u007f')
					{
						return string.Empty;
					}
					array[i] = (byte)s[i];
				}
				return _utf7Encoding.GetString(array);
			}
			catch (ArgumentException)
			{
			}
		}
		return string.Empty;
	}

	public static string GetBase64Encoding(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		lock (_utf8Encoding)
		{
			return Convert.ToBase64String(_utf8Encoding.GetBytes(s));
		}
	}

	public static string DecodeBase64String(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		lock (_utf8Encoding)
		{
			try
			{
				return _utf8Encoding.GetString(Convert.FromBase64String(s));
			}
			catch (FormatException)
			{
				return string.Empty;
			}
			catch (ArgumentException)
			{
				return string.Empty;
			}
		}
	}

	private static bool IsActionEntryMatch(WopiUrlData data, ActionEntry entry)
	{
		if (entry.Action == data.Action && entry.Zone == data.Zone)
		{
			if (string.IsNullOrEmpty(data.Extension) || !data.Extension.Equals(entry.FixedExtension, StringComparison.Ordinal))
			{
				if (!string.IsNullOrEmpty(data.ProgId))
				{
					return data.ProgId.Equals(entry.ProgId, StringComparison.Ordinal);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static void TryFixupProgId(WopiUrlData wopiData)
	{
		if (string.IsNullOrEmpty(wopiData.Extension) && string.IsNullOrEmpty(wopiData.ProgId))
		{
			wopiData.ProgId = "OneNote.Notebook";
		}
	}

	private static void GetParameterizedArguments(HttpRequestBase request, WopiUrlData data, ActionEntry actionEntry)
	{
		string[] array = actionEntry.UrlSrc.Split(UrlSplit);
		for (int i = 1; i < array.Length; i += 2)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length != 2)
			{
				continue;
			}
			array2[1] = array2[1].TrimEnd('&');
			if (string.IsNullOrEmpty(array2[0]))
			{
				continue;
			}
			string text = request.QueryString[array2[0]];
			if (!string.IsNullOrEmpty(text))
			{
				switch (array2[1])
				{
				case "UI_LLCC":
					data.UiCulture = text;
					break;
				case "DC_LLCC":
					data.DataCulture = text;
					break;
				case "PERFSTATS":
					data.ShowPageStats = IsSet(text);
					break;
				case "EMBEDDED":
					data.EmbeddedMode = IsSet(text);
					break;
				case "DISABLE_ASYNC":
					data.DisableAsyncNav = IsSet(text);
					break;
				case "DISABLE_BROADCAST":
					data.DisableAsyncNav = IsSet(text);
					break;
				case "FULLSCREEN":
					data.Fullscreen = IsSet(text);
					break;
				case "RECORDING":
					data.Recording = IsSet(text);
					break;
				case "THEME_ID":
					data.ThemeId = GetNumber(text);
					break;
				case "DISABLE_CHAT":
					data.dchat = IsSet(text);
					break;
				case "ACTIVITY_NAVIGATION_ID":
					data.ActivityNavId = text;
					break;
				case "BUSINESS_USER":
					data.LicensedUser = IsSet(text);
					break;
				case "HOST_SESSION_ID":
					data.HostSessionId = text;
					break;
				}
			}
		}
	}

	private static int GetNumber(string value)
	{
		if (int.TryParse(value, out var result))
		{
			return result;
		}
		return 0;
	}

	private static bool IsSet(string value)
	{
		if (!(value == "1"))
		{
			return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static HttpWebRequest CreateProxyRequest(HttpContext context, string url, string accessToken, long accessTokenTtl)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Method = "POST";
		string text;
		using (StreamReader streamReader = new StreamReader(context.Request.InputStream))
		{
			text = streamReader.ReadToEnd();
		}
		string text2 = context.Request.HttpMethod;
		if (text2.Equals("POST", StringComparison.OrdinalIgnoreCase))
		{
			string text3 = context.Request.Headers["X-HTTP-Method"] ?? context.Request.Headers["X-HTTP-Method-Override"];
			if (!string.IsNullOrEmpty(text3) && HttpTunnelVerbs.Contains(text3, StringComparer.OrdinalIgnoreCase))
			{
				text2 = text3;
			}
			string name = "X-WD-BILicenseRequired";
			if (!string.IsNullOrEmpty(context.Request.Headers[name]))
			{
				httpWebRequest.Headers[name] = context.Request.Headers[name];
			}
		}
		httpWebRequest.UserAgent = context.Request.Headers["User-Agent"];
		httpWebRequest.Accept = context.Request.Headers["Accept"];
		string text4 = string.Empty;
		string[] values = context.Request.QueryString.GetValues("wdRestPart");
		if (values != null && values.Length > 0)
		{
			text4 = values[0];
		}
		if (!string.IsNullOrEmpty(text4) && text4.StartsWith("_api", StringComparison.OrdinalIgnoreCase))
		{
			httpWebRequest.ContentType = context.Request.ContentType;
			httpWebRequest.Headers["X-AccessToken"] = accessToken;
			httpWebRequest.Headers["X-AccessTokenTtl"] = accessTokenTtl.ToString(CultureInfo.InvariantCulture);
			httpWebRequest.Headers["X-HTTP-Method"] = text2;
			if (!string.IsNullOrEmpty(context.Request.Headers["Workbook-Session-Id"]))
			{
				httpWebRequest.Headers["Workbook-Session-Id"] = context.Request.Headers["Workbook-Session-Id"];
			}
			using StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			streamWriter.Write(text);
		}
		else
		{
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			using StreamWriter streamWriter2 = new StreamWriter(httpWebRequest.GetRequestStream());
			streamWriter2.Write("access_token");
			streamWriter2.Write('=');
			streamWriter2.Write(SPHttpUtility.UrlKeyValueEncode(accessToken));
			streamWriter2.Write('&');
			streamWriter2.Write("access_token_ttl");
			streamWriter2.Write('=');
			streamWriter2.Write(accessTokenTtl);
			streamWriter2.Write("&wdOriginalMethod=");
			streamWriter2.Write(SPHttpUtility.UrlKeyValueEncode(text2));
			streamWriter2.Write("&wdOriginalBody=");
			streamWriter2.Write(SPHttpUtility.UrlKeyValueEncode(text));
		}
		return httpWebRequest;
	}

	internal static void SendProxyResponse(HttpContext context, HttpWebRequest request, IAsyncResult beginAsyncResult)
	{
		HttpWebResponse httpWebResponse;
		try
		{
			httpWebResponse = (HttpWebResponse)request.EndGetResponse(beginAsyncResult);
		}
		catch (WebException ex)
		{
			httpWebResponse = (HttpWebResponse)ex.Response;
			if (httpWebResponse == null)
			{
				throw;
			}
		}
		context.Response.ContentType = httpWebResponse.ContentType;
		context.Response.StatusCode = (int)httpWebResponse.StatusCode;
		httpWebResponse.GetResponseStream().CopyTo(context.Response.OutputStream);
		context.Response.TrySkipIisCustomErrors = true;
		foreach (string key in httpWebResponse.Headers.Keys)
		{
			if (!WebHeaderCollection.IsRestricted(key, response: true))
			{
				context.Response.Headers[key] = httpWebResponse.Headers[key];
			}
		}
		((IDisposable)httpWebResponse).Dispose();
		httpWebResponse = null;
		context.Response.End();
	}

	internal static bool GetAllowEarlyFeaturesFromRequest(HttpRequestBase request)
	{
		if (request == null)
		{
			return false;
		}
		NameValueCollection form = request.Form;
		if (form != null && !string.IsNullOrEmpty(form["wdFR"]))
		{
			return string.Equals(form["wdFR"], "1");
		}
		if (!string.IsNullOrEmpty(request.QueryString["wdFR"]))
		{
			return string.Equals(request.QueryString["wdFR"], "1");
		}
		return false;
	}

	internal static string GetUserIdFromRequest(HttpRequest request)
	{
		return GetUserIdFromRequest(new HttpRequestWrapper(request));
	}

	internal static string GetUserIdFromRequest(HttpRequestBase request)
	{
		return GetIdFromRequest(request, "user_id");
	}

	internal static string GetOwnerIdFromRequest(HttpRequestBase request)
	{
		return GetIdFromRequest(request, "owner_id");
	}

	internal static string GetLoggableUserIdFromRequest(HttpRequestBase request)
	{
		return GetIdFromRequest(request, "loggable_user_id");
	}

	internal static string GetLoggableOwnerIdFromRequest(HttpRequestBase request)
	{
		return GetIdFromRequest(request, "loggable_owner_id");
	}

	private static string GetIdFromRequest(HttpRequestBase request, string id)
	{
		if (request == null)
		{
			return string.Empty;
		}
		NameValueCollection form = request.Form;
		if (form != null && !string.IsNullOrEmpty(form[id]))
		{
			return form[id];
		}
		if (!string.IsNullOrEmpty(request.QueryString[id]))
		{
			return request.QueryString[id];
		}
		return string.Empty;
	}

	internal static string GetAccessTokenFromRequest(HttpRequest request, bool notCheckWshiAuthKey = false)
	{
		return GetAccessTokenFromRequest(new HttpRequestWrapper(request), notCheckWshiAuthKey);
	}

	internal static string GetAccessTokenFromRequest(HttpRequestBase request, bool notCheckWshiAuthKey = false)
	{
		if (request == null)
		{
			return string.Empty;
		}
		NameValueCollection form = request.Form;
		if (form != null && !string.IsNullOrEmpty(form["access_token"]))
		{
			return form["access_token"];
		}
		if (!string.IsNullOrEmpty(request.QueryString["access_token"]))
		{
			return request.QueryString["access_token"];
		}
		string text = request.QueryString["qs"];
		if (!string.IsNullOrEmpty(text))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(text);
			string text2 = nameValueCollection["access_token"];
			if (!string.IsNullOrEmpty(text2))
			{
				return text2;
			}
		}
		if (!string.IsNullOrEmpty(request.Headers["X-AccessToken"]))
		{
			return request.Headers["X-AccessToken"];
		}
		if (!string.IsNullOrEmpty(request.Headers["MOCSI-AccessToken"]))
		{
			return request.Headers["MOCSI-AccessToken"];
		}
		if (notCheckWshiAuthKey)
		{
			return string.Empty;
		}
		if (form != null && !string.IsNullOrEmpty(form["ak"]))
		{
			return form["ak"];
		}
		if (!string.IsNullOrEmpty(request.QueryString["ak"]))
		{
			return request.QueryString["ak"];
		}
		return string.Empty;
	}

	internal static long GetAccessTokenTtlFromRequest(HttpRequest request)
	{
		return GetAccessTokenTtlFromRequest(new HttpRequestWrapper(request));
	}

	internal static string GetUnparsedAccessTokenTtlFromRequest(HttpRequest request)
	{
		return GetUnparsedAccessTokenTtlFromRequest(new HttpRequestWrapper(request));
	}

	internal static string GetUnparsedAccessTokenTtlFromRequest(HttpRequestBase request)
	{
		if (request == null)
		{
			return null;
		}
		NameValueCollection form = request.Form;
		string result = null;
		if (form != null && !string.IsNullOrEmpty(form["access_token_ttl"]))
		{
			result = form["access_token_ttl"];
		}
		else if (!string.IsNullOrEmpty(request.QueryString["access_token_ttl"]))
		{
			result = request.QueryString["access_token_ttl"];
		}
		else if (!string.IsNullOrEmpty(request.Headers["X-AccessTokenTtl"]))
		{
			result = request.Headers["X-AccessTokenTtl"];
		}
		return result;
	}

	internal static long GetAccessTokenTtlFromRequest(HttpRequestBase request)
	{
		string unparsedAccessTokenTtlFromRequest = GetUnparsedAccessTokenTtlFromRequest(request);
		if (unparsedAccessTokenTtlFromRequest == null)
		{
			return 0L;
		}
		if (long.TryParse(unparsedAccessTokenTtlFromRequest, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return 0L;
	}
}
