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

namespace Microsoft.Office.OpenWebApplication
{
	// Token: 0x0200217D RID: 8573
	internal static class WopiOM
	{
		// Token: 0x1700649A RID: 25754
		// (get) Token: 0x06014FE6 RID: 85990 RVA: 0x00816C3F File Offset: 0x00814E3F
		public static Encoding DiscoveryXMLEncoding
		{
			get
			{
				return new UTF8Encoding(false);
			}
		}

		// Token: 0x06014FE7 RID: 85991 RVA: 0x00816C48 File Offset: 0x00814E48
		private static Dictionary<string, WopiZone> LoadZoneMap()
		{
			Dictionary<string, WopiZone> dictionary = new Dictionary<string, WopiZone>(StringComparer.InvariantCultureIgnoreCase);
			dictionary["internal-http"] = WopiZone.InternalHttp;
			dictionary["internal-https"] = WopiZone.InternalHttps;
			dictionary["external-http"] = WopiZone.ExternalHttp;
			dictionary["external-https"] = WopiZone.ExternalHttps;
			return dictionary;
		}

		// Token: 0x06014FE8 RID: 85992 RVA: 0x00816C94 File Offset: 0x00814E94
		private static Dictionary<string, WopiCapability> LoadCapabilityMap()
		{
			Dictionary<string, WopiCapability> dictionary = new Dictionary<string, WopiCapability>(StringComparer.InvariantCultureIgnoreCase);
			dictionary["update"] = WopiCapability.Update;
			dictionary["cobalt"] = WopiCapability.Cobalt;
			dictionary["locks"] = WopiCapability.Locks;
			dictionary["containers"] = WopiCapability.Containers;
			return dictionary;
		}

		// Token: 0x06014FE9 RID: 85993 RVA: 0x00816CE0 File Offset: 0x00814EE0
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

		// Token: 0x06014FEA RID: 85994 RVA: 0x00816E6C File Offset: 0x0081506C
		private static Dictionary<WopiZone, string> LoadReverseZoneMap()
		{
			Dictionary<WopiZone, string> dictionary = new Dictionary<WopiZone, string>();
			foreach (string text in WopiOM.ZoneMap.Keys)
			{
				dictionary[WopiOM.ZoneMap[text]] = text;
			}
			return dictionary;
		}

		// Token: 0x06014FEB RID: 85995 RVA: 0x00816ED8 File Offset: 0x008150D8
		private static Dictionary<WopiCapability, string> LoadReverseCapabilityMap()
		{
			Dictionary<WopiCapability, string> dictionary = new Dictionary<WopiCapability, string>();
			foreach (string text in WopiOM.CapabilityMap.Keys)
			{
				dictionary[WopiOM.CapabilityMap[text]] = text;
			}
			return dictionary;
		}

		// Token: 0x06014FEC RID: 85996 RVA: 0x00816F44 File Offset: 0x00815144
		private static Dictionary<WopiAction, string> LoadReverseActionMap()
		{
			Dictionary<WopiAction, string> dictionary = new Dictionary<WopiAction, string>();
			foreach (string text in WopiOM.ActionMap.Keys)
			{
				dictionary[WopiOM.ActionMap[text]] = text;
			}
			return dictionary;
		}

		// Token: 0x06014FED RID: 85997 RVA: 0x00816FB0 File Offset: 0x008151B0
		public static List<WopiCapability> GetCapabilitiesList(string capabilities)
		{
			List<WopiCapability> list;
			WopiOM.TryGetCapabilitiesList(capabilities, out list);
			return list;
		}

