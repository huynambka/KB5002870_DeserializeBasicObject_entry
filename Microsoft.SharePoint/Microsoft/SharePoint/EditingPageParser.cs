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

namespace Microsoft.SharePoint
{
	// Token: 0x020015A5 RID: 5541
	internal class EditingPageParser : PageParser
	{
		// Token: 0x0600E1F4 RID: 57844 RVA: 0x0058F33C File Offset: 0x0058D53C
		private static IReadOnlyList<TagPrefixRegistration> LoadFromFarm()
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				return EditingPageParser.EmptyTagPrefixList;
			}
			string text = local.Properties[EditingPageParser.RegisterTagPrefixPropertyKey] as string;
			if (string.IsNullOrEmpty(text))
			{
				return EditingPageParser.EmptyTagPrefixList;
			}
			IReadOnlyList<TagPrefixRegistration> readOnlyList;
			try
			{
				ULS.SendTraceTag(503842845U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Read farm-level TagPrefix registrations from property '{0}'. JSON value: {1}.", new object[]
				{
					EditingPageParser.RegisterTagPrefixPropertyKey,
					text
				});
				List<TagPrefixRegistration> list = JsonConvert.DeserializeObject<List<TagPrefixRegistration>>(text);
				readOnlyList = list ?? EditingPageParser.EmptyTagPrefixList;
			}
			catch (JsonException ex)
			{
				ULS.SendTraceTag(503849217U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load farm-level TagPrefix registrations from property '{0}' due to invalid JSON. Error: {1}", new object[]
				{
					EditingPageParser.RegisterTagPrefixPropertyKey,
					ex.Message
				});
				readOnlyList = EditingPageParser.EmptyTagPrefixList;
			}
			return readOnlyList;
		}

		// Token: 0x0600E1F5 RID: 57845 RVA: 0x0058F414 File Offset: 0x0058D614
		private static bool IsAssemblyNamespaceValid(string assemblyName, string namespaceName)
		{
			return !string.IsNullOrEmpty(assemblyName) && !string.IsNullOrEmpty(namespaceName) && EditingPageParser.AssemblyRegex.IsMatch(assemblyName) && EditingPageParser.NamespaceRegex.IsMatch(namespaceName);
		}

		// Token: 0x0600E1F6 RID: 57846 RVA: 0x0058F440 File Offset: 0x0058D640
		internal static bool VerifySPDControlMarkup(string dscXml)
		{
			ULS.SendTraceTag(590914693U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VerifySPDControlMarkup: (Should not be called) Verify control markup to determine if to ignore Parser filter.");
			return false;
		}

		// Token: 0x0600E1F7 RID: 57847 RVA: 0x0058F45C File Offset: 0x0058D65C
		internal static void VerifyControlOnSafeList(string dscXml, RegisterDirectiveManager registerDirectiveManager, SPWeb web, bool blockServerSideIncludes = false, bool blockPropertyTraversal = false)
		{
			Hashtable hashtable = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			Hashtable hashtable2 = new Hashtable();
			List<string> list = new List<string>();
			EditingPageParser.InitializeRegisterTable(hashtable, registerDirectiveManager);
			EditingPageParser.ParseStringInternal(dscXml, hashtable2, hashtable, list, blockPropertyTraversal);
			foreach (object obj in hashtable.Values)
			{
				ArrayList arrayList = (ArrayList)obj;
				foreach (object obj2 in arrayList)
				{
					Triplet triplet = (Triplet)obj2;
					if (string.IsNullOrEmpty((string)triplet.Third))
					{
						string text = (string)triplet.Second;
						string text2 = (string)triplet.First;
						if (!EditingPageParser.IsAssemblyNamespaceValid(text, text2))
						{
							ULS.SendTraceTag(504656268U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Register directive(s) contains invalid values");
							throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe", new object[0]));
						}
					}
				}
			}
			if (blockServerSideIncludes && list.Count > 0)
			{
				ULS.SendTraceTag(42059668U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VerifyControlOnSafeList: Blocking control XML due to unsafe server side includes");
				throw new ArgumentException("Unsafe server-side includes", "dscXml");
			}
			foreach (object obj3 in hashtable2)
			{
				Tuple<string, string, bool, bool> tuple = (Tuple<string, string, bool, bool>)((DictionaryEntry)obj3).Value;
				string item = tuple.Item1;
				string text3 = tuple.Item2.ToLower(CultureInfo.InvariantCulture);
				bool item2 = tuple.Item3;
				bool item3 = tuple.Item4;
				if (!hashtable.ContainsKey(text3))
				{
					ULS.SendTraceTag(504656266U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping tagType {0}:{1}.", new object[] { text3, item });
					throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe", new object[0]));
				}
				ArrayList arrayList2 = (ArrayList)hashtable[text3];
				string text4 = null;
				int i = 0;
				int count = arrayList2.Count;
				while (i < count)
				{
					Triplet triplet2 = (Triplet)arrayList2[i];
					string text5 = (string)triplet2.Third;
					if (!string.IsNullOrEmpty(text5))
					{
						string text6 = (string)triplet2.First;
						if (string.Compare(text6, item, true, CultureInfo.InvariantCulture) == 0)
						{
							string text7 = text5;
							if (text7.StartsWith("~"))
							{
								text7 = text7.Substring(1);
							}
							if (!web.SafeControls.IsSafeControl(web.IsAppWeb, text7))
							{
								throw new SafeControls.UnsafeControlException(SPResource.GetString("UserControlNotSafeControl", new object[] { text5, web.Url }));
							}
							break;
						}
					}
					else
					{
						string text8 = (string)triplet2.First + "." + item;
						string text9 = (string)triplet2.Second;
						Type type = null;
						try
						{
							type = PageParser.GetControlType(text9, text8, true);
						}
						catch (TypeLoadException)
						{
							if (i < count - 1)
							{
								goto IL_037D;
							}
							ULS.SendTraceTag(504656267U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping tagType {0}:{1} tagPrefix={2} controlName={3}", new object[] { text9, text8, text3, item });
							throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe", new object[0]));
						}
						if (web.SafeControls.IsSafeControl(web.IsAppWeb, type, blockPropertyTraversal, item3, out text4))
						{
							break;
						}
						if (blockPropertyTraversal && item3)
						{
							ULS.SendTraceTag(539813467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unsafe control={0} for having property traversal char in attribute value.", new object[] { type.AssemblyQualifiedName });
							throw new SafeControls.UnsafeControlException(text4);
						}
						if (item2 || type.IsSubclassOf(typeof(Control)))
						{
							throw new SafeControls.UnsafeControlException(text4);
						}
					}
					IL_037D:
					i++;
				}
			}
		}

		// Token: 0x0600E1F8 RID: 57848 RVA: 0x0058F8C0 File Offset: 0x0058DAC0
		private static void EnsureNamespacesRegisteredFromFarm(Hashtable typeNames)
		{
			IReadOnlyList<TagPrefixRegistration> value = EditingPageParser._farmTagPrefixes.Value;
			if (value == null || value.Count == 0)
			{
				return;
			}
			foreach (TagPrefixRegistration tagPrefixRegistration in value)
			{
				if (tagPrefixRegistration != null && !string.IsNullOrEmpty(tagPrefixRegistration.TagPrefix) && !string.IsNullOrEmpty(tagPrefixRegistration.Namespace) && !string.IsNullOrEmpty(tagPrefixRegistration.Assembly))
				{
					EditingPageParser.EnsureNamespaceRegistered(typeNames, tagPrefixRegistration.TagPrefix, tagPrefixRegistration.Namespace, tagPrefixRegistration.Assembly);
				}
			}
		}

		// Token: 0x0600E1F9 RID: 57849 RVA: 0x0058F95C File Offset: 0x0058DB5C
		private static bool IsTagPrefixWhiteListed(string szControlPrefix, string szControlName = "")
		{
			bool flag = !string.IsNullOrEmpty(szControlPrefix) && EditingPageParser.AllowedTagPrefixesWhichAreNotWebControls.Contains(szControlPrefix);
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
					ULS.SendTraceTag(503849216U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping security validation for tagType {0}:{1} because its tag prefix {0} is allow-listed by admin in the farm configuration list {2}", new object[]
					{
						szControlPrefix,
						szControlName,
						SPFarm.AllowedTagPrefixesWhichAreNotWebControlsListName
					});
				}
			}
			return flag || flag2;
		}

		// Token: 0x0600E1FA RID: 57850 RVA: 0x0058F9D8 File Offset: 0x0058DBD8
		private static void InitializeRegisterTable(Hashtable typeNames, RegisterDirectiveManager registerDirectiveManager)
		{
			typeNames["asp"] = new ArrayList
			{
				new Triplet("System.Web.UI.WebControls", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", string.Empty),
				new Triplet(EditingPageParser.SystemWebUINamespace, EditingPageParser.SystemWebExtensionsAssembly, string.Empty)
			};
			if (registerDirectiveManager != null)
			{
				foreach (object obj in registerDirectiveManager.AllDirectives)
				{
					RegisterDirective registerDirective = (RegisterDirective)obj;
					string text = registerDirective.TagPrefix;
					if (!string.IsNullOrEmpty(text))
					{
						text = text.ToLower(CultureInfo.InvariantCulture);
					}
					if (text.Equals(EditingPageParser.XslTagPrefix, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(504234701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Registration of the xsl tagPrefix found");
						throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe", new object[0]));
					}
					if (text.Equals(EditingPageParser.MsoTagPrefix, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(504234700U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Registration of the mso tagPrefix found");
						throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe", new object[0]));
					}
					if (EditingPageParser.IsTagPrefixWhiteListed(text, ""))
					{
						ULS.SendTraceTag(503849187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Registration of the {0} tagPrefix found", new object[] { text });
						throw new SafeControls.UnsafeControlException(SPResource.GetString("UnsafeControlReasonTypeMarkedUnsafe", new object[0]));
					}
					if (registerDirective.IsUserControl)
					{
						string src = registerDirective.Src;
						string tagName = registerDirective.TagName;
						if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(src) && !string.IsNullOrEmpty(tagName))
						{
							if (!typeNames.ContainsKey(text))
							{
								typeNames[text] = new ArrayList();
							}
							ArrayList arrayList = (ArrayList)typeNames[text];
							arrayList.Add(new Triplet(tagName, string.Empty, src));
						}
					}
					else
					{
						string @namespace = registerDirective.Namespace;
						string assembly = registerDirective.Assembly;
						if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(@namespace) && !string.IsNullOrEmpty(assembly))
						{
							if (!typeNames.ContainsKey(text))
							{
								typeNames[text] = new ArrayList();
							}
							ArrayList arrayList = (ArrayList)typeNames[text];
							arrayList.Add(new Triplet(@namespace, assembly, string.Empty));
						}
					}
				}
			}
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.SharePointTagPrefix, EditingPageParser.SPWebcontrolsNamespace, EditingPageParser.SPAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.SharePointWebControlsTagPrefix, EditingPageParser.SPWebcontrolsNamespace, EditingPageParser.SPAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.PublishingWebControlsTagPrefix, EditingPageParser.PublishingWebControlsNamespace, EditingPageParser.PublishingAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.ApplicationPagesTagPrefix, EditingPageParser.ApplicationPagesNamespace, EditingPageParser.SPAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.SPPortalWebcontrolsTagPrefix, EditingPageParser.SPPortalWebcontrolsNamespace, EditingPageParser.SPPortalAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.WssucTagPrefix, EditingPageParser.SPWebcontrolsNamespace, EditingPageParser.SPAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.WssucwTagPrefix, EditingPageParser.SPWebcontrolsNamespace, EditingPageParser.SPAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.PublishingRibbonTagPrefix, EditingPageParser.PublishingWebControlsNamespace, EditingPageParser.PublishingAssembly);
			EditingPageParser.EnsureNamespaceRegistered(typeNames, EditingPageParser.WebPartPagesTagPrefix, EditingPageParser.WebPartPagesNamespace, EditingPageParser.SPAssembly);
			EditingPageParser.EnsureNamespacesRegisteredFromFarm(typeNames);
		}

		// Token: 0x0600E1FB RID: 57851 RVA: 0x0058FD00 File Offset: 0x0058DF00
		private static void EnsureNamespaceRegistered(Hashtable typeNames, string tagPrefix, string namespaceName, string assemblyName)
		{
			ArrayList arrayList;
			if (!typeNames.ContainsKey(tagPrefix))
			{
				arrayList = new ArrayList();
				typeNames[tagPrefix] = arrayList;
			}
			else
			{
				arrayList = (ArrayList)typeNames[tagPrefix];
			}
			arrayList.Add(new Triplet(namespaceName, assemblyName, string.Empty));
		}

		// Token: 0x0600E1FC RID: 57852 RVA: 0x0058FD48 File Offset: 0x0058DF48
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
				string text6 = captures[i].ToString();
				string text7 = Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlDecode(captures2[i].ToString());
				text7 = ((text7 == null) ? null : text7.Trim());
				if (string.Compare(text6, "tagprefix", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text = text7;
					if (!string.IsNullOrEmpty(text))
					{
						text = text.ToLower(CultureInfo.InvariantCulture);
					}
				}
				else if (string.Compare(text6, "namespace", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text2 = text7;
				}
				else if (string.Compare(text6, "assembly", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text3 = text7;
				}
				else if (string.Compare(text6, "tagname", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text4 = text7;
				}
				else if (string.Compare(text6, "src", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text5 = text7;
				}
			}
			if (string.IsNullOrWhiteSpace(text) || PageParser.ContainsWhiteSpace(text))
			{
				return;
			}
			if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text2))
			{
				if (!typeNames.ContainsKey(text))
				{
					typeNames[text] = new ArrayList();
				}
				ArrayList arrayList = (ArrayList)typeNames[text];
				arrayList.Add(new Triplet(text2, text3, string.Empty));
				return;
			}
			if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5))
			{
				if (!typeNames.ContainsKey(text))
				{
					typeNames[text] = new ArrayList();
				}
				ArrayList arrayList2 = (ArrayList)typeNames[text];
				arrayList2.Add(new Triplet(text4, string.Empty, text5));
			}
		}

		// Token: 0x0600E1FD RID: 57853 RVA: 0x0058FEFC File Offset: 0x0058E0FC
		internal static bool ParseSPDStringInternals(string text)
		{
			int num = 0;
			int num2 = text.LastIndexOf('>');
			bool flag = false;
			for (;;)
			{
				Match match;
				if ((match = EditingPageParser.textRegex.Match(text, num)).Success)
				{
					num = match.Index + match.Length;
				}
				if (num == text.Length)
				{
					return true;
				}
				if ((match = EditingPageParser.directiveRegex.Match(text, num)).Success)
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
							if (!EditingPageParser.s_allowedDirectiveProperty.Contains(text2.ToLowerInvariant()))
							{
								return false;
							}
						}
						goto IL_0172;
					}
					catch (Exception)
					{
						return false;
					}
					goto IL_00E6;
				}
				goto IL_00E6;
				IL_0172:
				if (match == null || !match.Success)
				{
					num++;
				}
				else
				{
					num = match.Index + match.Length;
				}
				if (num == text.Length)
				{
					return true;
				}
				continue;
				IL_00E6:
				if (num2 <= num || !(match = EditingPageParser.tagRegex.Match(text, num)).Success)
				{
					goto IL_0172;
				}
				try
				{
					string text3 = match.Groups["tagname"].Value;
					text3 = text3.Trim().ToLowerInvariant();
					if (text3.Contains("objectdatasource"))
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
					break;
				}
				goto IL_0172;
			}
			ULS.SendTraceTag(595096256U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "SPD markup {0} is not supported.", new object[] { text });
			throw new NotSupportedException("asp:objectdatasource is not supported");
		}

		// Token: 0x0600E1FE RID: 57854 RVA: 0x005900C8 File Offset: 0x0058E2C8
		private static void ParseStringInternal(string text, Hashtable controls, Hashtable typeNames, IList<string> includes, bool blockPropertyTraversal)
		{
			Stack<string> stack = new Stack<string>();
			BitVector32 bitVector = new BitVector32(0);
			int num = 0;
			int num2 = text.LastIndexOf('>');
			for (;;)
			{
				Match match;
				if ((match = EditingPageParser.textRegex.Match(text, num)).Success)
				{
					num = match.Index + match.Length;
				}
				if (num == text.Length)
				{
					break;
				}
				bool flag = false;
				if (!bitVector[2] && (match = EditingPageParser.directiveRegex.Match(text, num)).Success)
				{
					try
					{
						EditingPageParser.HandleDirectiveMatch(match, typeNames);
						goto IL_01B3;
					}
					catch (Exception)
					{
						goto IL_01B3;
					}
					goto IL_007F;
				}
				goto IL_007F;
				IL_01B3:
				if (match == null || !match.Success || flag)
				{
					num++;
				}
				else
				{
					num = match.Index + match.Length;
				}
				if (num == text.Length)
				{
					return;
				}
				continue;
				IL_007F:
				if ((match = EditingPageParser.includeRegex.Match(text, num)).Success)
				{
					try
					{
						Group group = match.Groups["filename"];
						includes.Add(group.Value);
						goto IL_01B3;
					}
					catch (Exception)
					{
						goto IL_01B3;
					}
				}
				if ((match = EditingPageParser.commentRegex.Match(text, num)).Success || (!bitVector[2] && (match = EditingPageParser.aspExprRegex.Match(text, num)).Success) || (!bitVector[2] && (match = EditingPageParser.aspEncodedExprRegex.Match(text, num)).Success) || (!bitVector[2] && (match = EditingPageParser.databindExprRegex.Match(text, num)).Success) || (match = EditingPageParser.aspCodeRegex.Match(text, num)).Success)
				{
					goto IL_01B3;
				}
				if (!bitVector[2] && num2 > num && (match = EditingPageParser.tagRegex.Match(text, num)).Success)
				{
					try
					{
						if (!EditingPageParser.HandleTagMatch(match, controls, blockPropertyTraversal, bitVector, stack))
						{
							flag = true;
						}
						goto IL_01B3;
					}
					catch (Exception)
					{
						goto IL_01B3;
					}
				}
				if ((match = EditingPageParser.endtagRegex.Match(text, num)).Success && !EditingPageParser.HandleEndTagMatch(match, bitVector, stack))
				{
					flag = true;
					goto IL_01B3;
				}
				goto IL_01B3;
			}
		}

		// Token: 0x0600E1FF RID: 57855 RVA: 0x005902E4 File Offset: 0x0058E4E4
		private static bool MaybeTerminateControl(string tagName, Stack<string> tags)
		{
			if (tags == null || tags.Count == 0)
			{
				return true;
			}
			string text = tags.Peek();
			if (string.Compare(text, tagName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				tags.Pop();
				return true;
			}
			return false;
		}

		// Token: 0x0600E200 RID: 57856 RVA: 0x0059031C File Offset: 0x0058E51C
		private static bool HandleEndTagMatch(Match match, BitVector32 flags, Stack<string> tags)
		{
			string value = match.Groups["tagname"].Value;
			if (!flags[2])
			{
				return EditingPageParser.MaybeTerminateControl(value, tags);
			}
			if (string.Compare(value, "script", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			flags[2] = false;
			return true;
		}

		// Token: 0x0600E201 RID: 57857 RVA: 0x0059036C File Offset: 0x0058E56C
		private static bool HandleTagMatch(Match match, Hashtable controls, bool blockPropertyTraversal, BitVector32 flags, Stack<string> tags = null)
		{
			CaptureCollection captures = match.Groups["attrname"].Captures;
			CaptureCollection captures2 = match.Groups["attrval"].Captures;
			bool flag = false;
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			bool flag2 = false;
			bool flag3 = false;
			text = match.Groups["tagname"].Value;
			int num = text.IndexOf(':');
			if (num > 0 && num < text.Length - 1)
			{
				text2 = text.Substring(num + 1);
				text3 = text.Substring(0, num);
				if (!text3.Equals(EditingPageParser.XslTagPrefix, StringComparison.OrdinalIgnoreCase) && !text3.Equals(EditingPageParser.MsoTagPrefix, StringComparison.OrdinalIgnoreCase) && !EditingPageParser.IsTagPrefixWhiteListed(text3, text2))
				{
					flag3 = true;
				}
			}
			for (int i = 0; i < captures.Count; i++)
			{
				string text4 = captures[i].ToString();
				string text5 = captures2[i].ToString();
				if (!flag2 && string.Compare(text4, "runat", StringComparison.OrdinalIgnoreCase) == 0 && !string.IsNullOrEmpty(text5))
				{
					flag2 = true;
				}
				if (blockPropertyTraversal && !flag && !string.IsNullOrEmpty(text5) && (text5.IndexOfAny(EditingPageParser.traversalChars) >= 0 || Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlDecode(text5).IndexOfAny(EditingPageParser.traversalChars) >= 0))
				{
					flag = true;
				}
			}
			bool flag4 = flag2 || flag3;
			flags[1] = flag4;
			if (flag4 || (flag && blockPropertyTraversal))
			{
				if (num > 0 && num < text.Length - 1)
				{
					controls[text] = new Tuple<string, string, bool, bool>(text2, text3, flag2, flag);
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
				else if (!success && tags != null)
				{
					tags.Push(value);
				}
				return true;
			}
			return false;
		}

		// Token: 0x170044F8 RID: 17656
		// (get) Token: 0x0600E202 RID: 57858 RVA: 0x0059056A File Offset: 0x0058E76A
		internal Dictionary<Control, IServerElementDesigner> OrphanedWebPartDesignerData
		{
			get
			{
				if (this._orphanedWebPartDesignerData == null)
				{
					this._orphanedWebPartDesignerData = new Dictionary<Control, IServerElementDesigner>();
				}
				return this._orphanedWebPartDesignerData;
			}
		}

		// Token: 0x0600E203 RID: 57859 RVA: 0x00590585 File Offset: 0x0058E785
		private void InitCommon(Uri pageUri)
		{
			this._currentServerControlsMax = SafeModeSettings.SafeModeDefaults.MaxControls * 2;
			this._isMasterPage = pageUri.AbsoluteUri.EndsWith(".master");
			this._expandableElements = new ArrayList();
		}

		// Token: 0x0600E204 RID: 57860 RVA: 0x005905BA File Offset: 0x0058E7BA
		public EditingPageParser(Uri pageUri, string editableRegionText, SPWeb spWeb)
			: base(pageUri, editableRegionText, spWeb, true)
		{
			this._behavior = SPBehaviorInternal.Version3;
			this.InitCommon(pageUri);
		}

		// Token: 0x0600E205 RID: 57861 RVA: 0x005905F4 File Offset: 0x0058E7F4
		public EditingPageParser(Uri pageUri, string pageText, SPWeb spWeb, SPLimitedWebPartManager limitedManager, SPBehaviorInternal behavior)
			: base(pageUri, pageText, spWeb, behavior == SPBehaviorInternal.Version3)
		{
			if (limitedManager == null)
			{
				throw new ArgumentNullException("manager");
			}
			this._limitedManager = limitedManager;
			this._behavior = behavior;
			this.InitCommon(pageUri);
			this._orphanedParts = new ArrayList(limitedManager.WebParts.Count);
			foreach (object obj in limitedManager.WebParts)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
				this._orphanedParts.Add(webPart);
			}
			if (limitedManager.WebParts.Count - limitedManager.WebPartManager.ClosedWebPartCount > Utility.ConfigSettings.MaxZoneParts * 2)
			{
				string @string = WebPartPageResource.GetString("TooManyWebParts");
				ULSEvent.eventULS5770.Send(limitedManager.WebPartManager.FullUrl.ToString(), @string);
				throw new MaxZonePartsExceededException(@string);
			}
		}

		// Token: 0x170044F9 RID: 17657
		// (get) Token: 0x0600E206 RID: 57862 RVA: 0x0059070C File Offset: 0x0058E90C
		protected override bool IgnoreDuplicateAttributes
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600E207 RID: 57863 RVA: 0x00590710 File Offset: 0x0058E910
		private bool IsTagRegistered(string name)
		{
			if (this._parseComplete)
			{
				if (this.LastRegisteredPrefixPos < this._listPrefixes.Count)
				{
					PageParser.RegisterTagPrefixes(this._listPrefixes, this._documentDesigner, ref this.LastRegisteredPrefixPos);
				}
				if (this.LastUserControlPrefixPos < this._userControlPrefixes.Count)
				{
					PageParser.RegisterTagPrefixes(this._userControlPrefixes, this._documentDesigner, ref this.LastUserControlPrefixPos);
				}
				return this._documentDesigner.IsTagRegistered(name);
			}
			if (this.LastRegisteredPrefixPosParsing < this._listPrefixes.Count)
			{
				PageParser.RegisterTagPrefixes(this._listPrefixes, this._parsingDocumentDesigner, ref this.LastRegisteredPrefixPosParsing);
			}
			if (this.LastUserControlPrefixPosParsing < this._userControlPrefixes.Count)
			{
				PageParser.RegisterTagPrefixes(this._userControlPrefixes, this._parsingDocumentDesigner, ref this.LastUserControlPrefixPosParsing);
			}
			return this._parsingDocumentDesigner.IsTagRegistered(name);
		}

		// Token: 0x0600E208 RID: 57864 RVA: 0x005907E8 File Offset: 0x0058E9E8
		private void UpdateListPrefixesIfNecessary(IServerDocumentDesigner serverDocumentDesigner)
		{
			RegisterDirectiveManager registerDirectiveManager = serverDocumentDesigner.GetRegisterDirectiveManager();
			if (registerDirectiveManager != null)
			{
				foreach (object obj in registerDirectiveManager.PageDirectives)
				{
					RegisterDirective registerDirective = (RegisterDirective)obj;
					if (!registerDirective.IsImplicit && !this._listPrefixes.Contains(registerDirective.TagPrefix))
					{
						this._listPrefixes.Add(registerDirective.TagPrefix, PageParser.CreateRegisterDirectiveSuffix(registerDirective.Namespace, registerDirective.Assembly, registerDirective.TagName, registerDirective.Src, this._pageUri));
					}
				}
				this.LastRegisteredPrefixPos = this._listPrefixes.Count;
			}
		}

		// Token: 0x0600E209 RID: 57865 RVA: 0x005908A8 File Offset: 0x0058EAA8
		public string RenderForEdit()
		{
			IServerDocumentDesigner serverDocumentDesigner = null;
			IServerDocumentDesigner serverDocumentDesigner2 = null;
			string text = null;
			if (this.UseVSAttributeMarkup())
			{
				ServerWebApplication serverWebApplication = new ServerWebApplication(this._spWeb, this._limitedManager, this._pageUri);
				serverDocumentDesigner2 = PageParser.CreateAndInitializeDocumentDesigner(this._pageUri.AbsolutePath, this._spWeb, this._pageUri.AbsolutePath, null, MarkupOption.PropertiesOnly, serverWebApplication);
				serverDocumentDesigner = PageParser.CreateAndInitializeDocumentDesigner(this._pageUri.AbsolutePath, this._spWeb, this._pageUri.AbsolutePath, null, MarkupOption.PreviewAndProperties, serverWebApplication);
				if (SPContext.Current != null)
				{
					SPContext.Current.SetDesignTimeContext(this._spWeb, this._pageUri.OriginalString);
				}
			}
			try
			{
				text = this.RenderForEdit(serverDocumentDesigner2, serverDocumentDesigner, ParseLevel.Outer);
			}
			finally
			{
				if (serverDocumentDesigner2 != null)
				{
					serverDocumentDesigner2.Destroy();
				}
				if (serverDocumentDesigner != null)
				{
					serverDocumentDesigner.Destroy();
				}
			}
			return text;
		}

		// Token: 0x0600E20A RID: 57866 RVA: 0x00590984 File Offset: 0x0058EB84
		public string RenderForEdit(IServerDocumentDesigner parsingDocumentDesigner, IServerDocumentDesigner serverDocumentDesigner, ParseLevel parseLevel)
		{
			if (this.UseVSAttributeMarkup())
			{
				this.UpdateListPrefixesIfNecessary(serverDocumentDesigner);
				this._parsingDocumentDesigner = parsingDocumentDesigner;
				this._documentDesigner = serverDocumentDesigner;
			}
			string text3;
			try
			{
				try
				{
					base.Parse(true);
				}
				catch (SafeControls.UnsafeControlException)
				{
					throw;
				}
				catch
				{
				}
				this._parseComplete = true;
				bool flag = false;
				if (parseLevel == ParseLevel.Outer)
				{
					SPWebPartManager webPartManager = this._limitedManager.WebPartManager;
					foreach (object obj in this._orphanedParts)
					{
						global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
						if (this._stsPrefix == null)
						{
							this._stsPrefix = this.GenerateNextPrefix();
							Type typeFromHandle = typeof(Microsoft.SharePoint.WebPartPages.WebPart);
							this._listPrefixes.Add(this._stsPrefix, new AssemblyNamespace(typeFromHandle.Assembly, typeFromHandle.Namespace));
							this._autoRegDirectives = this._autoRegDirectives.Insert(0, string.Concat(new string[]
							{
								"<%@ Register TagPrefix=\"",
								this._stsPrefix,
								"\" Namespace=\"",
								typeFromHandle.Namespace,
								"\" Assembly=\"",
								typeFromHandle.Assembly.FullName,
								"\" %>\r\n"
							}));
						}
					}
					if (this._lastZoneElement != null && this._orphanedParts.Count > 0)
					{
						this._lastZoneElement.ChildWebParts.AddRange(this._orphanedParts);
						flag = true;
					}
				}
				if (this.UseVSAttributeMarkup())
				{
					if (this.LastRegisteredPrefixPos < this._listPrefixes.Count)
					{
						PageParser.RegisterTagPrefixes(this._listPrefixes, this._documentDesigner, ref this.LastRegisteredPrefixPos);
					}
					try
					{
						foreach (object obj2 in this._expandableElements)
						{
							EditingPageParser.ExpandableElement expandableElement = (EditingPageParser.ExpandableElement)obj2;
							TagParser tagParser = expandableElement.TagParser;
							if (this.IsTagRegistered(tagParser.Name) && ((expandableElement.ChildWebParts == null && (expandableElement.Type == EditingPageParser.ExpandableElementType.VSAttributeSerializable || (expandableElement.Type == EditingPageParser.ExpandableElementType.WebPart && this.VSAttributeSerializable(expandableElement.Control)))) || expandableElement.Type == EditingPageParser.ExpandableElementType.WebPartZone))
							{
								expandableElement.ElementDesigner = this._documentDesigner.CreateElementDesigner(new ServerElementMarkupTag(tagParser), false);
							}
							if (expandableElement.ChildWebParts != null)
							{
								foreach (object obj3 in expandableElement.ChildWebParts)
								{
									global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = (global::System.Web.UI.WebControls.WebParts.WebPart)obj3;
									if (this.VSAttributeSerializable(webPart2))
									{
										if (webPart2 is Microsoft.SharePoint.WebPartPages.WebPart)
										{
											((Microsoft.SharePoint.WebPartPages.WebPart)webPart2)._serializeAll = true;
											TypeDescriptor.AddAttributes(webPart2, new Attribute[]
											{
												new ParseChildrenAttribute(true)
											});
										}
										this.CreateAndRegisterWebPartTag(webPart2.GetType());
										IServerElementDesigner serverElementDesigner = this._documentDesigner.AddControlToZone(webPart2, (string)expandableElement.TagParser.Attributes["ID"], true);
										expandableElement.WebPartDesignerData.Add(webPart2, serverElementDesigner);
									}
								}
							}
						}
						if (this._lastZoneElement == null && this._orphanedParts.Count > 0 && parseLevel == ParseLevel.Outer)
						{
							foreach (object obj4 in this._orphanedParts)
							{
								global::System.Web.UI.WebControls.WebParts.WebPart webPart3 = (global::System.Web.UI.WebControls.WebParts.WebPart)obj4;
								if (this.VSAttributeSerializable(webPart3))
								{
									if (webPart3 is Microsoft.SharePoint.WebPartPages.WebPart)
									{
										((Microsoft.SharePoint.WebPartPages.WebPart)webPart3)._serializeAll = true;
										TypeDescriptor.AddAttributes(webPart3, new Attribute[]
										{
											new ParseChildrenAttribute(true)
										});
									}
									this.CreateAndRegisterWebPartTag(webPart3.GetType());
									IServerElementDesigner serverElementDesigner2 = this._documentDesigner.AddControlToZone(webPart3, "__WebPartPageLibraryZone__", true);
									this.OrphanedWebPartDesignerData.Add(webPart3, serverElementDesigner2);
								}
							}
						}
						this._documentDesigner.OnLoadComplete(true);
					}
					catch
					{
					}
				}
				StringBuilder stringBuilder = new StringBuilder(this._pageText.Length * 2);
				int num = 0;
				foreach (object obj5 in this._expandableElements)
				{
					EditingPageParser.ExpandableElement expandableElement2 = (EditingPageParser.ExpandableElement)obj5;
					TagParser tagParser2 = expandableElement2.TagParser;
					stringBuilder.Append(this._pageText.Substring(num, tagParser2.StartPos - num));
					if (expandableElement2.Type == EditingPageParser.ExpandableElementType.WebPart && !this.VSAttributeSerializable(expandableElement2.Control) && !tagParser2.ContainsAttribute("WebPart"))
					{
						tagParser2.AddAttribute("WebPart", "true");
						if (expandableElement2.ErrorMessage != null)
						{
							tagParser2.ModifyAttribute("__Error", expandableElement2.ErrorMessage);
						}
					}
					if (expandableElement2.Type == EditingPageParser.ExpandableElementType.WebPart && this.VSAttributeSerializable(expandableElement2.Control))
					{
						EditingPageParser.AddAttributesToMarkup(tagParser2, expandableElement2.Control, false, string.Empty, this._spWeb);
					}
					else if (this.IsV2PreviewableType(expandableElement2) && (expandableElement2.Type != EditingPageParser.ExpandableElementType.WebPart || !this.VSAttributeSerializable(expandableElement2.Control)) && !tagParser2.ContainsAttribute("__Preview"))
					{
						expandableElement2.Preview = this.GetControlDesignTimeHtml(expandableElement2.Control);
						tagParser2.AddAttribute("__Preview", expandableElement2.Preview);
					}
					else if (expandableElement2.Type == EditingPageParser.ExpandableElementType.Html && tagParser2.Attributes != null)
					{
						string text = tagParser2.Attributes["dir"] as string;
						if (!string.IsNullOrEmpty(text))
						{
							text = this._documentDesigner.EvaluateExpression(text);
							if (!string.IsNullOrEmpty(text))
							{
								tagParser2.ModifyAttribute("__expr-val-dir", text);
							}
						}
					}
					if (expandableElement2.Type == EditingPageParser.ExpandableElementType.Error)
					{
						tagParser2.ModifyAttribute("__Error", expandableElement2.ErrorMessage);
					}
					if (!this._isMasterPage)
					{
						if (expandableElement2.Type == EditingPageParser.ExpandableElementType.BodyOrForm)
						{
							if (!this._metaTagPosFound)
							{
								stringBuilder.Append("<head>\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />\r\n</head>\r\n");
							}
						}
						else if (parseLevel == ParseLevel.Outer && !flag && this._lastZoneElement == null && this._orphanedParts.Count > 0 && ((!this._attachedToMasterPage && expandableElement2.Type == EditingPageParser.ExpandableElementType.ClosingForm) || (this._attachedToMasterPage && expandableElement2.Type == EditingPageParser.ExpandableElementType.ClosingContent && this._lastClosingContentElem == expandableElement2)))
						{
							this.RenderOrphanedPartsZone(stringBuilder, this._orphanedParts);
							flag = true;
						}
					}
					if (expandableElement2.Type == EditingPageParser.ExpandableElementType.WebPartZone && !this._isMasterPage)
					{
						if (this._firstZoneElement)
						{
							this._firstZoneElement = false;
							if (!this._dynamicConnectionsAlreadyInsertedInsideWebPartManager && this._attachedToMasterPage && this.GetChildConnections().Count > 0)
							{
								this.CreateProxyWebPartManagerWithConnections(stringBuilder);
							}
						}
						this.WriteBeginTag(stringBuilder, expandableElement2, tagParser2);
						foreach (object obj6 in expandableElement2.ChildWebParts)
						{
							global::System.Web.UI.WebControls.WebParts.WebPart webPart4 = (global::System.Web.UI.WebControls.WebParts.WebPart)obj6;
							if (webPart4 is Microsoft.SharePoint.WebPartPages.WebPart)
							{
								Microsoft.SharePoint.WebPartPages.WebPart webPart5 = webPart4 as Microsoft.SharePoint.WebPartPages.WebPart;
								string text2 = expandableElement2.TagParser.Attributes["FrameType"] as string;
								if (webPart5.ChromeType == PartChromeType.Default && text2 != null)
								{
									try
									{
										FrameType frameType = (FrameType)Enum.Parse(typeof(FrameType), text2, false);
										webPart5.SetEffectiveChromeType(Microsoft.SharePoint.WebPartPages.WebPart.ConvertToAspPartChromeType(frameType));
									}
									catch
									{
									}
								}
							}
							this.RenderChildWebPart(stringBuilder, webPart4, expandableElement2);
						}
						num = this.WriteEndTag(stringBuilder, expandableElement2, tagParser2);
					}
					else if (expandableElement2.Type == EditingPageParser.ExpandableElementType.WebPartManager && expandableElement2.ChildConnections != null && expandableElement2.ChildConnections.Count > 0 && this.UseVSAttributeMarkup() && !this._isMasterPage)
					{
						this.WriteBeginTag(stringBuilder, expandableElement2, tagParser2);
						stringBuilder.Append(this.GetConnectionMarkup(expandableElement2));
						num = this.WriteEndTag(stringBuilder, expandableElement2, tagParser2);
					}
					else if (expandableElement2.Type == EditingPageParser.ExpandableElementType.EmbeddedFormField)
					{
						ULS.SendTraceTag(1701984361U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Rendering expandable element for EmbeddedFormField.");
						this.WriteBeginTag(stringBuilder, expandableElement2, tagParser2);
						this.RenderFormFieldContent(stringBuilder, expandableElement2);
						num = this.WriteEndTag(stringBuilder, expandableElement2, tagParser2);
					}
					else
					{
						stringBuilder.Append(tagParser2.TagText);
						if (expandableElement2.Type == EditingPageParser.ExpandableElementType.Head && !this._isMasterPage)
						{
							stringBuilder.Append("\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />");
						}
						else if (expandableElement2.Type == EditingPageParser.ExpandableElementType.HasByteOrderMark)
						{
							this._autoRegDirectivesPos = stringBuilder.Length;
						}
						num = tagParser2.EndPos + 1;
					}
				}
				stringBuilder.Append(this._pageText.Substring(num));
				if (parseLevel == ParseLevel.Outer && !this._isMasterPage)
				{
					if (!flag && this._orphanedParts.Count > 0)
					{
						this.RenderOrphanedPartsZone(stringBuilder, this._orphanedParts);
						flag = true;
					}
					try
					{
						if (this.UseVSAttributeMarkup())
						{
							this.UpdateAutoRegisterDirectivesFromControlSerializerAddedRegisterDirectives();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(959983974U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to get newly added register directives from Document Designer. Exception message : {0}\nException callstack : {1}", new object[] { ex.Message, ex.StackTrace });
					}
					if (this._autoRegDirectives.Length > 0)
					{
						stringBuilder.Insert(this._autoRegDirectivesPos, this._autoRegDirectives, 1);
					}
				}
				text3 = stringBuilder.ToString();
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
				throw new WebPartPageUserException(SPResource.GetString("GetWebPartPageDocumentError", new object[0]));
			}
			return text3;
		}

		// Token: 0x0600E20B RID: 57867 RVA: 0x00591434 File Offset: 0x0058F634
		private void RenderFormFieldContent(StringBuilder output, EditingPageParser.ExpandableElement elem)
		{
			ULS.SendTraceTag(1701984362U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: RenderingFormFieldContent.");
			string text = ControlPersister.PersistInnerProperties(elem.Control, this._documentDesigner.GetDesignerHost());
			ULS.SendTraceTag(1701984363U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Content of formfield - {0}", new object[] { text });
			if (elem.ChildWebParts == null || elem.ChildWebParts.Count == 0)
			{
				ULS.SendTraceTag(1701984364U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: No webparts in form field control.");
				output.Append(text);
				return;
			}
			Dictionary<string, global::System.Web.UI.WebControls.WebParts.WebPart> dictionary = new Dictionary<string, global::System.Web.UI.WebControls.WebParts.WebPart>();
			foreach (object obj in elem.ChildWebParts)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
				dictionary[webPart.ID] = webPart;
				ULS.SendTraceTag(1701984365U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Found child webpart {0} in form field control.", new object[] { webPart.ID });
			}
			text = Regex.Replace(text, "<div\\s+([^\\>]*\\s+)?class=\"ms-rtestate-read ms-rte-wpbox\"", "<div class=\"ms-rtestate-read ms-rte-wpbox\" ");
			int num = 6;
			int i = text.IndexOf("<div class=\"ms-rtestate-read ms-rte-wpbox", StringComparison.OrdinalIgnoreCase);
			int num2 = 0;
			while (i > 0)
			{
				int num3 = text.IndexOf("ms-rtestate-read ", i + "<div class=\"ms-rtestate-read ms-rte-wpbox".Length, StringComparison.OrdinalIgnoreCase);
				if (num3 < 0)
				{
					break;
				}
				num3 += "ms-rtestate-read ".Length;
				if (text.Length - num3 > 36)
				{
					string text2 = text.Substring(num3, 36);
					if (SPUtility.IsGuid(text2))
					{
						string text3 = "g_" + text2.Replace("-", "_");
						ULS.SendTraceTag(1701984366U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Found webpart {0} in wiki content.", new object[] { text3 });
						if (dictionary.ContainsKey(text3))
						{
							int num4 = text.IndexOf("vid_", num3 + 36, StringComparison.OrdinalIgnoreCase);
							if (num4 > 0)
							{
								while (num4 < text.Length && text[num4] != '>')
								{
									num4++;
								}
								if (num4 < text.Length)
								{
									num4++;
								}
								ULS.SendTraceTag(1701984367U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Writing content till beginning of div tag {0}", new object[] { text.Substring(num2, i - num2) });
								output.Append(text.Substring(num2, i - num2));
								global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = dictionary[text3];
								ULS.SendTraceTag(1701984368U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Rendering webpart {0} in wiki content.", new object[] { text3 });
								string text4 = this.RenderZoneWebPartForEdit(webPart2, elem) + "\r\n";
								ULS.SendTraceTag(1701984369U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Rendered version of webpart {0} - {1}", new object[] { text3, text4 });
								output.Append(text4);
								num3 = text.IndexOf("</div>", num4, StringComparison.OrdinalIgnoreCase);
								if (num3 > 0)
								{
									num4 = num3 + num;
									num3 = text.IndexOf("</div>", num4, StringComparison.OrdinalIgnoreCase);
									if (num3 > 0)
									{
										num3 += num;
									}
								}
								if (num3 < 0)
								{
									num3 = num4;
								}
								num2 = num3;
							}
						}
					}
				}
				i = text.IndexOf("<div class=\"ms-rtestate-read ms-rte-wpbox", num3, StringComparison.OrdinalIgnoreCase);
			}
			if (num2 < text.Length)
			{
				ULS.SendTraceTag(1701984370U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "PageParser: Writing content till end {0}", new object[] { text.Substring(num2, text.Length - num2) });
				output.Append(text.Substring(num2, text.Length - num2));
			}
		}

		// Token: 0x0600E20C RID: 57868 RVA: 0x005917EC File Offset: 0x0058F9EC
		private void UpdateAutoRegisterDirectivesFromControlSerializerAddedRegisterDirectives()
		{
			RegisterDirectiveManager registerDirectiveManager = this._documentDesigner.GetRegisterDirectiveManager();
			foreach (object obj in registerDirectiveManager.ControlSerializerAddedRegisterDirectives)
			{
				RegisterDirective registerDirective = (RegisterDirective)obj;
				if (string.Compare(registerDirective.TagPrefix, "asp", true, CultureInfo.InvariantCulture) != 0 && registerDirective.IsCustomControl)
				{
					using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
					{
						registerDirective.GetHtml(stringWriter, false);
						this._autoRegDirectives = this._autoRegDirectives.Insert(0, stringWriter.ToString());
					}
				}
			}
		}

		// Token: 0x0600E20D RID: 57869 RVA: 0x005918B0 File Offset: 0x0058FAB0
		private string GetConnectionMarkup(EditingPageParser.ExpandableElement elem)
		{
			string empty = string.Empty;
			IDesignerHost designerHost = this._documentDesigner.GetDesignerHost();
			if (designerHost == null)
			{
				return empty;
			}
			SPWebPartConnectionCollection spwebPartConnectionCollection = ((elem == null) ? this.GetChildConnections() : elem.ChildConnections);
			SPWebPartsConnectionBuilder spwebPartsConnectionBuilder = new SPWebPartsConnectionBuilder(spwebPartConnectionCollection);
			return ControlPersister.PersistInnerProperties(spwebPartsConnectionBuilder, designerHost);
		}

		// Token: 0x0600E20E RID: 57870 RVA: 0x005918F8 File Offset: 0x0058FAF8
		private void WriteBeginTag(StringBuilder output, EditingPageParser.ExpandableElement elem, TagParser tagParser)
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
				int num = elem.DefaultPropertyChildTag.MatchingTag.StartPos - tagParser.EndPos - 1;
				output.Append(this._pageText.Substring(tagParser.EndPos + 1, num));
				return;
			}
			if (elem.DefaultPropertyChildTagName != null)
			{
				output.Append("<" + elem.DefaultPropertyChildTagName + ">");
			}
		}

		// Token: 0x0600E20F RID: 57871 RVA: 0x00591998 File Offset: 0x0058FB98
		private int WriteEndTag(StringBuilder output, EditingPageParser.ExpandableElement elem, TagParser tagParser)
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

		// Token: 0x0600E210 RID: 57872 RVA: 0x005919F4 File Offset: 0x0058FBF4
		private void RenderChildWebPart(StringBuilder output, global::System.Web.UI.WebControls.WebParts.WebPart part, EditingPageParser.ExpandableElement elem)
		{
			if (part is Microsoft.SharePoint.WebPartPages.ErrorWebPart)
			{
				output.Append(this.RenderZoneErrorWebPart(part as Microsoft.SharePoint.WebPartPages.ErrorWebPart) + "\r\n");
				return;
			}
			output.Append(this.RenderZoneWebPartForEdit(part, elem) + "\r\n");
		}

		// Token: 0x0600E211 RID: 57873 RVA: 0x00591A40 File Offset: 0x0058FC40
		private void CreateProxyWebPartManagerWithConnections(StringBuilder output)
		{
			output.Append("<" + this._stsPrefix + ":SPProxyWebPartManager runat=\"server\" ID=\"__ProxyWebPartManagerForConnections__\">");
			output.Append("<SPWebPartConnections>");
			output.Append(this.GetConnectionMarkup(null));
			output.Append("</SPWebPartConnections>");
			output.Append("</" + this._stsPrefix + ":SPProxyWebPartManager>");
		}

		// Token: 0x0600E212 RID: 57874 RVA: 0x00591AAC File Offset: 0x0058FCAC
		private void RenderOrphanedPartsZone(StringBuilder output, ArrayList orphanedParts)
		{
			output.Append("<" + this._stsPrefix + ":WebPartZone runat=\"server\" ID=\"__WebPartPageLibraryZone__\">");
			output.Append("<ZoneTemplate>");
			foreach (object obj in orphanedParts)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
				this.RenderChildWebPart(output, webPart, null);
			}
			output.Append("</ZoneTemplate>");
			output.Append("</" + this._stsPrefix + ":WebPartZone>");
		}

		// Token: 0x0600E213 RID: 57875 RVA: 0x00591B54 File Offset: 0x0058FD54
		public ArrayList GetAllWebParts()
		{
			if (this.UseVSAttributeMarkup())
			{
				ServerWebApplication serverWebApplication = new ServerWebApplication(this._spWeb);
				this._parsingDocumentDesigner = PageParser.CreateAndInitializeDocumentDesigner(this._pageUri.AbsolutePath, this._spWeb, this._pageUri.AbsolutePath, null, MarkupOption.PreviewAndProperties, serverWebApplication);
			}
			try
			{
				base.Parse(true);
			}
			catch
			{
			}
			ArrayList arrayList = new ArrayList(this._staticWebParts);
			foreach (object obj in this._limitedManager.WebParts)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
				arrayList.Add(webPart);
			}
			return arrayList;
		}

		// Token: 0x0600E214 RID: 57876 RVA: 0x00591C20 File Offset: 0x0058FE20
		private EditingPageParser.ExpandableElementType GetExpandableElementType(Type controlType, TagParser tagParser)
		{
			if (controlType == null)
			{
				return EditingPageParser.ExpandableElementType.NotExpandable;
			}
			if (controlType.Equals(typeof(Microsoft.SharePoint.WebPartPages.ErrorWebPart)) || controlType.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.ErrorWebPart)))
			{
				return EditingPageParser.ExpandableElementType.Error;
			}
			if (controlType.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.WebPart)))
			{
				return EditingPageParser.ExpandableElementType.WebPart;
			}
			if (controlType.Equals(typeof(Microsoft.SharePoint.WebPartPages.WebPartZone)) || controlType.IsSubclassOf(typeof(Microsoft.SharePoint.WebPartPages.WebPartZone)))
			{
				return EditingPageParser.ExpandableElementType.WebPartZone;
			}
			if (controlType.Equals(typeof(SPWebPartManager)) || controlType.Equals(typeof(SPProxyWebPartManager)))
			{
				return EditingPageParser.ExpandableElementType.WebPartManager;
			}
			if (controlType.Equals(typeof(EmbeddedFormField)))
			{
				return EditingPageParser.ExpandableElementType.EmbeddedFormField;
			}
			if (this.UseVSAttributeMarkup() && tagParser != null && this.IsTagRegistered(tagParser.Name))
			{
				return EditingPageParser.ExpandableElementType.VSAttributeSerializable;
			}
			if (typeof(IDesignTimeHtmlProvider).IsAssignableFrom(controlType))
			{
				return EditingPageParser.ExpandableElementType.V2Previewable;
			}
			return EditingPageParser.ExpandableElementType.NotExpandable;
		}

		// Token: 0x0600E215 RID: 57877 RVA: 0x00591D06 File Offset: 0x0058FF06
		private bool IsV2PreviewableType(EditingPageParser.ExpandableElement elem)
		{
			return elem.Type == EditingPageParser.ExpandableElementType.V2Previewable || elem.Type == EditingPageParser.ExpandableElementType.WebPart;
		}

		// Token: 0x0600E216 RID: 57878 RVA: 0x00591D1D File Offset: 0x0058FF1D
		protected override bool OnAspComment()
		{
			return false;
		}

		// Token: 0x0600E217 RID: 57879 RVA: 0x00591D20 File Offset: 0x0058FF20
		protected override bool OnHtmlComment()
		{
			return false;
		}

		// Token: 0x0600E218 RID: 57880 RVA: 0x00591D23 File Offset: 0x0058FF23
		protected override bool OnMasterDirective()
		{
			return false;
		}

		// Token: 0x0600E219 RID: 57881 RVA: 0x00591D26 File Offset: 0x0058FF26
		protected override bool OnPageDirective()
		{
			if (base.CurrentTag.Attributes["MasterPageFile"] != null)
			{
				this._attachedToMasterPage = true;
			}
			return false;
		}

		// Token: 0x0600E21A RID: 57882 RVA: 0x00591D47 File Offset: 0x0058FF47
		protected override bool OnUnknownDirective()
		{
			return false;
		}

		// Token: 0x0600E21B RID: 57883 RVA: 0x00591D4A File Offset: 0x0058FF4A
		protected override bool OnBadDirective()
		{
			return false;
		}

		// Token: 0x0600E21C RID: 57884 RVA: 0x00591D50 File Offset: 0x0058FF50
		protected override bool OnRegisterDirective()
		{
			try
			{
				base.AddRegisterDirective(base.CurrentTag);
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x0600E21D RID: 57885 RVA: 0x00591D80 File Offset: 0x0058FF80
		protected override bool OnScriptTag()
		{
			return false;
		}

		// Token: 0x0600E21E RID: 57886 RVA: 0x00591D84 File Offset: 0x0058FF84
		private EditingPageParser.ExpandableElementType GetExpandableElementType(TagParser tagParser)
		{
			Type type = base.ObtainControlType(tagParser.Name, tagParser.Attributes);
			return this.GetExpandableElementType(type, tagParser);
		}

		// Token: 0x0600E21F RID: 57887 RVA: 0x00591DAE File Offset: 0x0058FFAE
		private bool IsInterestingNonRunAtServerTagNoCheck(TagParser tagParser)
		{
			return tagParser.CompareName("SPWebPartConnections") == 0 || tagParser.CompareName("ZoneTemplate") == 0;
		}

		// Token: 0x0600E220 RID: 57888 RVA: 0x00591DD0 File Offset: 0x0058FFD0
		private bool IsInterestingNonRunAtServerTag(TagParser tagParser)
		{
			if (tagParser.CompareName("SPWebPartConnections") == 0)
			{
				return this.GetExpandableElementType(base.StackTop.tagParser) == EditingPageParser.ExpandableElementType.WebPartManager;
			}
			return tagParser.CompareName("ZoneTemplate") == 0 && this.GetExpandableElementType(base.StackTop.tagParser) == EditingPageParser.ExpandableElementType.WebPartZone;
		}

		// Token: 0x0600E221 RID: 57889 RVA: 0x00591E24 File Offset: 0x00590024
		protected override bool OnBeginTag()
		{
			if (!this._metaTagPosFound && base.CurrentTag.CompareName("head") == 0)
			{
				EditingPageParser.ExpandableElement expandableElement = new EditingPageParser.ExpandableElement(base.CurrentTag, EditingPageParser.ExpandableElementType.Head);
				this._expandableElements.Add(expandableElement);
				this._metaTagPosFound = true;
				return true;
			}
			if (base.StackIsEmpty && (base.CurrentTag.CompareName("body") == 0 || base.CurrentTag.CompareName("form") == 0))
			{
				EditingPageParser.ExpandableElement expandableElement2 = new EditingPageParser.ExpandableElement(base.CurrentTag, EditingPageParser.ExpandableElementType.BodyOrForm);
				this._expandableElements.Add(expandableElement2);
				return true;
			}
			if (base.CurrentTag.CompareName("hasbyteordermark") == 0)
			{
				EditingPageParser.ExpandableElement expandableElement3 = new EditingPageParser.ExpandableElement(base.CurrentTag, EditingPageParser.ExpandableElementType.HasByteOrderMark);
				this._expandableElements.Add(expandableElement3);
				return true;
			}
			if (base.CurrentTag.CompareName("html") == 0)
			{
				EditingPageParser.ExpandableElement expandableElement4 = new EditingPageParser.ExpandableElement(base.CurrentTag, EditingPageParser.ExpandableElementType.Html);
				this._expandableElements.Add(expandableElement4);
				if (base.CurrentTag.ContainsRunAt && !base.CurrentTag.ParseAttributes())
				{
					throw new WebPartPageUserException(SPResource.GetString("BadAspx", new object[0]));
				}
				return true;
			}
			else
			{
				if (!base.StackIsEmpty && this.IsInterestingNonRunAtServerTag(base.CurrentTag))
				{
					this.PushControl(null, base.CurrentTag, false);
					return true;
				}
				bool flag;
				try
				{
					flag = base.OnBeginTag();
				}
				catch (MaxServerControlsExceededException)
				{
					throw;
				}
				catch (Exception ex)
				{
					if (ex is WebPartPageUserException)
					{
						EditingPageParser.ExpandableElement expandableElement5 = new EditingPageParser.ExpandableElement(base.CurrentTag, EditingPageParser.ExpandableElementType.Error);
						expandableElement5.ErrorMessage = ex.Message;
						this._expandableElements.Add(expandableElement5);
					}
					this._serverControlStack.Clear();
					return true;
				}
				return flag;
			}
		}

		// Token: 0x0600E222 RID: 57890 RVA: 0x00591FE0 File Offset: 0x005901E0
		protected override bool OnEndTag()
		{
			if (!this._orphanedPartsZonePosFound && base.CurrentTag.CompareName("form") == 0 && base.StackIsEmpty)
			{
				EditingPageParser.ExpandableElement expandableElement = new EditingPageParser.ExpandableElement(base.CurrentTag, EditingPageParser.ExpandableElementType.ClosingForm);
				this._expandableElements.Add(expandableElement);
				this._orphanedPartsZonePosFound = true;
			}
			else if (this._attachedToMasterPage)
			{
				Type type = base.ObtainControlType(base.CurrentTag.Name, base.CurrentTag.Attributes);
				if (!this._orphanedPartsZonePosFound && type == typeof(Content) && base.StackIsEmpty)
				{
					EditingPageParser.ExpandableElement expandableElement2 = new EditingPageParser.ExpandableElement(base.CurrentTag, EditingPageParser.ExpandableElementType.ClosingContent);
					this._expandableElements.Add(expandableElement2);
					this._lastClosingContentElem = expandableElement2;
					this._orphanedPartsZonePosFound = true;
				}
			}
			return base.OnEndTag();
		}

		// Token: 0x0600E223 RID: 57891 RVA: 0x005920A7 File Offset: 0x005902A7
		protected override bool ShouldProcessCurrentLiteralOnEndTag()
		{
			return !this.IsInterestingNonRunAtServerTagNoCheck(base.CurrentTag);
		}

		// Token: 0x0600E224 RID: 57892 RVA: 0x005920BA File Offset: 0x005902BA
		protected override void OnEndOfFile()
		{
		}

		// Token: 0x0600E225 RID: 57893 RVA: 0x005920BC File Offset: 0x005902BC
		protected override bool OnBeforeCreateInstance(Type t)
		{
			EditingPageParser.ExpandableElementType expandableElementType = this.GetExpandableElementType(t, base.CurrentTag);
			if (expandableElementType == EditingPageParser.ExpandableElementType.WebPartZone || expandableElementType == EditingPageParser.ExpandableElementType.WebPartManager)
			{
				this._serverControlStack.Clear();
				bool flag = !base.CurrentTag.IsEmpty;
				if (flag)
				{
					this.PushControl(null, base.CurrentTag, false);
				}
				else
				{
					this.AddControl(null, base.CurrentTag, false, null);
				}
				return false;
			}
			return expandableElementType != EditingPageParser.ExpandableElementType.NotExpandable;
		}

		// Token: 0x0600E226 RID: 57894 RVA: 0x00592124 File Offset: 0x00590324
		protected override void AddControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup, TagParser childTag)
		{
			if (!base.StackIsEmpty)
			{
				try
				{
					if (beginTag != null && this.IsInterestingNonRunAtServerTag(beginTag))
					{
						base.StackTop.DefaultPropertyChildTag = beginTag;
					}
					else if (!useAspNetToParseMarkup && !base.StackTop.useAspNetToParseMarkup)
					{
						base.AddControl(control, beginTag, useAspNetToParseMarkup, childTag);
					}
				}
				catch (Exception ex)
				{
					if (!base.StackIsEmpty && base.StackTop.control is global::System.Web.UI.WebControls.WebParts.WebPart)
					{
						base.StackTop.control = new Microsoft.SharePoint.WebPartPages.ErrorWebPart((this._limitedManager != null) ? this._limitedManager.WebPartManager : null, null, ex, true);
					}
					this._serverControlStack.Clear();
				}
				return;
			}
			if (control == null)
			{
				EditingPageParser.ExpandableElementType expandableElementType = this.GetExpandableElementType(beginTag);
				if (expandableElementType == EditingPageParser.ExpandableElementType.WebPartZone)
				{
					EditingPageParser.ExpandableElement expandableElement = new EditingPageParser.ExpandableElement(beginTag, EditingPageParser.ExpandableElementType.WebPartZone);
					expandableElement.DefaultPropertyChildTagName = "ZoneTemplate";
					expandableElement.ChildWebParts = this.GetZoneWebParts((string)beginTag.Attributes["ID"]);
					this._expandableElements.Add(expandableElement);
					this._lastZoneElement = expandableElement;
					return;
				}
				if (expandableElementType == EditingPageParser.ExpandableElementType.WebPartManager)
				{
					EditingPageParser.ExpandableElement expandableElement = new EditingPageParser.ExpandableElement(beginTag, EditingPageParser.ExpandableElementType.WebPartManager, childTag);
					expandableElement.DefaultPropertyChildTagName = "SPWebPartConnections";
					if (!this._dynamicConnectionsAlreadyInsertedInsideWebPartManager)
					{
						expandableElement.ChildConnections = this.GetChildConnections();
						this._dynamicConnectionsAlreadyInsertedInsideWebPartManager = true;
					}
					this._expandableElements.Add(expandableElement);
				}
				return;
			}
			else
			{
				if (useAspNetToParseMarkup)
				{
					if (this.UseVSAttributeMarkup())
					{
						control = base.ParseVSAttributeMarkupAsControl(beginTag, (this._limitedManager != null) ? this._limitedManager.WebPartManager : null);
					}
					else
					{
						control = new LiteralControl(base.GetVSMarkup(beginTag));
					}
				}
				EditingPageParser.ExpandableElementType expandableElementType = this.GetExpandableElementType(control.GetType(), beginTag);
				if (expandableElementType == EditingPageParser.ExpandableElementType.NotExpandable)
				{
					return;
				}
				EditingPageParser.ExpandableElement expandableElement = new EditingPageParser.ExpandableElement(beginTag, control, expandableElementType);
				if (control is Microsoft.SharePoint.WebPartPages.ErrorWebPart)
				{
					expandableElement.ErrorMessage = ((Microsoft.SharePoint.WebPartPages.ErrorWebPart)control).ErrorMessage;
				}
				if (expandableElementType == EditingPageParser.ExpandableElementType.EmbeddedFormField && beginTag != null && (string)beginTag.Attributes["id"] == "WikiField")
				{
					ULS.SendTraceTag(1701984371U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Fetching Webparts from Wiki Zone for EmbeddedFormField element");
					expandableElement.ChildWebParts = this.GetZoneWebParts("wpz");
				}
				this._expandableElements.Add(expandableElement);
				if (control is global::System.Web.UI.WebControls.WebParts.WebPart)
				{
					base.AddWebPartToList(control, beginTag, this._staticWebParts);
				}
				return;
			}
		}

		// Token: 0x0600E227 RID: 57895 RVA: 0x00592358 File Offset: 0x00590558
		private string GetControlDesignTimeHtml(Control control)
		{
			string text2;
			try
			{
				Microsoft.SharePoint.WebPartPages.WebPart webPart = control as Microsoft.SharePoint.WebPartPages.WebPart;
				string text;
				if (webPart != null)
				{
					text = webPart.GetFullDesignTimeHtml();
				}
				else
				{
					IDesignTimeHtmlProvider designTimeHtmlProvider = control as IDesignTimeHtmlProvider;
					text = designTimeHtmlProvider.GetDesignTimeHtml();
				}
				text2 = text;
			}
			catch
			{
				text2 = WebPartPageResource.GetString("DefWebPartDesignTimeHtml");
			}
			return text2;
		}

		// Token: 0x0600E228 RID: 57896 RVA: 0x005923AC File Offset: 0x005905AC
		private string RenderZoneErrorWebPart(Microsoft.SharePoint.WebPartPages.ErrorWebPart errorPart)
		{
			string text = null;
			string controlDesignTimeHtml = this.GetControlDesignTimeHtml(errorPart);
			text = errorPart.DesignText;
			if (text != null)
			{
				try
				{
					if (errorPart.RepresentedWebPartType != null)
					{
						string text2 = this.CreateAndRegisterWebPartTag(errorPart.RepresentedWebPartType);
						text = string.Concat(new string[] { "<", text2, " runat=\"server\">", text, "\r\n</", text2, ">" });
					}
					int num = text.IndexOf('<');
					if (num >= 0)
					{
						TagParser tagParser = new TagParser(text, num, this.IgnoreDuplicateAttributes);
						if (tagParser.ParseName())
						{
							tagParser.ModifyAttribute("__WebPartId", "{" + errorPart.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) + "}");
							if (tagParser.ContainsAttribute("__MarkupType") && string.Compare((string)tagParser.Attributes["__MarkupType"], "vsattributemarkup", true, CultureInfo.InvariantCulture) == 0)
							{
								tagParser.ModifyAttribute("__designer:Preview", controlDesignTimeHtml);
								tagParser.ModifyAttribute("__designer:Error", errorPart.ErrorMessage);
							}
							else
							{
								if (this._behavior == SPBehaviorInternal.Version3)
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

		// Token: 0x0600E229 RID: 57897 RVA: 0x00592580 File Offset: 0x00590780
		internal static void AddAttributesToMarkup(TagParser tagParser, Control control, bool bAddWebPartId, string webPartId, SPWeb web)
		{
			tagParser.ModifyAttribute("__MarkupType", "vsattributemarkup");
			if (bAddWebPartId)
			{
				tagParser.ModifyAttribute("__WebPartId", webPartId);
			}
			DataFormWebPart dataFormWebPart = control as DataFormWebPart;
			if (dataFormWebPart != null && dataFormWebPart.AllowXSLTEditing)
			{
				tagParser.ModifyAttribute("__AllowXSLTEditing", "true");
				XsltListViewWebPart xsltListViewWebPart = dataFormWebPart as XsltListViewWebPart;
				if (xsltListViewWebPart != null && web != null)
				{
					try
					{
						xsltListViewWebPart.expandForClient = true;
						xsltListViewWebPart._dataSource = null;
						xsltListViewWebPart.SingleDataSource.GetXPathNavigator();
						xsltListViewWebPart.ExpandXmlDefinition();
						XmlDocument xmldom = xsltListViewWebPart.SingleDataSource.GetXMLDom(ResultContentType.Both, xsltListViewWebPart.SPList);
						XmlNode listViewXmlDom = xsltListViewWebPart.ListViewXmlDom;
						XmlElement xmlElement = xmldom.ImportNode(listViewXmlDom, true) as XmlElement;
						xmlElement.SetAttribute("UIVersion", web.UIVersion.ToString(CultureInfo.InvariantCulture));
						xmldom.FirstChild.InsertBefore(xmlElement, xmldom.FirstChild.LastChild);
						XmlElement xmlElement2 = xmldom.CreateElement("ParamBindings");
						XmlText xmlText = xmldom.CreateTextNode(xsltListViewWebPart.ParameterBindings);
						xmlElement2.AppendChild(xmlText);
						xmldom.FirstChild.InsertBefore(xmlElement2, xmldom.FirstChild.LastChild);
						tagParser.ModifyAttribute("__designer:ExpandedXmlDef", xmldom.OuterXml);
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
						ULS.SendTraceTag(1681011815U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error while getting the webpart view and list data: " + ex.ToString() });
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
			global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = control as global::System.Web.UI.WebControls.WebParts.WebPart;
			if (webPart2 != null && webPart == null)
			{
				tagParser.ModifyAttribute("__designer:IsClosed", webPart2.IsClosed ? "true" : "false");
			}
		}

		// Token: 0x0600E22A RID: 57898 RVA: 0x0059280C File Offset: 0x00590A0C
		internal static string GetMarkupAfterTag(string fullMarkup, TagParser tagParser)
		{
			return fullMarkup.Substring(tagParser.EndPos + 1, fullMarkup.Length - tagParser.EndPos - 1);
		}

		// Token: 0x0600E22B RID: 57899 RVA: 0x0059282C File Offset: 0x00590A2C
		private string RenderZoneWebPartForEdit(global::System.Web.UI.WebControls.WebParts.WebPart webPart, EditingPageParser.ExpandableElement elem)
		{
			if (this.VSAttributeSerializable(webPart))
			{
				IServerElementDesigner serverElementDesigner = ((elem != null) ? elem.WebPartDesignerData[webPart] : this.OrphanedWebPartDesignerData[webPart]);
				string outerHtml = serverElementDesigner.Markup.OuterHtml;
				TagParser tagParser = new TagParser(outerHtml, 0);
				string markupAfterTag = EditingPageParser.GetMarkupAfterTag(outerHtml, tagParser);
				EditingPageParser.AddAttributesToMarkup(tagParser, webPart, true, this.GetWebPartIDAttributeValue(webPart), this._spWeb);
				return tagParser.TagText + markupAfterTag;
			}
			StringBuilder stringBuilder = new StringBuilder();
			Type type = webPart.GetType();
			if (SPWebPartManager.GetEffectiveWebPartType(type, SerializationTarget.Designer, this._behavior == SPBehaviorInternal.Version2) == EffectiveWebPartType.AspNet)
			{
				string @string = SPResource.GetString("AspWebPartOnPageRequiresCallingNewWebMethod", new object[0]);
				throw new IncorrectWebMethodException(@string);
			}
			Microsoft.SharePoint.WebPartPages.WebPart webPart2 = webPart as Microsoft.SharePoint.WebPartPages.WebPart;
			string controlDesignTimeHtml = this.GetControlDesignTimeHtml(webPart2);
			string text = this.CreateAndRegisterWebPartTag(type);
			string text2 = webPart2.WriteXml();
			int num = text2.IndexOf("?>");
			text2 = text2.Substring(num + 2);
			stringBuilder.Append("\r\n<" + text + " runat=\"server\" ");
			if (this._behavior == SPBehaviorInternal.Version3)
			{
				stringBuilder.Append("__MarkupType=\"xmlmarkup\" ");
			}
			stringBuilder.Append("WebPart=\"true\" ");
			stringBuilder.Append("__WebPartId=\"" + this.GetWebPartIDAttributeValue(webPart) + "\" ");
			stringBuilder.Append("__Preview=\"" + Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(controlDesignTimeHtml) + "\" ");
			if (webPart2 is DataFormWebPart)
			{
				stringBuilder.Append("__AllowXSLTEditing=\"true\" ");
			}
			stringBuilder.Append(string.Concat(new string[] { ">", text2, "\r\n</", text, ">" }));
			return stringBuilder.ToString();
		}

		// Token: 0x0600E22C RID: 57900 RVA: 0x005929F0 File Offset: 0x00590BF0
		private string GetWebPartIDAttributeValue(global::System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			string text = WSSProps.GetStorageKeyAsString(webPart, this._limitedManager.WebPartManager.AttachedProperties);
			if (text == null)
			{
				text = string.Empty;
			}
			return "{" + text.ToUpperInvariant() + "}";
		}

		// Token: 0x0600E22D RID: 57901 RVA: 0x00592A34 File Offset: 0x00590C34
		private string CreateAndRegisterWebPartTag(Type type)
		{
			ArrayList arrayList = new ArrayList(this._listPrefixes.Values);
			ArrayList arrayList2 = new ArrayList(this._listPrefixes.Keys);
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
				string text2 = this.GenerateNextPrefix();
				AssemblyNamespace assemblyNamespace2 = new AssemblyNamespace(type.Assembly, type.Namespace);
				this._listPrefixes.Add(text2, assemblyNamespace2);
				if (this.UseVSAttributeMarkup() && this.LastRegisteredPrefixPos < this._listPrefixes.Count)
				{
					PageParser.RegisterTagPrefixes(this._listPrefixes, this._documentDesigner, ref this.LastRegisteredPrefixPos);
				}
				text = text2 + ":" + type.Name;
				this._autoRegDirectives = this._autoRegDirectives.Insert(0, string.Concat(new string[]
				{
					"<%@ Register TagPrefix=\"",
					text2,
					"\" Namespace=\"",
					assemblyNamespace2.Namespace,
					"\" Assembly=\"",
					assemblyNamespace2.Assembly.FullName,
					"\"%>\r\n"
				}));
			}
			return text;
		}

		// Token: 0x0600E22E RID: 57902 RVA: 0x00592BBC File Offset: 0x00590DBC
		private string GenerateNextPrefix()
		{
			string text;
			do
			{
				text = "WpNs" + this._nextPrefix++;
			}
			while (this._listPrefixes.Contains(text));
			return text;
		}

		// Token: 0x0600E22F RID: 57903 RVA: 0x00592BFC File Offset: 0x00590DFC
		private ArrayList GetZoneWebParts(string zoneID)
		{
			ULS.SendTraceTag(1701984372U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: GetZoneWebParts for Zone {0}", new object[] { zoneID });
			ArrayList arrayList = new ArrayList();
			int i = this._orphanedParts.Count;
			while (i > 0)
			{
				i--;
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = this._orphanedParts[i] as global::System.Web.UI.WebControls.WebParts.WebPart;
				if (Microsoft.SharePoint.WebPartPages.WebPartZone.CompareZoneIDs(zoneID, this._limitedManager.WebPartManager.GetZoneID(webPart)) == 0)
				{
					this._orphanedParts.Remove(webPart);
					arrayList.Add(webPart);
					ULS.SendTraceTag(1701984373U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "PageParser: Added webpart {0} for Zone {1}", new object[] { webPart.ID, zoneID });
				}
			}
			arrayList.Sort(new SPWebPartManager.WebPartOrderComparer());
			return arrayList;
		}

		// Token: 0x0600E230 RID: 57904 RVA: 0x00592CC4 File Offset: 0x00590EC4
		private SPWebPartConnectionCollection GetChildConnections()
		{
			return this._limitedManager.SPWebPartConnections;
		}

		// Token: 0x0600E231 RID: 57905 RVA: 0x00592CDE File Offset: 0x00590EDE
		private bool UseVSAttributeMarkup()
		{
			return this._behavior == SPBehaviorInternal.Version3;
		}

		// Token: 0x0600E232 RID: 57906 RVA: 0x00592CEC File Offset: 0x00590EEC
		private bool VSAttributeSerializable(Control control)
		{
			if (this._behavior == SPBehaviorInternal.Version2)
			{
				return false;
			}
			global::System.Web.UI.WebControls.WebParts.WebPart webPart = control as global::System.Web.UI.WebControls.WebParts.WebPart;
			return webPart == null || SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) == EffectiveWebPartType.AspNet;
		}

		// Token: 0x04008E0E RID: 36366
		private const int isServerTag = 1;

		// Token: 0x04008E0F RID: 36367
		private const int inScriptTag = 2;

		// Token: 0x04008E10 RID: 36368
		private const string MetaTag = "\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />";

		// Token: 0x04008E11 RID: 36369
		private const string MetaTagPlusHead = "<head>\r\n<meta name=\"WebPartPageExpansion\" content=\"full\" />\r\n</head>\r\n";

		// Token: 0x04008E12 RID: 36370
		public const string IsWebPartAttribute = "WebPart";

		// Token: 0x04008E13 RID: 36371
		public const string StorageKeyAttribute = "__WebPartId";

		// Token: 0x04008E14 RID: 36372
		public const string ID = "ID";

		// Token: 0x04008E15 RID: 36373
		public const string ExpandedXmlAttribute = "__designer:ExpandedXmlDef";

		// Token: 0x04008E16 RID: 36374
		public const string DesignerAttribute = "__AllowXSLTEditing";

		// Token: 0x04008E17 RID: 36375
		public const string PreviewAttribute = "__Preview";

		// Token: 0x04008E18 RID: 36376
		public const string PreviewDir = "__expr-val-dir";

		// Token: 0x04008E19 RID: 36377
		public const string ErrorAttribute = "__Error";

		// Token: 0x04008E1A RID: 36378
		public const string VSDesignerPreviewAttribute = "__designer:Preview";

		// Token: 0x04008E1B RID: 36379
		public const string VSDesignerErrorAttribute = "__designer:Error";

		// Token: 0x04008E1C RID: 36380
		public const string VSDesignerIsClosedAttributge = "__designer:IsClosed";

		// Token: 0x04008E1D RID: 36381
		public const string MarkupTypeAttribute = "__MarkupType";

		// Token: 0x04008E1E RID: 36382
		public const string HeightAttribute = "Height";

		// Token: 0x04008E1F RID: 36383
		public const string WidthAttribute = "Width";

		// Token: 0x04008E20 RID: 36384
		public const string XMLMarkup = "xmlmarkup";

		// Token: 0x04008E21 RID: 36385
		public const string VSAttributeMarkup = "vsattributemarkup";

		// Token: 0x04008E22 RID: 36386
		public const string ZoneTemplateTag = "ZoneTemplate";

		// Token: 0x04008E23 RID: 36387
		public const string SPWebPartConnectionsTag = "SPWebPartConnections";

		// Token: 0x04008E24 RID: 36388
		public const string OrphanedPartsZoneId = "__WebPartPageLibraryZone__";

		// Token: 0x04008E25 RID: 36389
		public const string InsertedProxyWebPartManagerId = "__ProxyWebPartManagerForConnections__";

		// Token: 0x04008E26 RID: 36390
		private static readonly Regex AssemblyRegex = new Regex("^[a-zA-Z_][a-zA-Z0-9_.\\s,-=]*$", RegexOptions.Compiled);

		// Token: 0x04008E27 RID: 36391
		private static readonly Regex NamespaceRegex = new Regex("^[a-zA-Z_][a-zA-Z0-9_]*(\\.[a-zA-Z_][a-zA-Z0-9_]*)*$", RegexOptions.Compiled);

		// Token: 0x04008E28 RID: 36392
		private static readonly string XslTagPrefix = "xsl";

		// Token: 0x04008E29 RID: 36393
		private static readonly string MsoTagPrefix = "mso";

		// Token: 0x04008E2A RID: 36394
		private static readonly string SoapTagPrefix = "soap";

		// Token: 0x04008E2B RID: 36395
		private static readonly string SharePointTagPrefix = "sharepoint";

		// Token: 0x04008E2C RID: 36396
		private static readonly string WssucTagPrefix = "wssuc";

		// Token: 0x04008E2D RID: 36397
		private static readonly string WssucwTagPrefix = "wssucw";

		// Token: 0x04008E2E RID: 36398
		private static readonly string SPWebcontrolsNamespace = "Microsoft.SharePoint.WebControls";

		// Token: 0x04008E2F RID: 36399
		private static readonly string SPAssembly = "Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x04008E30 RID: 36400
		private static readonly string SharePointWebControlsTagPrefix = "sharepointwebcontrols";

		// Token: 0x04008E31 RID: 36401
		private static readonly string PublishingWebControlsTagPrefix = "publishingwebcontrols";

		// Token: 0x04008E32 RID: 36402
		private static readonly string PublishingRibbonTagPrefix = "publishingribbon";

		// Token: 0x04008E33 RID: 36403
		private static readonly string PublishingWebControlsNamespace = "Microsoft.SharePoint.Publishing.WebControls";

		// Token: 0x04008E34 RID: 36404
		private static readonly string PublishingAssembly = "Microsoft.SharePoint.Publishing, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x04008E35 RID: 36405
		private static readonly string ApplicationPagesTagPrefix = "applicationpages";

		// Token: 0x04008E36 RID: 36406
		private static readonly string ApplicationPagesNamespace = "Microsoft.SharePoint.ApplicationPages.WebControls";

		// Token: 0x04008E37 RID: 36407
		private static readonly string SPPortalWebcontrolsTagPrefix = "spswc";

		// Token: 0x04008E38 RID: 36408
		private static readonly string SPPortalWebcontrolsNamespace = "Microsoft.SharePoint.Portal.WebControls";

		// Token: 0x04008E39 RID: 36409
		private static readonly string SPPortalAssembly = "Microsoft.SharePoint.Portal, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x04008E3A RID: 36410
		private static readonly string WebPartPagesTagPrefix = "webpartpages";

		// Token: 0x04008E3B RID: 36411
		private static readonly string WebPartPagesNamespace = "Microsoft.SharePoint.WebPartPages";

		// Token: 0x04008E3C RID: 36412
		private static readonly string SystemWebUINamespace = "System.Web.UI";

		// Token: 0x04008E3D RID: 36413
		private static readonly string SystemWebExtensionsAssembly = "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x04008E3E RID: 36414
		private static readonly string RegisterTagPrefixPropertyKey = "RegisterTagPrefixJson";

		// Token: 0x04008E3F RID: 36415
		private static readonly ISet<string> AllowedTagPrefixesWhichAreNotWebControls = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			EditingPageParser.XslTagPrefix,
			EditingPageParser.MsoTagPrefix,
			EditingPageParser.SoapTagPrefix
		};

		// Token: 0x04008E40 RID: 36416
		private static readonly Lazy<IReadOnlyList<TagPrefixRegistration>> _farmTagPrefixes = new Lazy<IReadOnlyList<TagPrefixRegistration>>(new Func<IReadOnlyList<TagPrefixRegistration>>(EditingPageParser.LoadFromFarm));

		// Token: 0x04008E41 RID: 36417
		private static readonly IReadOnlyList<TagPrefixRegistration> EmptyTagPrefixList = new TagPrefixRegistration[0];

		// Token: 0x04008E42 RID: 36418
		internal static readonly Regex tagRegex = new TagRegex();

		// Token: 0x04008E43 RID: 36419
		internal static readonly Regex directiveRegex = new DirectiveRegex();

		// Token: 0x04008E44 RID: 36420
		internal static readonly Regex endtagRegex = new EndTagRegex();

		// Token: 0x04008E45 RID: 36421
		internal static readonly Regex aspCodeRegex = new AspCodeRegex();

		// Token: 0x04008E46 RID: 36422
		internal static readonly Regex aspExprRegex = new AspExprRegex();

		// Token: 0x04008E47 RID: 36423
		internal static readonly Regex aspEncodedExprRegex = new AspEncodedExprRegex();

		// Token: 0x04008E48 RID: 36424
		internal static readonly Regex databindExprRegex = new DatabindExprRegex();

		// Token: 0x04008E49 RID: 36425
		internal static readonly Regex commentRegex = new CommentRegex();

		// Token: 0x04008E4A RID: 36426
		internal static readonly Regex includeRegex = new IncludeRegex();

		// Token: 0x04008E4B RID: 36427
		internal static readonly Regex textRegex = new TextRegex();

		// Token: 0x04008E4C RID: 36428
		private static readonly HashSet<string> s_allowedDirectiveProperty = new HashSet<string> { "tagprefix", "namespace", "assembly" };

		// Token: 0x04008E4D RID: 36429
		private static char[] traversalChars = new char[] { '.' };

		// Token: 0x04008E4E RID: 36430
		private SPLimitedWebPartManager _limitedManager;

		// Token: 0x04008E4F RID: 36431
		private ArrayList _expandableElements;

		// Token: 0x04008E50 RID: 36432
		private ArrayList _staticWebParts = new ArrayList();

		// Token: 0x04008E51 RID: 36433
		private ArrayList _orphanedParts;

		// Token: 0x04008E52 RID: 36434
		private string _autoRegDirectives = string.Empty;

		// Token: 0x04008E53 RID: 36435
		private int _autoRegDirectivesPos;

		// Token: 0x04008E54 RID: 36436
		private bool _metaTagPosFound;

		// Token: 0x04008E55 RID: 36437
		private bool _orphanedPartsZonePosFound;

		// Token: 0x04008E56 RID: 36438
		private int _nextPrefix;

		// Token: 0x04008E57 RID: 36439
		private EditingPageParser.ExpandableElement _lastZoneElement;

		// Token: 0x04008E58 RID: 36440
		private bool _firstZoneElement = true;

		// Token: 0x04008E59 RID: 36441
		private bool _dynamicConnectionsAlreadyInsertedInsideWebPartManager;

		// Token: 0x04008E5A RID: 36442
		private EditingPageParser.ExpandableElement _lastClosingContentElem;

		// Token: 0x04008E5B RID: 36443
		private IServerDocumentDesigner _documentDesigner;

		// Token: 0x04008E5C RID: 36444
		private SPBehaviorInternal _behavior;

		// Token: 0x04008E5D RID: 36445
		private bool _parseComplete;

		// Token: 0x04008E5E RID: 36446
		private int LastRegisteredPrefixPos;

		// Token: 0x04008E5F RID: 36447
		private int LastUserControlPrefixPos;

		// Token: 0x04008E60 RID: 36448
		private Dictionary<Control, IServerElementDesigner> _orphanedWebPartDesignerData;

		// Token: 0x04008E61 RID: 36449
		private bool _attachedToMasterPage;

		// Token: 0x04008E62 RID: 36450
		private bool _isMasterPage;

		// Token: 0x020015A6 RID: 5542
		internal enum ExpandableElementType
		{
			// Token: 0x04008E64 RID: 36452
			NotExpandable,
			// Token: 0x04008E65 RID: 36453
			Head,
			// Token: 0x04008E66 RID: 36454
			Html,
			// Token: 0x04008E67 RID: 36455
			BodyOrForm,
			// Token: 0x04008E68 RID: 36456
			ClosingContent,
			// Token: 0x04008E69 RID: 36457
			ClosingForm,
			// Token: 0x04008E6A RID: 36458
			WebPart,
			// Token: 0x04008E6B RID: 36459
			WebPartZone,
			// Token: 0x04008E6C RID: 36460
			WebPartManager,
			// Token: 0x04008E6D RID: 36461
			V2Previewable,
			// Token: 0x04008E6E RID: 36462
			Error,
			// Token: 0x04008E6F RID: 36463
			VSAttributeSerializable,
			// Token: 0x04008E70 RID: 36464
			HasByteOrderMark,
			// Token: 0x04008E71 RID: 36465
			EmbeddedFormField
		}

		// Token: 0x020015A7 RID: 5543
		internal class ExpandableElement
		{
			// Token: 0x170044FA RID: 17658
			// (get) Token: 0x0600E234 RID: 57908 RVA: 0x00592F2F File Offset: 0x0059112F
			public Dictionary<Control, IServerElementDesigner> WebPartDesignerData
			{
				get
				{
					if (this._webPartDesignerData == null)
					{
						this._webPartDesignerData = new Dictionary<Control, IServerElementDesigner>();
					}
					return this._webPartDesignerData;
				}
			}

			// Token: 0x0600E235 RID: 57909 RVA: 0x00592F4A File Offset: 0x0059114A
			public ExpandableElement(TagParser _tagParser, Control _control, EditingPageParser.ExpandableElementType _type, TagParser _childTag)
			{
				this.TagParser = _tagParser;
				this.Control = _control;
				this.Type = _type;
				this.DefaultPropertyChildTag = _childTag;
			}

			// Token: 0x0600E236 RID: 57910 RVA: 0x00592F6F File Offset: 0x0059116F
			public ExpandableElement(TagParser _tagParser, EditingPageParser.ExpandableElementType _type)
				: this(_tagParser, null, _type, null)
			{
			}

			// Token: 0x0600E237 RID: 57911 RVA: 0x00592F7B File Offset: 0x0059117B
			public ExpandableElement(TagParser _tagParser, Control _control, EditingPageParser.ExpandableElementType _type)
				: this(_tagParser, _control, _type, null)
			{
			}

			// Token: 0x0600E238 RID: 57912 RVA: 0x00592F87 File Offset: 0x00591187
			public ExpandableElement(TagParser _tagParser, EditingPageParser.ExpandableElementType _type, TagParser _childTag)
				: this(_tagParser, null, _type, _childTag)
			{
			}

			// Token: 0x04008E72 RID: 36466
			public TagParser TagParser;

			// Token: 0x04008E73 RID: 36467
			public EditingPageParser.ExpandableElementType Type;

			// Token: 0x04008E74 RID: 36468
			public string Preview;

			// Token: 0x04008E75 RID: 36469
			public string ErrorMessage;

			// Token: 0x04008E76 RID: 36470
			public Control Control;

			// Token: 0x04008E77 RID: 36471
			public ArrayList ChildWebParts;

			// Token: 0x04008E78 RID: 36472
			public SPWebPartConnectionCollection ChildConnections;

			// Token: 0x04008E79 RID: 36473
			public TagParser DefaultPropertyChildTag;

			// Token: 0x04008E7A RID: 36474
			public string DefaultPropertyChildTagName;

			// Token: 0x04008E7B RID: 36475
			private Dictionary<Control, IServerElementDesigner> _webPartDesignerData;

			// Token: 0x04008E7C RID: 36476
			public IServerElementDesigner ElementDesigner;
		}
	}
}