		// Token: 0x06014FEE RID: 85998 RVA: 0x00816FC8 File Offset: 0x008151C8
		public static bool TryGetCapabilitiesList(string capabilities, out List<WopiCapability> capabilityList)
		{
			capabilityList = new List<WopiCapability>();
			if (string.IsNullOrEmpty(capabilities))
			{
				return true;
			}
			bool flag = true;
			string[] array = capabilities.Split(WopiOM._commaSplitList);
			foreach (string text in array)
			{
				WopiCapability wopiCapability;
				if (WopiOM.CapabilityMap.TryGetValue(text, out wopiCapability))
				{
					capabilityList.Add(wopiCapability);
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06014FEF RID: 85999 RVA: 0x0081702C File Offset: 0x0081522C
		public static string GetRequiresValue(List<WopiCapability> list)
		{
			if (list == null || list.Count < 1)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			foreach (WopiCapability wopiCapability in list)
			{
				if (flag)
				{
					stringBuilder.Append(",");
				}
				else
				{
					flag = true;
				}
				stringBuilder.Append(WopiOM.ReverseCapabilityMap[wopiCapability]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014FF0 RID: 86000 RVA: 0x008170B8 File Offset: 0x008152B8
		public static bool ParseDefaultAction(string attributeValue)
		{
			return !string.IsNullOrEmpty(attributeValue) && attributeValue.Equals("true", StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06014FF1 RID: 86001 RVA: 0x008170D0 File Offset: 0x008152D0
		public static bool ParseCheckLicenseAction(string attributeValue)
		{
			if (string.IsNullOrEmpty(attributeValue))
			{
				return false;
			}
			bool flag;
			bool.TryParse(attributeValue, out flag);
			return flag;
		}

		// Token: 0x06014FF2 RID: 86002 RVA: 0x008170F4 File Offset: 0x008152F4
		public static bool TryParseAction(string name, out WopiAction action)
		{
			action = WopiAction.Invalid;
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			foreach (string text in WopiOM.ActionMap.Keys)
			{
				if (text.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					action = WopiOM.ActionMap[text];
					return true;
				}
			}
			return false;
		}

		// Token: 0x06014FF3 RID: 86003 RVA: 0x00817170 File Offset: 0x00815370
		private static void ParseApp(XPathNavigator nav, WopiZone zone, DiscoveryData data)
		{
			string attribute = nav.GetAttribute("name", "");
			if (string.IsNullOrEmpty(attribute))
			{
				return;
			}
			string attribute2 = nav.GetAttribute("favIconUrl", "");
			string attribute3 = nav.GetAttribute("bootstrapperUrl", "");
			bool flag = WopiOM.ParseCheckLicenseAction(nav.GetAttribute("checkLicense", ""));
			string attribute4 = nav.GetAttribute("staticResourceOrigin", "");
			List<string> list = null;
			if (!string.IsNullOrEmpty(attribute4))
			{
				list = attribute4.Split(new char[] { ' ' }).ToList<string>();
			}
			if (!nav.MoveToChild("action", ""))
			{
				return;
			}
			do
			{
				WopiAction wopiAction;
				if (WopiOM.TryParseAction(nav.GetAttribute("name", ""), out wopiAction))
				{
					string attribute5 = nav.GetAttribute("urlsrc", "");
					if (!string.IsNullOrEmpty(attribute5))
					{
						string attribute6 = nav.GetAttribute("ext", "");
						string attribute7 = nav.GetAttribute("progid", "");
						if (!string.IsNullOrEmpty(attribute6) || !string.IsNullOrEmpty(attribute7))
						{
							bool flag2 = false;
							string attribute8 = nav.GetAttribute("useParent", "");
							if (!string.IsNullOrEmpty(attribute8))
							{
								bool.TryParse(attribute8, out flag2);
							}
							string attribute9 = nav.GetAttribute("requires", "");
							List<WopiCapability> list2 = null;
							if (WopiOM.TryGetCapabilitiesList(attribute9, out list2))
							{
								data.Actions.Add(new ActionEntry(zone, attribute, wopiAction, attribute6, attribute7, nav.GetAttribute("targetext", ""), attribute9, WopiOM.ParseDefaultAction(nav.GetAttribute("default", "")), attribute5, nav.GetAttribute("newext", ""), nav.GetAttribute("newprogid", ""), attribute2, attribute3, list, flag2, flag));
							}
						}
					}
				}
			}
			while (nav.MoveToNext());
			nav.MoveToParent();
		}

		// Token: 0x06014FF4 RID: 86004 RVA: 0x00817354 File Offset: 0x00815554
		private static void ParseZone(XPathNavigator nav, DiscoveryData data)
		{
			string attribute = nav.GetAttribute("name", "");
			if (string.IsNullOrEmpty(attribute))
			{
				return;
			}
			foreach (string text in WopiOM.ZoneMap.Keys)
			{
				if (text.Equals(attribute, StringComparison.InvariantCultureIgnoreCase))
				{
					if (nav.MoveToChild("app", ""))
					{
						do
						{
							WopiOM.ParseApp(nav, WopiOM.ZoneMap[text], data);
						}
						while (nav.MoveToNext());
						nav.MoveToParent();
						break;
					}
					break;
				}
			}
		}

		// Token: 0x06014FF5 RID: 86005 RVA: 0x00817400 File Offset: 0x00815600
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

		// Token: 0x06014FF6 RID: 86006 RVA: 0x0081747C File Offset: 0x0081567C
		public static DiscoveryData ParseDiscoveryXml(string input, DiscoveryDataTypes dataTypes)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.XmlResolver = null;
			DiscoveryData discoveryData;
			using (StringReader stringReader = new StringReader(input))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader, xmlReaderSettings))
				{
					discoveryData = WopiOM.ParseDiscoveryXml(xmlReader, dataTypes);
				}
			}
			return discoveryData;
		}

		// Token: 0x06014FF7 RID: 86007 RVA: 0x008174F0 File Offset: 0x008156F0
		public static DiscoveryData ParseDiscoveryXml(XmlReader reader, DiscoveryDataTypes dataTypes)
		{
			DiscoveryData discoveryData = new DiscoveryData(null, null);
			XPathDocument xpathDocument = new XPathDocument(reader);
			XPathNavigator xpathNavigator = xpathDocument.CreateNavigator();
			xpathNavigator.MoveToRoot();
			xpathNavigator.MoveToFirstChild();
			if (string.Compare(xpathNavigator.LocalName, "wopi-discovery", StringComparison.InvariantCultureIgnoreCase) != 0)
			{
				return discoveryData;
			}
			if ((dataTypes & DiscoveryDataTypes.Actions) != DiscoveryDataTypes.None && xpathNavigator.MoveToChild("net-zone", ""))
			{
				do
				{
					WopiOM.ParseZone(xpathNavigator, discoveryData);
				}
				while (xpathNavigator.MoveToNext());
				xpathNavigator.MoveToParent();
			}
			if ((dataTypes & DiscoveryDataTypes.ProofKeys) != DiscoveryDataTypes.None && xpathNavigator.MoveToChild("proof-key", ""))
			{
				WopiOM.ParseProofKey(xpathNavigator, discoveryData);
				xpathNavigator.MoveToParent();
			}
			return discoveryData;
		}

		// Token: 0x06014FF8 RID: 86008 RVA: 0x00817588 File Offset: 0x00815788
		private static void WriteActionXml(XmlWriter xmlWriter, ActionEntry action)
		{
			xmlWriter.WriteStartElement("action");
			xmlWriter.WriteAttributeString("name", WopiOM.ReverseActionMap[action.Action]);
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

		// Token: 0x06014FF9 RID: 86009 RVA: 0x008176B8 File Offset: 0x008158B8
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
			if (staticResourceOrigin != null && staticResourceOrigin.Any<string>())
			{
				xmlWriter.WriteAttributeString("staticResourceOrigin", string.Join(" ", staticResourceOrigin.ToArray()));
			}
			xmlWriter.WriteAttributeString("checkLicense", matrix[startIndex].ShouldCheckLicense.ToString(CultureInfo.InvariantCulture).ToLower());
			WopiZone zone = matrix[startIndex].Zone;
			int num = startIndex;
			while (num < matrix.Count && matrix[num].Zone == zone && matrix[num].App.Equals(app, StringComparison.Ordinal))
			{
				WopiOM.WriteActionXml(xmlWriter, matrix[num]);
				num++;
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x06014FFA RID: 86010 RVA: 0x008177DC File Offset: 0x008159DC
		private static void WriteZoneXml(XmlWriter xmlWriter, List<ActionEntry> matrix, int startIndex)
		{
			WopiZone zone = matrix[startIndex].Zone;
			xmlWriter.WriteStartElement("net-zone");
			xmlWriter.WriteAttributeString("name", WopiOM.ReverseZoneMap[zone]);
			string text = string.Empty;
			int num = startIndex;
			while (num < matrix.Count && matrix[num].Zone == zone)
			{
				if (!matrix[num].App.Equals(text, StringComparison.Ordinal))
				{
					WopiOM.WriteAppXml(xmlWriter, matrix, num);
					text = matrix[num].App;
				}
				num++;
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x06014FFB RID: 86011 RVA: 0x00817870 File Offset: 0x00815A70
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

		// Token: 0x06014FFC RID: 86012 RVA: 0x008178F4 File Offset: 0x00815AF4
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
					WopiOM.WriteZoneXml(xmlWriter, actions, i);
					wopiZone = actions[i].Zone;
				}
			}
			if (data.ProofKeys != null)
			{
				WopiOM.WriteProofKeyXml(xmlWriter, data.ProofKeys);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
			xmlWriter.Flush();
		}

		// Token: 0x06014FFD RID: 86013 RVA: 0x00817976 File Offset: 0x00815B76
		public static void GenerateDiscoveryXml(DiscoveryData data, TextWriter textWriter)
		{
			WopiOM.GenerateDiscoveryXml(data, textWriter, false);
		}

		// Token: 0x06014FFE RID: 86014 RVA: 0x00817980 File Offset: 0x00815B80
		public static void GenerateDiscoveryXml(DiscoveryData data, TextWriter textWriter, bool doFormatting)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
			xmlWriterSettings.Encoding = WopiOM.DiscoveryXMLEncoding;
			if (doFormatting)
			{
				xmlWriterSettings.Indent = true;
				xmlWriterSettings.IndentChars = "  ";
			}
			XmlWriter xmlWriter = XmlWriter.Create(textWriter, xmlWriterSettings);
			WopiOM.WriteDiscoveryXml(xmlWriter, data);
			xmlWriter.Close();
		}

		// Token: 0x06014FFF RID: 86015 RVA: 0x008179D0 File Offset: 0x00815BD0
		public static string GenerateDiscoveryXml(DiscoveryData data)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream))
				{
					WopiOM.GenerateDiscoveryXml(data, streamWriter);
					memoryStream.Position = 0L;
					using (StreamReader streamReader = new StreamReader(memoryStream))
					{
						text = streamReader.ReadToEnd();
					}
				}
			}
			return text;
		}

		// Token: 0x06015000 RID: 86016 RVA: 0x00817A50 File Offset: 0x00815C50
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

		// Token: 0x06015001 RID: 86017 RVA: 0x00817A80 File Offset: 0x00815C80
		public static bool DoesActionExistForExtension(List<ActionEntry> actionList, WopiZone zone, string ext, string progId, WopiAction action)
		{
			ext = WopiOM.FixupExtension(ext);
			foreach (ActionEntry actionEntry in actionList)
			{
				if (actionEntry.Zone == zone && ((!string.IsNullOrEmpty(ext) && actionEntry.FixedExtension.Equals(ext, StringComparison.InvariantCultureIgnoreCase)) || (!string.IsNullOrEmpty(progId) && actionEntry.ProgId.Equals(progId, StringComparison.InvariantCultureIgnoreCase))) && actionEntry.Action == action)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06015002 RID: 86018 RVA: 0x00817B18 File Offset: 0x00815D18
		public static List<WopiAction> GetActionsForExtension(List<ActionEntry> actionList, WopiZone zone, string ext)
		{
			ext = WopiOM.FixupExtension(ext);
			List<WopiAction> list = new List<WopiAction>();
			foreach (ActionEntry actionEntry in actionList)
			{
				if (actionEntry.Zone == zone && actionEntry.FixedExtension.Equals(ext, StringComparison.Ordinal))
				{
					list.Add(actionEntry.Action);
				}
			}
			return list;
		}

		// Token: 0x06015003 RID: 86019 RVA: 0x00817B94 File Offset: 0x00815D94
		public static ActionEntry GetActionEntryForDocType(List<ActionEntry> actionList, WopiZone zone, WopiAction wopiAction, string ext, string progId)
		{
			if (actionList == null || zone == WopiZone.Invalid || wopiAction == WopiAction.Invalid || (string.IsNullOrEmpty(ext) && string.IsNullOrWhiteSpace(progId)))
			{
				return null;
			}
			return actionList.Find(ActionEntry.FindActionEntry(string.Empty, zone, wopiAction, ext, progId, WopiCapability.Invalid));
		}

		// Token: 0x06015004 RID: 86020 RVA: 0x00817BC8 File Offset: 0x00815DC8
		public static WopiAction GetDefaultActionForExtension(List<ActionEntry> actionList, WopiZone zone, string ext, string progId)
		{
			if (actionList == null || zone == WopiZone.Invalid || (string.IsNullOrEmpty(ext) && string.IsNullOrWhiteSpace(progId)))
			{
				return WopiAction.Invalid;
			}
			ActionEntry actionEntry = null;
			return WopiOM.GetDefaultActionForExtension(actionList, zone, ext, progId, ref actionEntry);
		}

		// Token: 0x06015005 RID: 86021 RVA: 0x00817BFC File Offset: 0x00815DFC
		public static WopiAction GetDefaultActionForExtension(List<ActionEntry> actionList, WopiZone zone, string ext, string progId, ref ActionEntry defaultActionEntry)
		{
			if (actionList == null)
			{
				return WopiAction.Invalid;
			}
			defaultActionEntry = null;
			ActionEntry actionEntry = null;
			ext = WopiOM.FixupExtension(ext);
			bool flag = false;
			foreach (ActionEntry actionEntry2 in actionList)
			{
				if (actionEntry2.Zone == zone && actionEntry2.ExtensionAndProgIdEquals(ext, progId, false))
				{
					if (actionEntry2.Action == WopiAction.View)
					{
						flag = true;
						actionEntry = actionEntry2;
					}
					if (actionEntry2.ClaimsDefault)
					{
						defaultActionEntry = actionEntry2;
						return actionEntry2.Action;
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

		// Token: 0x06015006 RID: 86022 RVA: 0x00817C9C File Offset: 0x00815E9C
		public static List<ActionEntry> FilterActionsToCapabilities(List<ActionEntry> actions, List<WopiCapability> capabilities)
		{
			List<ActionEntry> list = new List<ActionEntry>();
			foreach (ActionEntry actionEntry in actions)
			{
				bool flag = false;
				foreach (WopiCapability wopiCapability in actionEntry.RequiredCapabilities)
				{
					if (capabilities == null || !capabilities.Contains(wopiCapability))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(actionEntry);
				}
			}
			return list;
		}

		// Token: 0x06015007 RID: 86023 RVA: 0x00817D44 File Offset: 0x00815F44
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
			string text4;
			switch (text4 = text)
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
			}
			return string.Empty;
		}

		// Token: 0x06015008 RID: 86024 RVA: 0x00818058 File Offset: 0x00816258
		public static NameValueCollection ParseWacDataList(NameValueCollection queryStrings, bool includeEmbedPageParams = false)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			foreach (string text in queryStrings.AllKeys)
			{
				if (!string.IsNullOrEmpty(text) && (text.StartsWith("wd", StringComparison.OrdinalIgnoreCase) || WopiOM.KnownWacDataParamNames.Contains(text.ToUpperInvariant()) || (includeEmbedPageParams && WopiOM.EmbeddingPageParamNames.Contains(text.ToUpperInvariant()))))
				{
					nameValueCollection.Add(text, queryStrings[text]);
				}
			}
			return nameValueCollection;
		}

		// Token: 0x06015009 RID: 86025 RVA: 0x008180D0 File Offset: 0x008162D0
		public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData)
		{
			return WopiOM.GenerateWacUrl(actionList, wacData, true);
		}

		// Token: 0x0601500A RID: 86026 RVA: 0x008180DA File Offset: 0x008162DA
		public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, bool withAccessToken)
		{
			return WopiOM.GenerateWacUrl(actionList, wacData, withAccessToken, false);
		}

		// Token: 0x0601500B RID: 86027 RVA: 0x008180E8 File Offset: 0x008162E8
		public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, bool withAccessToken, bool applicationUrlOnly)
		{
			ActionEntry actionEntry;
			return WopiOM.GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, true, applicationUrlOnly);
		}

		// Token: 0x0601500C RID: 86028 RVA: 0x00818101 File Offset: 0x00816301
		public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, out ActionEntry actionEntry)
		{
			return WopiOM.GenerateWacUrl(actionList, wacData, out actionEntry, true, true);
		}

		// Token: 0x0601500D RID: 86029 RVA: 0x0081810D File Offset: 0x0081630D
		public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, out ActionEntry actionEntry, bool withAccessToken)
		{
			return WopiOM.GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, true);
		}

		// Token: 0x0601500E RID: 86030 RVA: 0x00818119 File Offset: 0x00816319
		public static string GenerateWacUrl(List<ActionEntry> actionList, WopiUrlData wacData, out ActionEntry actionEntry, bool withAccessToken, bool withSessionContext)
		{
			return WopiOM.GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, withSessionContext, false);
		}

		// Token: 0x0601500F RID: 86031 RVA: 0x00818128 File Offset: 0x00816328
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
			string[] array = actionEntry.UrlSrc.Split(WopiOM._urlSplit);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				if (i % 2 == 0)
				{
					stringBuilder.Append(array[i]);
				}
				else
				{
					stringBuilder.Append(WopiOM.ProcessSrcUrlPart(array[i], wacData));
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
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}", new object[]
				{
					"access_token",
					SPHttpUtility.UrlKeyValueEncode(wacData.AccessToken),
					"access_token_ttl",
					wacData.AccessTokenTtl
				}));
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
				foreach (string text2 in wacData.WacDataList.AllKeys)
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
					return WopiOM.GenerateWacUrl(actionList, wacData, out actionEntry, withAccessToken, false);
				}
				throw new ArgumentException("does not yield a URL that is <= 2048 characters");
			}
			else
			{
				if (!Uri.IsWellFormedUriString(text3, UriKind.Absolute))
				{
					throw new ArgumentException(text3 + " is not a well formed URI");
				}
				return text3;
			}
		}

		// Token: 0x06015010 RID: 86032 RVA: 0x008183B1 File Offset: 0x008165B1
		public static WopiUrlData DecomposeWopiUrl(List<ActionEntry> actionList, HttpRequest request, WopiAction currentAction, string extension, bool forceSsl = false)
		{
			return WopiOM.DecomposeWopiUrl(actionList, new HttpRequestWrapper(request), currentAction, extension, forceSsl);
		}

		// Token: 0x06015011 RID: 86033 RVA: 0x008183DC File Offset: 0x008165DC
		public static WopiUrlData DecomposeWopiUrl(List<ActionEntry> actionList, HttpRequestBase request, WopiAction currentAction, string extension, bool forceSsl = false)
		{
			WopiUrlData data = new WopiUrlData();
			data.Zone = WopiOM.ZoneFromRequest(actionList, request, forceSsl);
			if (data.Zone == WopiZone.Invalid)
			{
				throw new DiscoveryEntryNotFoundException("Unable to determine zone from request");
			}
			data.Action = currentAction;
			data.WacDataList = WopiOM.ParseWacDataList(request.QueryString, false);
			data.AccessToken = WopiOM.GetAccessTokenFromRequest(request, false);
			data.AccessTokenTtl = WopiOM.GetAccessTokenTtlFromRequest(request);
			data.WopiSrc = request.QueryString["WOPISrc"];
			data.Extension = WopiOM.FixupExtension(extension);
			data.SessionContext = request.QueryString["sc"];
			data.UserIdFromFrameRequest = WopiOM.GetUserIdFromRequest(request);
			data.OwnerIdFromFrameRequest = WopiOM.GetOwnerIdFromRequest(request);
			data.FlightingAllowEarlyFeatures = WopiOM.GetAllowEarlyFeaturesFromRequest(request);
			WopiOM.TryFixupProgId(data);
			ActionEntry actionEntry = actionList.FirstOrDefault<ActionEntry>((ActionEntry entry) => WopiOM.IsActionEntryMatch(data, entry));
			if (actionEntry == null)
			{
				throw new DiscoveryEntryNotFoundException("Unable to determine discovery entry from request");
			}
			WopiOM.GetParameterizedArguments(request, data, actionEntry);
			return data;
		}

		// Token: 0x06015012 RID: 86034 RVA: 0x00818525 File Offset: 0x00816725
		internal static WopiZone ZoneFromRequest(List<ActionEntry> actionList, HttpRequest request, bool forceSsl)
		{
			return WopiOM.ZoneFromRequest(actionList, new HttpRequestWrapper(request), forceSsl);
		}

		// Token: 0x06015013 RID: 86035 RVA: 0x00818534 File Offset: 0x00816734
		internal static WopiZone ZoneFromRequest(List<ActionEntry> actionList, HttpRequestBase request, bool forceSsl)
		{
			string text = request.Url.Scheme;
			string host = request.Url.Host;
			if (forceSsl && string.Equals(text, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
			{
				text = Uri.UriSchemeHttps;
			}
			return WopiOM.ZoneFromSchemeAndHost(actionList, text, host);
		}

		// Token: 0x06015014 RID: 86036 RVA: 0x00818578 File Offset: 0x00816778
		internal static WopiZone ZoneFromSchemeAndHost(List<ActionEntry> actionList, string scheme, string host)
		{
			foreach (ActionEntry actionEntry in actionList)
			{
				Uri uri = new Uri(actionEntry.UrlSrc);
				if (string.Equals(uri.Host, host, StringComparison.OrdinalIgnoreCase) && string.Equals(uri.Scheme, scheme, StringComparison.OrdinalIgnoreCase))
				{
					return actionEntry.Zone;
				}
			}
			return WopiZone.Invalid;
		}

		// Token: 0x06015015 RID: 86037 RVA: 0x008185F8 File Offset: 0x008167F8
		public static string GetUtf7(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return string.Empty;
			}
			string @string;
			lock (WopiOM._utf7Encoding)
			{
				byte[] bytes = WopiOM._utf7Encoding.GetBytes(s);
				@string = WopiOM._asciiEncoding.GetString(bytes);
			}
			return @string;
		}

		// Token: 0x06015016 RID: 86038 RVA: 0x00818658 File Offset: 0x00816858
		public static string DecodeUtf7(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return string.Empty;
			}
			lock (WopiOM._utf7Encoding)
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
					return WopiOM._utf7Encoding.GetString(array);
				}
				catch (ArgumentException)
				{
				}
			}
			return string.Empty;
		}

		// Token: 0x06015017 RID: 86039 RVA: 0x00818700 File Offset: 0x00816900
		public static string GetBase64Encoding(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return string.Empty;
			}
			string text;
			lock (WopiOM._utf8Encoding)
			{
				text = Convert.ToBase64String(WopiOM._utf8Encoding.GetBytes(s));
			}
			return text;
		}

		// Token: 0x06015018 RID: 86040 RVA: 0x0081875C File Offset: 0x0081695C
		public static string DecodeBase64String(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return string.Empty;
			}
			string text;
			lock (WopiOM._utf8Encoding)
			{
				try
				{
					text = WopiOM._utf8Encoding.GetString(Convert.FromBase64String(s));
				}
				catch (FormatException)
				{
					text = string.Empty;
				}
				catch (ArgumentException)
				{
					text = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x06015019 RID: 86041 RVA: 0x008187E0 File Offset: 0x008169E0
		private static bool IsActionEntryMatch(WopiUrlData data, ActionEntry entry)
		{
			return entry.Action == data.Action && entry.Zone == data.Zone && ((!string.IsNullOrEmpty(data.Extension) && data.Extension.Equals(entry.FixedExtension, StringComparison.Ordinal)) || (!string.IsNullOrEmpty(data.ProgId) && data.ProgId.Equals(entry.ProgId, StringComparison.Ordinal)));
		}

		// Token: 0x0601501A RID: 86042 RVA: 0x0081884F File Offset: 0x00816A4F
		internal static void TryFixupProgId(WopiUrlData wopiData)
		{
			if (string.IsNullOrEmpty(wopiData.Extension) && string.IsNullOrEmpty(wopiData.ProgId))
			{
				wopiData.ProgId = "OneNote.Notebook";
			}
		}

		// Token: 0x0601501B RID: 86043 RVA: 0x00818878 File Offset: 0x00816A78
		private static void GetParameterizedArguments(HttpRequestBase request, WopiUrlData data, ActionEntry actionEntry)
		{
			string[] array = actionEntry.UrlSrc.Split(WopiOM.UrlSplit);
			for (int i = 1; i < array.Length; i += 2)
			{
				string[] array2 = array[i].Split(new char[] { '=' });
				if (array2.Length == 2)
				{
					array2[1] = array2[1].TrimEnd(new char[] { '&' });
					if (!string.IsNullOrEmpty(array2[0]))
					{
						string text = request.QueryString[array2[0]];
						string text2;
						if (!string.IsNullOrEmpty(text) && (text2 = array2[1]) != null)
						{
							if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601499d-1 == null)
							{
								<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601499d-1 = new Dictionary<string, int>(13)
								{
									{ "UI_LLCC", 0 },
									{ "DC_LLCC", 1 },
									{ "PERFSTATS", 2 },
									{ "EMBEDDED", 3 },
									{ "DISABLE_ASYNC", 4 },
									{ "DISABLE_BROADCAST", 5 },
									{ "FULLSCREEN", 6 },
									{ "RECORDING", 7 },
									{ "THEME_ID", 8 },
									{ "DISABLE_CHAT", 9 },
									{ "ACTIVITY_NAVIGATION_ID", 10 },
									{ "BUSINESS_USER", 11 },
									{ "HOST_SESSION_ID", 12 }
								};
							}
							int num;
							if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601499d-1.TryGetValue(text2, out num))
							{
								switch (num)
								{
								case 0:
									data.UiCulture = text;
									break;
								case 1:
									data.DataCulture = text;
									break;
								case 2:
									data.ShowPageStats = WopiOM.IsSet(text);
									break;
								case 3:
									data.EmbeddedMode = WopiOM.IsSet(text);
									break;
								case 4:
									data.DisableAsyncNav = WopiOM.IsSet(text);
									break;
								case 5:
									data.DisableAsyncNav = WopiOM.IsSet(text);
									break;
								case 6:
									data.Fullscreen = WopiOM.IsSet(text);
									break;
								case 7:
									data.Recording = WopiOM.IsSet(text);
									break;
								case 8:
									data.ThemeId = WopiOM.GetNumber(text);
									break;
								case 9:
									data.dchat = WopiOM.IsSet(text);
									break;
								case 10:
									data.ActivityNavId = text;
									break;
								case 11:
									data.LicensedUser = WopiOM.IsSet(text);
									break;
								case 12:
									data.HostSessionId = text;
									break;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601501C RID: 86044 RVA: 0x00818AD4 File Offset: 0x00816CD4
		private static int GetNumber(string value)
		{
			int num;
			if (int.TryParse(value, out num))
			{
				return num;
			}
			return 0;
		}

		// Token: 0x0601501D RID: 86045 RVA: 0x00818AEE File Offset: 0x00816CEE
		private static bool IsSet(string value)
		{
			return value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601501E RID: 86046 RVA: 0x00818B0C File Offset: 0x00816D0C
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
				if (!string.IsNullOrEmpty(text3) && WopiOM.HttpTunnelVerbs.Contains(text3, StringComparer.OrdinalIgnoreCase))
				{
					text2 = text3;
				}
				string text4 = "X-WD-BILicenseRequired";
				if (!string.IsNullOrEmpty(context.Request.Headers[text4]))
				{
					httpWebRequest.Headers[text4] = context.Request.Headers[text4];
				}
			}
			httpWebRequest.UserAgent = context.Request.Headers["User-Agent"];
			httpWebRequest.Accept = context.Request.Headers["Accept"];
			string text5 = string.Empty;
			string[] values = context.Request.QueryString.GetValues("wdRestPart");
			if (values != null && values.Length > 0)
			{
				text5 = values[0];
			}
			if (!string.IsNullOrEmpty(text5) && text5.StartsWith("_api", StringComparison.OrdinalIgnoreCase))
			{
				httpWebRequest.ContentType = context.Request.ContentType;
				httpWebRequest.Headers["X-AccessToken"] = accessToken;
				httpWebRequest.Headers["X-AccessTokenTtl"] = accessTokenTtl.ToString(CultureInfo.InvariantCulture);
				httpWebRequest.Headers["X-HTTP-Method"] = text2;
				if (!string.IsNullOrEmpty(context.Request.Headers["Workbook-Session-Id"]))
				{
					httpWebRequest.Headers["Workbook-Session-Id"] = context.Request.Headers["Workbook-Session-Id"];
				}
				using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
				{
					streamWriter.Write(text);
					return httpWebRequest;
				}
			}
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			using (StreamWriter streamWriter2 = new StreamWriter(httpWebRequest.GetRequestStream()))
			{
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

		// Token: 0x0601501F RID: 86047 RVA: 0x00818E0C File Offset: 0x0081700C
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
			foreach (object obj in httpWebResponse.Headers.Keys)
			{
				string text = (string)obj;
				if (!WebHeaderCollection.IsRestricted(text, true))
				{
					context.Response.Headers[text] = httpWebResponse.Headers[text];
				}
			}
			((IDisposable)httpWebResponse).Dispose();
			httpWebResponse = null;
			context.Response.End();
		}

		// Token: 0x06015020 RID: 86048 RVA: 0x00818F14 File Offset: 0x00817114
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
			return !string.IsNullOrEmpty(request.QueryString["wdFR"]) && string.Equals(request.QueryString["wdFR"], "1");
		}

		// Token: 0x06015021 RID: 86049 RVA: 0x00818F8B File Offset: 0x0081718B
		internal static string GetUserIdFromRequest(HttpRequest request)
		{
			return WopiOM.GetUserIdFromRequest(new HttpRequestWrapper(request));
		}

		// Token: 0x06015022 RID: 86050 RVA: 0x00818F98 File Offset: 0x00817198
		internal static string GetUserIdFromRequest(HttpRequestBase request)
		{
			return WopiOM.GetIdFromRequest(request, "user_id");
		}

		// Token: 0x06015023 RID: 86051 RVA: 0x00818FA5 File Offset: 0x008171A5
		internal static string GetOwnerIdFromRequest(HttpRequestBase request)
		{
			return WopiOM.GetIdFromRequest(request, "owner_id");
		}

		// Token: 0x06015024 RID: 86052 RVA: 0x00818FB2 File Offset: 0x008171B2
		internal static string GetLoggableUserIdFromRequest(HttpRequestBase request)
		{
			return WopiOM.GetIdFromRequest(request, "loggable_user_id");
		}

		// Token: 0x06015025 RID: 86053 RVA: 0x00818FBF File Offset: 0x008171BF
		internal static string GetLoggableOwnerIdFromRequest(HttpRequestBase request)
		{
			return WopiOM.GetIdFromRequest(request, "loggable_owner_id");
		}

		// Token: 0x06015026 RID: 86054 RVA: 0x00818FCC File Offset: 0x008171CC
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

		// Token: 0x06015027 RID: 86055 RVA: 0x00819027 File Offset: 0x00817227
		internal static string GetAccessTokenFromRequest(HttpRequest request, bool notCheckWshiAuthKey = false)
		{
			return WopiOM.GetAccessTokenFromRequest(new HttpRequestWrapper(request), notCheckWshiAuthKey);
		}

		// Token: 0x06015028 RID: 86056 RVA: 0x00819038 File Offset: 0x00817238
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

		// Token: 0x06015029 RID: 86057 RVA: 0x0081917B File Offset: 0x0081737B
		internal static long GetAccessTokenTtlFromRequest(HttpRequest request)
		{
			return WopiOM.GetAccessTokenTtlFromRequest(new HttpRequestWrapper(request));
		}

		// Token: 0x0601502A RID: 86058 RVA: 0x00819188 File Offset: 0x00817388
		internal static string GetUnparsedAccessTokenTtlFromRequest(HttpRequest request)
		{
			return WopiOM.GetUnparsedAccessTokenTtlFromRequest(new HttpRequestWrapper(request));
		}

		// Token: 0x0601502B RID: 86059 RVA: 0x00819198 File Offset: 0x00817398
		internal static string GetUnparsedAccessTokenTtlFromRequest(HttpRequestBase request)
		{
			if (request == null)
			{
				return null;
			}
			NameValueCollection form = request.Form;
			string text = null;
			if (form != null && !string.IsNullOrEmpty(form["access_token_ttl"]))
			{
				text = form["access_token_ttl"];
			}
			else if (!string.IsNullOrEmpty(request.QueryString["access_token_ttl"]))
			{
				text = request.QueryString["access_token_ttl"];
			}
			else if (!string.IsNullOrEmpty(request.Headers["X-AccessTokenTtl"]))
			{
				text = request.Headers["X-AccessTokenTtl"];
			}
			return text;
		}

		// Token: 0x0601502C RID: 86060 RVA: 0x0081922C File Offset: 0x0081742C
		internal static long GetAccessTokenTtlFromRequest(HttpRequestBase request)
		{
			string unparsedAccessTokenTtlFromRequest = WopiOM.GetUnparsedAccessTokenTtlFromRequest(request);
			if (unparsedAccessTokenTtlFromRequest == null)
			{
				return 0L;
			}
			long num;
			if (long.TryParse(unparsedAccessTokenTtlFromRequest, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
			{
				return num;
			}
			return 0L;
		}

		// Token: 0x0400DAC4 RID: 56004
		public const string WopiSrcParamName = "WOPISrc";

		// Token: 0x0400DAC5 RID: 56005
		public const string SessionContextParamName = "sc";

		// Token: 0x0400DAC6 RID: 56006
		public const string AccessTokenParamName = "access_token";

		// Token: 0x0400DAC7 RID: 56007
		public const string AccessTokenTtlParamName = "access_token_ttl";

		// Token: 0x0400DAC8 RID: 56008
		public const string TargetWopiSrcParamName = "WOPITarget";

		// Token: 0x0400DAC9 RID: 56009
		public const string TargetAccessTokenParamName = "target_access_token";

		// Token: 0x0400DACA RID: 56010
		public const string AccessTokenHeaderName = "X-AccessToken";

		// Token: 0x0400DACB RID: 56011
		public const string AccessTokenTtlHeaderName = "X-AccessTokenTtl";

		// Token: 0x0400DACC RID: 56012
		public const string TestFlightIdParamName = "wdtf";

		// Token: 0x0400DACD RID: 56013
		public const string UserIdFromFrameRequestParamName = "user_id";

		// Token: 0x0400DACE RID: 56014
		public const string OwnerIdFromFrameRequestParamName = "owner_id";

		// Token: 0x0400DACF RID: 56015
		public const string LoggableUserIdFromFrameRequestParamName = "loggable_user_id";

		// Token: 0x0400DAD0 RID: 56016
		public const string LoggableOwnerIdFromFrameRequestParamName = "loggable_owner_id";

		// Token: 0x0400DAD1 RID: 56017
		public const string AllowEarlyFeaturesParamName = "wdFR";

		// Token: 0x0400DAD2 RID: 56018
		public const string DiscoveryRoot = "wopi-discovery";

		// Token: 0x0400DAD3 RID: 56019
		public const string DiscoveryZone = "net-zone";

		// Token: 0x0400DAD4 RID: 56020
		public const string DiscoveryApp = "app";

		// Token: 0x0400DAD5 RID: 56021
		public const string DiscoveryAction = "action";

		// Token: 0x0400DAD6 RID: 56022
		public const string DiscoveryProofKey = "proof-key";

		// Token: 0x0400DAD7 RID: 56023
		public const string DiscoveryNameAttr = "name";

		// Token: 0x0400DAD8 RID: 56024
		public const string DiscoveryFavIconUrlAttr = "favIconUrl";

		// Token: 0x0400DAD9 RID: 56025
		public const string DiscoveryBootstrapperUrlAttr = "bootstrapperUrl";

		// Token: 0x0400DADA RID: 56026
		public const string DiscoveryStaticResourceOriginAttr = "staticResourceOrigin";

		// Token: 0x0400DADB RID: 56027
		public const string DiscoveryCheckLicenseAttr = "checkLicense";

		// Token: 0x0400DADC RID: 56028
		public const string DiscoveryExtAttr = "ext";

		// Token: 0x0400DADD RID: 56029
		public const string DiscoveryUseParentAttr = "useParent";

		// Token: 0x0400DADE RID: 56030
		public const string DiscoveryRequiresAttr = "requires";

		// Token: 0x0400DADF RID: 56031
		public const string DiscoveryProgIdAttr = "progid";

		// Token: 0x0400DAE0 RID: 56032
		public const string DiscoveryNewExtAttr = "newext";

		// Token: 0x0400DAE1 RID: 56033
		public const string DiscoveryNewProgIdAttr = "newprogid";

		// Token: 0x0400DAE2 RID: 56034
		public const string DiscoveryTargetExtAttr = "targetext";

		// Token: 0x0400DAE3 RID: 56035
		public const string DiscoveryDefaultAttr = "default";

		// Token: 0x0400DAE4 RID: 56036
		public const string DiscoveryUrlSrcAttr = "urlsrc";

		// Token: 0x0400DAE5 RID: 56037
		public const string DiscoveryValueAttr = "value";

		// Token: 0x0400DAE6 RID: 56038
		public const string DiscoveryModulusAttr = "modulus";

		// Token: 0x0400DAE7 RID: 56039
		public const string DiscoveryExponentAttr = "exponent";

		// Token: 0x0400DAE8 RID: 56040
		public const string DiscoveryOldValueAttr = "oldvalue";

		// Token: 0x0400DAE9 RID: 56041
		public const string DiscoveryOldModulusAttr = "oldmodulus";

		// Token: 0x0400DAEA RID: 56042
		public const string DiscoveryOldExponentAttr = "oldexponent";

		// Token: 0x0400DAEB RID: 56043
		public const string DiscoveryDefaultValue = "true";

		// Token: 0x0400DAEC RID: 56044
		public const string DiscoveryTrueValue = "true";

		// Token: 0x0400DAED RID: 56045
		public const string DiscoveryNamespace = "";

		// Token: 0x0400DAEE RID: 56046
		public const string HostBIEnabled = "HostBIEnabled";

		// Token: 0x0400DAEF RID: 56047
		public const string HostExtendedBIEnabled = "HostExtendedBIEnabled";

		// Token: 0x0400DAF0 RID: 56048
		public const string HostLicenses = "HostLicenses";

		// Token: 0x0400DAF1 RID: 56049
		public const string HostLayoutsFolder = "HostLayoutsFolder";

		// Token: 0x0400DAF2 RID: 56050
		public const string HostClientUrl = "HostClientUrl";

		// Token: 0x0400DAF3 RID: 56051
		public const string HostMsFormEnabled = "HostMsFormEnabled";

		// Token: 0x0400DAF4 RID: 56052
		public const string WacDataParamName = "wd";

		// Token: 0x0400DAF5 RID: 56053
		public const int MaxWopiSrcLength = 1500;

		// Token: 0x0400DAF6 RID: 56054
		public static List<string> KnownWacDataParamNames = new List<string> { "ACTIVECELL", "ALLOWTYPING", "ALLOWINTERACTIVITY", "ITEM", "RANGE", "SHOWPAGESTATS", "DCHAT" };

		// Token: 0x0400DAF7 RID: 56055
		public static List<string> ReservedParamNames = new List<string>
		{
			"WOPISrc".ToUpperInvariant(),
			"access_token".ToUpperInvariant(),
			"WOPITarget".ToUpperInvariant(),
			"target_access_token".ToUpperInvariant()
		};

		// Token: 0x0400DAF8 RID: 56056
		public static Dictionary<string, WopiZone> ZoneMap = WopiOM.LoadZoneMap();

		// Token: 0x0400DAF9 RID: 56057
		public static Dictionary<string, WopiCapability> CapabilityMap = WopiOM.LoadCapabilityMap();

		// Token: 0x0400DAFA RID: 56058
		public static Dictionary<string, WopiAction> ActionMap = WopiOM.LoadActionMap();

		// Token: 0x0400DAFB RID: 56059
		public static Dictionary<WopiZone, string> ReverseZoneMap = WopiOM.LoadReverseZoneMap();

		// Token: 0x0400DAFC RID: 56060
		public static Dictionary<WopiCapability, string> ReverseCapabilityMap = WopiOM.LoadReverseCapabilityMap();

		// Token: 0x0400DAFD RID: 56061
		public static Dictionary<WopiAction, string> ReverseActionMap = WopiOM.LoadReverseActionMap();

		// Token: 0x0400DAFE RID: 56062
		private static readonly string[] HttpTunnelVerbs = new string[] { "GET", "PUT", "DELETE", "PATCH" };

		// Token: 0x0400DAFF RID: 56063
		private static HashSet<string> EmbeddingPageParamNames = new HashSet<string> { "EMBEDDINGPAGEORIGIN", "EMBEDDINGPAGESESSIONINFO" };

		// Token: 0x0400DB00 RID: 56064
		private static char[] _commaSplitList = new char[] { ',' };

		// Token: 0x0400DB01 RID: 56065
		private static char[] _urlSplit = new char[] { '<', '>' };

		// Token: 0x0400DB02 RID: 56066
		private static UTF7Encoding _utf7Encoding = new UTF7Encoding();

		// Token: 0x0400DB03 RID: 56067
		private static ASCIIEncoding _asciiEncoding = new ASCIIEncoding();

		// Token: 0x0400DB04 RID: 56068
		private static UTF8Encoding _utf8Encoding = new UTF8Encoding();

		// Token: 0x0400DB05 RID: 56069
		private static readonly char[] UrlSplit = new char[] { '<', '>' };

		// Token: 0x0200217E RID: 8574
		[DataContract]
		internal class HostNotesParameters
		{
			// Token: 0x0400DB06 RID: 56070
			[DataMember]
			internal string Licenses;

			// Token: 0x0400DB07 RID: 56071
			[DataMember]
			internal string LayoutsFolder;

			// Token: 0x0400DB08 RID: 56072
			[DataMember]
			internal string ClientUrl;
		}

		// Token: 0x0200217F RID: 8575
		[DataContract]
		[Serializable]
		internal class UserInfo
		{
			// Token: 0x0601502F RID: 86063 RVA: 0x0081940C File Offset: 0x0081760C
			public string Serialize()
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(WopiOM.UserInfo));
				string @string;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					dataContractJsonSerializer.WriteObject(memoryStream, this);
					@string = Encoding.ASCII.GetString(memoryStream.ToArray());
				}
				return @string;
			}

			// Token: 0x0400DB09 RID: 56073
			[DataMember(Name = "L")]
			internal string LicenseTokenGoodUntil;

			// Token: 0x0400DB0A RID: 56074
			[DataMember(Name = "T")]
			internal string TenantId;

			// Token: 0x0400DB0B RID: 56075
			[DataMember(Name = "U")]
			internal string UserId;

			// Token: 0x0400DB0C RID: 56076
			[DataMember(Name = "V")]
			internal uint? PrivacyNoticeVersionSeen;
		}
	}
}
