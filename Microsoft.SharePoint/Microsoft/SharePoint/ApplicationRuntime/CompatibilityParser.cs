using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F94 RID: 3988
	internal class CompatibilityParser : PageParser
	{
		// Token: 0x0600A296 RID: 41622 RVA: 0x0041C714 File Offset: 0x0041A914
		public CompatibilityParser(string publicKeyToken, bool ghostedPage, string pageText)
			: base(null, pageText, null)
		{
			this._publicKeyToken = publicKeyToken;
			this._WSS12AssemblyNameString = "Microsoft.SharePoint, Version=12.0.0.0, Culture=neutral, PublicKeyToken=" + this._publicKeyToken;
			this._WSS12WebPartPageTypeAssemblyQualifiedName = "Microsoft.SharePoint.WebPartPages.WebPartPage, " + this._WSS12AssemblyNameString;
			this._ghostedPage = ghostedPage;
		}

		// Token: 0x17003192 RID: 12690
		// (get) Token: 0x0600A297 RID: 41623 RVA: 0x0041C770 File Offset: 0x0041A970
		protected override bool IgnoreDuplicateAttributes
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003193 RID: 12691
		// (get) Token: 0x0600A298 RID: 41624 RVA: 0x0041C773 File Offset: 0x0041A973
		protected override bool ContinueParsing
		{
			get
			{
				return this._abortRecord == null;
			}
		}

		// Token: 0x0600A299 RID: 41625 RVA: 0x0041C780 File Offset: 0x0041A980
		public virtual bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList)
		{
			string text;
			return this.RenderForCompat(out updatedContent, out renamedWebPartZoneIdArrayList, out text, false, false);
		}

		// Token: 0x0600A29A RID: 41626 RVA: 0x0041C79C File Offset: 0x0041A99C
		public virtual bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList, out string updateInfo, bool showServerSideMarkup, bool showDiff)
		{
			bool flag = false;
			updatedContent = null;
			renamedWebPartZoneIdArrayList = null;
			updateInfo = null;
			base.Parse(false);
			if (!this._usingMasterPageFile && !this._hasWebPartManager && this._hasFormTag)
			{
				this._addSPWebPartManager = true;
				if (this.GetTagPrefix("Microsoft.SharePoint.WebPartPages") == null)
				{
					this._pageContainsWebPartPagesNamespace = true;
				}
			}
			if (!this._usingMasterPageFile && this._hasOwsCSSReference && !this._hasCSSLink)
			{
				this._addCSSLink = true;
				if (this.GetTagPrefix("Microsoft.SharePoint.WebControls") == null)
				{
					this._pageContainsSharepointNamespace = true;
				}
			}
			this.EnsureDefaultRegisterDirectives(0, true);
			if (!this._havePageDirective)
			{
				InsertPageDirectiveCompatRecord insertPageDirectiveCompatRecord = new InsertPageDirectiveCompatRecord(0);
				this._compatRecordArrayList.Insert(0, insertPageDirectiveCompatRecord);
			}
			if (this._compatRecordArrayList.Count > 0)
			{
				CompatParserOutput compatParserOutput = new CompatParserOutput(this, this._pageText.Length);
				flag = this.RenderToParserOutput(compatParserOutput, out updateInfo);
				if (flag)
				{
					updatedContent = compatParserOutput.Text;
					if (!this._ghostedPage)
					{
						renamedWebPartZoneIdArrayList = this._renamedWebPartZoneIdArrayList;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600A29B RID: 41627 RVA: 0x0041C88C File Offset: 0x0041AA8C
		internal bool RenderToParserOutput(CompatParserOutput output, out string updateInfo)
		{
			bool flag = false;
			updateInfo = null;
			int num = 0;
			int i = 0;
			while (i < this._compatRecordArrayList.Count)
			{
				CompatRecord compatRecord = (CompatRecord)this._compatRecordArrayList[i];
				output.Write(this._pageText.Substring(num, compatRecord.StartPos - num));
				if (compatRecord.WriteRecord(this))
				{
					flag = true;
					compatRecord.SetOutputInformation(output.LineNumber, output.LinePosition);
					output.Write(compatRecord);
					num = compatRecord.StartPos + compatRecord.Length;
					i++;
				}
				else
				{
					num = compatRecord.StartPos;
					this._compatRecordArrayList.RemoveAt(i);
				}
			}
			if (this._abortRecord != null)
			{
				output.Write(this._pageText.Substring(num, this._abortRecord.StartPos - num));
				this._abortRecord.SetOutputInformation(output.LineNumber, output.LinePosition);
				num = this._abortRecord.StartPos;
			}
			output.Write(this._pageText.Substring(num));
			return flag;
		}

		// Token: 0x0600A29C RID: 41628 RVA: 0x0041C98C File Offset: 0x0041AB8C
		internal static void Upgrade20PageContent(byte[] wss20Content, int charSet, byte ghostedPage, bool masterPage, out byte contentUpdated, out byte[] updatedContent, out ushort numZonesRenamed, out string[] wss20ZoneIds, out string[] updatedZoneId)
		{
			contentUpdated = 0;
			updatedContent = null;
			numZonesRenamed = 0;
			wss20ZoneIds = null;
			updatedZoneId = null;
			Encoding encoding = Encoding.GetEncoding(charSet);
			byte[] array = encoding.GetPreamble();
			if (array != null && array.Length <= wss20Content.Length)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != wss20Content[i])
					{
						array = null;
						break;
					}
				}
			}
			else
			{
				array = null;
			}
			string @string = encoding.GetString(wss20Content);
			CompatibilityParser compatibilityParser;
			if (masterPage)
			{
				compatibilityParser = new MasterPageCompatibilityParser("71e9bce111e9429c", ghostedPage != 0, @string);
			}
			else
			{
				compatibilityParser = new CompatibilityParser("71e9bce111e9429c", ghostedPage != 0, @string);
			}
			string text;
			ArrayList arrayList;
			string text2;
			if (compatibilityParser.RenderForCompat(out text, out arrayList, out text2, false, false))
			{
				int byteCount = encoding.GetByteCount(text);
				int num = ((array == null) ? 0 : array.Length);
				updatedContent = new byte[num + byteCount];
				for (int j = 0; j < num; j++)
				{
					updatedContent[j] = array[j];
				}
				encoding.GetBytes(text, 0, text.Length, updatedContent, num);
				if (arrayList != null && arrayList.Count > 0)
				{
					numZonesRenamed = (ushort)arrayList.Count;
					wss20ZoneIds = new string[arrayList.Count];
					updatedZoneId = new string[arrayList.Count];
					int num2 = 0;
					foreach (object obj in arrayList)
					{
						RenamedIDAttribute renamedIDAttribute = (RenamedIDAttribute)obj;
						wss20ZoneIds[num2] = renamedIDAttribute.OriginalID;
						updatedZoneId[num2] = renamedIDAttribute.NewID;
						num2++;
					}
				}
				contentUpdated = 1;
			}
		}

		// Token: 0x0600A29D RID: 41629 RVA: 0x0041CB30 File Offset: 0x0041AD30
		private void EnsureDefaultRegisterDirectives(int startPos, bool insertAt)
		{
			if (!this._defaultRegisterDirectivesAdded)
			{
				InsertWebPartPagesRegisterDirectiveCompatRecord insertWebPartPagesRegisterDirectiveCompatRecord = new InsertWebPartPagesRegisterDirectiveCompatRecord(startPos);
				InsertSharepointRegisterDirectiveCompatRecord insertSharepointRegisterDirectiveCompatRecord = new InsertSharepointRegisterDirectiveCompatRecord(startPos);
				if (insertAt)
				{
					this._compatRecordArrayList.Insert(0, insertWebPartPagesRegisterDirectiveCompatRecord);
					this._compatRecordArrayList.Insert(0, insertSharepointRegisterDirectiveCompatRecord);
				}
				else
				{
					this._compatRecordArrayList.Add(insertSharepointRegisterDirectiveCompatRecord);
					this._compatRecordArrayList.Add(insertWebPartPagesRegisterDirectiveCompatRecord);
				}
				this._defaultRegisterDirectivesAdded = true;
			}
		}

		// Token: 0x0600A29E RID: 41630 RVA: 0x0041CB93 File Offset: 0x0041AD93
		protected override bool OnAspComment()
		{
			return true;
		}

		// Token: 0x0600A29F RID: 41631 RVA: 0x0041CB96 File Offset: 0x0041AD96
		protected override bool OnHtmlComment()
		{
			return false;
		}

		// Token: 0x0600A2A0 RID: 41632 RVA: 0x0041CB99 File Offset: 0x0041AD99
		protected override bool OnMasterDirective()
		{
			return false;
		}

		// Token: 0x0600A2A1 RID: 41633 RVA: 0x0041CB9C File Offset: 0x0041AD9C
		protected override bool OnPageDirective()
		{
			PageDirectiveCompatRecord pageDirectiveCompatRecord = null;
			TagParser currentTag = base.CurrentTag;
			this._havePageDirective = true;
			bool flag = false;
			string text = currentTag.Attributes["Inherits"] as string;
			if (text == null || text.Length <= 0)
			{
				flag = true;
			}
			else
			{
				int num = text.IndexOf(',');
				if (0 > num)
				{
					string text2 = text.Trim();
					if (string.Compare(text2, "Microsoft.SharePoint.WebPartPages.WebPartPage", true, CultureInfo.InvariantCulture) == 0)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				if (pageDirectiveCompatRecord == null)
				{
					pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
				}
				pageDirectiveCompatRecord.ModifyAttribute("Inherits", this._WSS12WebPartPageTypeAssemblyQualifiedName);
			}
			if (!this._ghostedPage)
			{
				foreach (string text3 in CompatibilityParser._pageAttributesAlwaysRemoveArray)
				{
					if (currentTag.ContainsAttribute(text3))
					{
						if (pageDirectiveCompatRecord == null)
						{
							pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
						}
						pageDirectiveCompatRecord.RemoveAttribute(text3);
					}
				}
			}
			if (currentTag.ContainsAttribute("ClassName"))
			{
				string text4 = currentTag.Attributes["ClassName"] as string;
				if (text4.Length == 0)
				{
					if (pageDirectiveCompatRecord == null)
					{
						pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
					}
					pageDirectiveCompatRecord.RemoveAttribute("ClassName");
				}
			}
			if (currentTag.ContainsAttribute("MasterPageFile"))
			{
				this._usingMasterPageFile = true;
			}
			bool flag2 = true;
			text = currentTag.Attributes["Inherits"] as string;
			if (text != null && text.Length > 0)
			{
				int num2 = text.IndexOf(',');
				if (0 < num2 && text.Length > num2)
				{
					string text5 = text.Substring(0, num2);
					string text6 = text.Substring(num2 + 1);
					bool flag3 = false;
					try
					{
						AssemblyName assemblyName = new AssemblyName(text6);
						AssemblyName assemblyName2 = new AssemblyName(this._WSS12AssemblyNameString);
						if (string.Compare(assemblyName.Name, assemblyName2.Name, true, CultureInfo.InvariantCulture) == 0 && assemblyName.GetPublicKey() == assemblyName2.GetPublicKey())
						{
							flag3 = true;
							if (assemblyName.Version != assemblyName2.Version)
							{
								if (pageDirectiveCompatRecord == null)
								{
									pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
								}
								pageDirectiveCompatRecord.ModifyAttribute("Inherits", this._WSS12WebPartPageTypeAssemblyQualifiedName);
							}
						}
					}
					catch
					{
					}
					if (flag3)
					{
						text5 = text5.Trim();
						if (string.Compare(text5, "Microsoft.SharePoint.WebPartPages.WebPartPage", true, CultureInfo.InvariantCulture) == 0)
						{
							flag2 = false;
						}
					}
				}
			}
			if (!this._ghostedPage && !flag2)
			{
				foreach (string text7 in CompatibilityParser._pageAttributesRemoveIfNotDerivedArray)
				{
					if (currentTag.ContainsAttribute(text7))
					{
						if (pageDirectiveCompatRecord == null)
						{
							pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
						}
						pageDirectiveCompatRecord.RemoveAttribute(text7);
					}
				}
			}
			if (pageDirectiveCompatRecord != null)
			{
				this._compatRecordArrayList.Add(pageDirectiveCompatRecord);
			}
			if (!this._hasFormTag && !this._pageContainsWebPartPagesNamespace && !this._pageContainsSharepointNamespace)
			{
				this.EnsureDefaultRegisterDirectives(base.CurrentTag.EndPos + 1, false);
			}
			return false;
		}

		// Token: 0x0600A2A2 RID: 41634 RVA: 0x0041CE60 File Offset: 0x0041B060
		protected override bool OnUnknownDirective()
		{
			bool flag = true;
			TagParser currentTag = base.CurrentTag;
			string text;
			if (currentTag.ParseName() && (text = currentTag.Name.ToLower(CultureInfo.InvariantCulture)) != null)
			{
				if (!(text == "assembly") && !(text == "implements") && !(text == "reference"))
				{
					if (text == "import")
					{
						flag = true;
						if (currentTag.ParseAttributes() && currentTag.Attributes.Count == 1 && !currentTag.ContainsDuplicateAttributes)
						{
							string text2 = currentTag.Attributes["Namespace"] as string;
							string text3;
							if (text2 != null && text2.Length > 0 && (text3 = text2) != null)
							{
								if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a08e-1 == null)
								{
									<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a08e-1 = new Dictionary<string, int>(12)
									{
										{ "Microsoft.SharePoint", 0 },
										{ "Microsoft.SharePoint.Administration", 1 },
										{ "Microsoft.SharePoint.ApplicationPages", 2 },
										{ "Microsoft.SharePoint.ApplicationRuntime", 3 },
										{ "Microsoft.SharePoint.Dsp", 4 },
										{ "Microsoft.SharePoint.Library", 5 },
										{ "Microsoft.SharePoint.Meetings", 6 },
										{ "Microsoft.SharePoint.SoapServer", 7 },
										{ "Microsoft.SharePoint.Utilities", 8 },
										{ "Microsoft.SharePoint.WebControls", 9 },
										{ "Microsoft.SharePoint.WebPartPages", 10 },
										{ "Microsoft.SharePoint.WebPartPages.Communication", 11 }
									};
								}
								int num;
								if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a08e-1.TryGetValue(text3, out num))
								{
									switch (num)
									{
									case 0:
									case 1:
									case 2:
									case 3:
									case 4:
									case 5:
									case 6:
									case 7:
									case 8:
									case 9:
									case 10:
									case 11:
										flag = false;
										break;
									}
								}
							}
						}
					}
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				RemoveTagCompatRecord removeTagCompatRecord = new RemoveTagCompatRecord(currentTag);
				this._compatRecordArrayList.Add(removeTagCompatRecord);
			}
			return true;
		}

		// Token: 0x0600A2A3 RID: 41635 RVA: 0x0041D049 File Offset: 0x0041B249
		protected override bool OnBadDirective()
		{
			this._abortRecord = new AbortFixupCompatRecord(base.CurrentTag, "Badly formed directive.");
			this._compatRecordArrayList.Add(this._abortRecord);
			return true;
		}

		// Token: 0x0600A2A4 RID: 41636 RVA: 0x0041D074 File Offset: 0x0041B274
		protected override int OnInvalidASPBlock(int textPos)
		{
			InvalidAspBlockCompatRecord invalidAspBlockCompatRecord = new InvalidAspBlockCompatRecord(textPos);
			this._compatRecordArrayList.Add(invalidAspBlockCompatRecord);
			return textPos;
		}

		// Token: 0x0600A2A5 RID: 41637 RVA: 0x0041D098 File Offset: 0x0041B298
		protected override bool OnRegisterDirective()
		{
			IDictionary attributes = base.CurrentTag.Attributes;
			string text = (string)attributes["assembly"];
			string text2 = (string)attributes["tagprefix"];
			string text3 = (string)attributes["namespace"];
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			foreach (object obj in attributes.Keys)
			{
				string text4 = (string)obj;
				string text5;
				if ((text5 = text4.ToLower(CultureInfo.InvariantCulture)) != null)
				{
					if (text5 == "assembly" || text5 == "tagprefix" || text5 == "namespace")
					{
						continue;
					}
					if (text5 == "tagname")
					{
						flag2 = true;
						continue;
					}
					if (text5 == "src")
					{
						flag3 = true;
						continue;
					}
				}
				flag = true;
			}
			if (text != null && text2 != null && text3 != null && !flag)
			{
				string text6 = text2.Trim();
				RegisterTagCompatRecord registerTagCompatRecord = new RegisterTagCompatRecord(text6, base.CurrentTag);
				if (flag3 || flag2)
				{
					if (flag3)
					{
						registerTagCompatRecord.RemoveAttribute("src");
					}
					if (flag2)
					{
						registerTagCompatRecord.RemoveAttribute("tagname");
					}
				}
				CompatibilityParser.RegisterTagData registerTagData = this.AddRegisterTag(text6, text.Trim(), text3.Trim());
				if (registerTagData != null)
				{
					string text7;
					if ((text7 = text6.ToLowerInvariant()) != null && (text7 == "webpartpages" || text7 == "sharepoint"))
					{
						registerTagData.IsReferenced = true;
					}
					if (registerTagData.AssemblyName != null && registerTagData.AssemblyName.Name != null && registerTagData.AssemblyName.Name.ToLowerInvariant() == "microsoft.sharepoint")
					{
						registerTagData.IsReferenced = true;
						if (registerTagData.AssemblyName.Version.Major != 12)
						{
							registerTagCompatRecord.ModifyAttribute("assembly", this._WSS12AssemblyNameString);
						}
					}
				}
				if (registerTagCompatRecord != null)
				{
					this._compatRecordArrayList.Add(registerTagCompatRecord);
				}
			}
			return true;
		}

		// Token: 0x0600A2A6 RID: 41638 RVA: 0x0041D2BC File Offset: 0x0041B4BC
		private CompatibilityParser.RegisterTagData AddRegisterTag(string prefix, string assemblynameString, string namespaceName)
		{
			if (this._registerTags == null)
			{
				this._registerTags = new Hashtable(5);
			}
			AssemblyName assemblyName = null;
			try
			{
				assemblyName = new AssemblyName(assemblynameString);
			}
			catch
			{
			}
			CompatibilityParser.RegisterTagData registerTagData = new CompatibilityParser.RegisterTagData(prefix, assemblynameString, assemblyName, namespaceName);
			this._registerTags[prefix.ToLowerInvariant()] = registerTagData;
			return registerTagData;
		}

		// Token: 0x0600A2A7 RID: 41639 RVA: 0x0041D318 File Offset: 0x0041B518
		internal CompatibilityParser.RegisterTagData GetRegisterTagData(string prefix)
		{
			CompatibilityParser.RegisterTagData registerTagData = null;
			if (this._registerTags != null && prefix != null)
			{
				registerTagData = this._registerTags[prefix.ToLowerInvariant()] as CompatibilityParser.RegisterTagData;
			}
			return registerTagData;
		}

		// Token: 0x0600A2A8 RID: 41640 RVA: 0x0041D34C File Offset: 0x0041B54C
		internal CompatibilityParser.RegisterTagData GetTagPrefix(string namespaceUri)
		{
			if (this._registerTags != null)
			{
				IDictionaryEnumerator enumerator = this._registerTags.GetEnumerator();
				while (enumerator.MoveNext())
				{
					CompatibilityParser.RegisterTagData registerTagData = enumerator.Entry.Value as CompatibilityParser.RegisterTagData;
					if (registerTagData != null && registerTagData.AssemblyName != null && string.Compare(registerTagData.NamespaceName, namespaceUri, true, CultureInfo.InvariantCulture) == 0 && string.Compare(registerTagData.AssemblyName.Name, "Microsoft.Sharepoint", true, CultureInfo.InvariantCulture) == 0)
					{
						return registerTagData;
					}
				}
			}
			return null;
		}

		// Token: 0x0600A2A9 RID: 41641 RVA: 0x0041D3CA File Offset: 0x0041B5CA
		protected override bool OnScriptTag()
		{
			this._haveScriptTag = true;
			return true;
		}

		// Token: 0x0600A2AA RID: 41642 RVA: 0x0041D3D4 File Offset: 0x0041B5D4
		internal static string CreateValidLanguageIndependentIdentifier(string value)
		{
			if (value.Length == 0)
			{
				return string.Empty;
			}
			char[] array = value.ToCharArray();
			if (char.GetUnicodeCategory(array[0]) == UnicodeCategory.DecimalDigitNumber)
			{
				array[0] = '_';
			}
			int i = 0;
			while (i < array.Length)
			{
				UnicodeCategory unicodeCategory = char.GetUnicodeCategory(array[i]);
				UnicodeCategory unicodeCategory2 = unicodeCategory;
				switch (unicodeCategory2)
				{
				case UnicodeCategory.UppercaseLetter:
				case UnicodeCategory.LowercaseLetter:
				case UnicodeCategory.TitlecaseLetter:
				case UnicodeCategory.ModifierLetter:
				case UnicodeCategory.OtherLetter:
				case UnicodeCategory.NonSpacingMark:
				case UnicodeCategory.SpacingCombiningMark:
				case UnicodeCategory.DecimalDigitNumber:
					break;
				case UnicodeCategory.EnclosingMark:
					goto IL_0063;
				default:
					if (unicodeCategory2 != UnicodeCategory.ConnectorPunctuation)
					{
						goto IL_0063;
					}
					break;
				}
				IL_0068:
				i++;
				continue;
				IL_0063:
				array[i] = '_';
				goto IL_0068;
			}
			return new string(array);
		}

		// Token: 0x0600A2AB RID: 41643 RVA: 0x0041D45C File Offset: 0x0041B65C
		internal static bool IsValidLanguageIndependentIdentifier(string value)
		{
			char[] array = value.ToCharArray();
			if (array.Length == 0)
			{
				return false;
			}
			if (char.GetUnicodeCategory(array[0]) == UnicodeCategory.DecimalDigitNumber)
			{
				return false;
			}
			char[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				char c = array2[i];
				UnicodeCategory unicodeCategory = char.GetUnicodeCategory(c);
				UnicodeCategory unicodeCategory2 = unicodeCategory;
				switch (unicodeCategory2)
				{
				case UnicodeCategory.UppercaseLetter:
				case UnicodeCategory.LowercaseLetter:
				case UnicodeCategory.TitlecaseLetter:
				case UnicodeCategory.ModifierLetter:
				case UnicodeCategory.OtherLetter:
				case UnicodeCategory.NonSpacingMark:
				case UnicodeCategory.SpacingCombiningMark:
				case UnicodeCategory.DecimalDigitNumber:
					break;
				case UnicodeCategory.EnclosingMark:
					goto IL_0064;
				default:
					if (unicodeCategory2 != UnicodeCategory.ConnectorPunctuation)
					{
						goto IL_0064;
					}
					break;
				}
				i++;
				continue;
				IL_0064:
				return false;
			}
			return true;
		}

		// Token: 0x0600A2AC RID: 41644 RVA: 0x0041D4E4 File Offset: 0x0041B6E4
		protected override bool OnBeginTag()
		{
			if (base.CurrentTag.ContainsRunAt)
			{
				bool flag = false;
				try
				{
					flag = base.CurrentTag.ParseAttributes();
				}
				catch
				{
					flag = false;
				}
				if (!flag)
				{
					this._abortRecord = new AbortFixupCompatRecord(base.CurrentTag, "Error parsing tag Attributes.");
					this._compatRecordArrayList.Add(this._abortRecord);
					return false;
				}
			}
			if (!base.CurrentTag.ContainsRunAt)
			{
				bool flag2 = false;
				bool flag3 = false;
				try
				{
					flag3 = base.CurrentTag.ParseAttributes();
				}
				catch
				{
					flag3 = false;
				}
				if (flag3)
				{
					string name = base.CurrentTag.Name;
					string text;
					if (name != null && (text = name.ToLowerInvariant()) != null && text == "link")
					{
						string text2 = base.CurrentTag.Attributes["href"] as string;
						if (text2 != null)
						{
							text2 = text2.Trim();
							if (text2.EndsWith("/styles/ows.css", StringComparison.InvariantCultureIgnoreCase) && !this._hasOwsCSSReference)
							{
								InsertCSSLinkTagCompatRecord insertCSSLinkTagCompatRecord = new InsertCSSLinkTagCompatRecord(base.CurrentTag.StartPos);
								this._compatRecordArrayList.Add(insertCSSLinkTagCompatRecord);
								this._hasOwsCSSReference = true;
								flag2 = true;
							}
						}
					}
				}
				return flag2;
			}
			if (base.CurrentTag.CompareName("script") == 0)
			{
				return false;
			}
			CompatibilityParser.TagTypeName tagTypeName = CompatibilityParser.TagTypeName.Unknown;
			string name2 = base.CurrentTag.Name;
			string text3;
			if ((text3 = name2) != null)
			{
				if (text3 == "WebPartPages:WebPartZone")
				{
					tagTypeName = CompatibilityParser.TagTypeName.WebPartZone;
					goto IL_02C8;
				}
				if (text3 == "SharePoint:Theme")
				{
					tagTypeName = CompatibilityParser.TagTypeName.Theme;
					goto IL_02C8;
				}
				if (text3 == "WebPartPages:SPWebPartManager")
				{
					tagTypeName = CompatibilityParser.TagTypeName.SPWebPartManager;
					goto IL_02C8;
				}
			}
			int num = name2.IndexOf(':');
			if (num < 0)
			{
				string text4;
				if ((text4 = name2.ToLowerInvariant()) != null)
				{
					if (!(text4 == "form"))
					{
						if (text4 == "body")
						{
							tagTypeName = CompatibilityParser.TagTypeName.HtmlBody;
						}
					}
					else
					{
						tagTypeName = CompatibilityParser.TagTypeName.HtmlForm;
					}
				}
			}
			else
			{
				string text5 = name2.Substring(0, num);
				string text6 = name2.Substring(num + 1);
				CompatibilityParser.RegisterTagData registerTagData = this.GetRegisterTagData(text5);
				if (registerTagData != null)
				{
					registerTagData.IsReferenced = true;
					if (registerTagData.AssemblyName != null && registerTagData.AssemblyName.Name != null)
					{
						string text7 = (registerTagData.NamespaceName + "." + text6).ToLowerInvariant();
						string text8;
						if ((text8 = registerTagData.AssemblyName.Name.ToLowerInvariant()) != null)
						{
							string text10;
							if (!(text8 == "system.web"))
							{
								if (text8 == "microsoft.sharepoint")
								{
									string text9;
									if ((text9 = text7) != null)
									{
										if (!(text9 == "microsoft.sharepoint.webpartpages.webpartzone"))
										{
											if (!(text9 == "microsoft.sharepoint.webpartpages.spwebpartmanager"))
											{
												if (text9 == "microsoft.sharepoint.webcontrols.csslink")
												{
													tagTypeName = CompatibilityParser.TagTypeName.CSSLink;
												}
											}
											else
											{
												tagTypeName = CompatibilityParser.TagTypeName.SPWebPartManager;
											}
										}
										else
										{
											tagTypeName = CompatibilityParser.TagTypeName.WebPartZone;
										}
									}
								}
							}
							else if ((text10 = text7) != null && text10 == "system.web.ui.htmlcontrols.htmlform")
							{
								tagTypeName = CompatibilityParser.TagTypeName.HtmlForm;
							}
						}
					}
				}
			}
			IL_02C8:
			ModifyTagCompatRecord modifyTagCompatRecord = null;
			if (base.CurrentTag.ContainsAttribute("__Preview"))
			{
				if (modifyTagCompatRecord == null)
				{
					modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
				}
				modifyTagCompatRecord.RemoveAttribute("__Preview");
			}
			if (base.CurrentTag.ContainsAttribute("__Error"))
			{
				if (modifyTagCompatRecord == null)
				{
					modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
				}
				modifyTagCompatRecord.RemoveAttribute("__Error");
			}
			if (base.CurrentTag.ContainsAttribute("ID"))
			{
				string text11 = base.CurrentTag.Attributes["ID"] as string;
				if (!CompatibilityParser.IsValidLanguageIndependentIdentifier(text11))
				{
					if (modifyTagCompatRecord == null)
					{
						modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
					}
					string text12 = CompatibilityParser.CreateValidLanguageIndependentIdentifier(text11);
					modifyTagCompatRecord.ModifyAttribute("ID", text12);
					if (CompatibilityParser.TagTypeName.WebPartZone == tagTypeName)
					{
						if (this._renamedWebPartZoneIdArrayList == null)
						{
							this._renamedWebPartZoneIdArrayList = new ArrayList(5);
						}
						this._renamedWebPartZoneIdArrayList.Add(new RenamedIDAttribute(text11, text12));
					}
				}
			}
			CompatibilityParser.TagTypeName tagTypeName2 = tagTypeName;
			if (tagTypeName2 == CompatibilityParser.TagTypeName.HtmlBody && base.CurrentTag.ContainsAttribute("onload"))
			{
				if (modifyTagCompatRecord == null)
				{
					modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
				}
				string @string = SPResource.GetString("CompatParserAttributeConflict", new object[] { "onload", "runat", name2 });
				string string2 = SPResource.GetString("CompatParserUpgradeComment", new object[] { @string });
				modifyTagCompatRecord.RemoveAttribute("runat", string2);
			}
			if (modifyTagCompatRecord != null)
			{
				this._compatRecordArrayList.Add(modifyTagCompatRecord);
			}
			switch (tagTypeName)
			{
			case CompatibilityParser.TagTypeName.WebPartZone:
				this._pageContainsWebPartPagesNamespace = true;
				break;
			case CompatibilityParser.TagTypeName.SPWebPartManager:
				this._hasWebPartManager = true;
				break;
			case CompatibilityParser.TagTypeName.CSSLink:
				this._hasCSSLink = true;
				break;
			case CompatibilityParser.TagTypeName.Theme:
				this._pageContainsSharepointNamespace = true;
				break;
			case CompatibilityParser.TagTypeName.HtmlForm:
			{
				this._hasFormTag = true;
				InsertSPWebPartManagerTagCompatRecord insertSPWebPartManagerTagCompatRecord = new InsertSPWebPartManagerTagCompatRecord(base.CurrentTag.EndPos + 1);
				this._compatRecordArrayList.Add(insertSPWebPartManagerTagCompatRecord);
				break;
			}
			}
			return true;
		}

		// Token: 0x0600A2AD RID: 41645 RVA: 0x0041D9D0 File Offset: 0x0041BBD0
		protected override void OnEndOfFile()
		{
		}

		// Token: 0x0600A2AE RID: 41646 RVA: 0x0041D9D2 File Offset: 0x0041BBD2
		protected override bool OnBeforeCreateInstance(Type t)
		{
			return false;
		}

		// Token: 0x0600A2AF RID: 41647 RVA: 0x0041D9D5 File Offset: 0x0041BBD5
		protected override void AddControl(Control control, TagParser beginTag, bool childrenAsProperties, TagParser childTag)
		{
		}

		// Token: 0x0600A2B0 RID: 41648 RVA: 0x0041D9D7 File Offset: 0x0041BBD7
		protected override void ProcessLiteral(int beginPos, int endPos)
		{
		}

		// Token: 0x04005D5C RID: 23900
		internal const string _webPartPagesNamespace = "Microsoft.SharePoint.WebPartPages";

		// Token: 0x04005D5D RID: 23901
		internal const string _sharepointNamespace = "Microsoft.SharePoint.WebControls";

		// Token: 0x04005D5E RID: 23902
		internal const string _webPartPagesTagPrefix = "WebPartPages";

		// Token: 0x04005D5F RID: 23903
		internal const string _sharePointTagPrefix = "SharePoint";

		// Token: 0x04005D60 RID: 23904
		private const string _webPartPageTypeFullName = "Microsoft.SharePoint.WebPartPages.WebPartPage";

		// Token: 0x04005D61 RID: 23905
		private const string _transactionAttribute = "Transaction";

		// Token: 0x04005D62 RID: 23906
		private const string _codeBehindAttribute = "CodeBehind";

		// Token: 0x04005D63 RID: 23907
		private const string _autoEventWireUpAttribute = "AutoEventWireUp";

		// Token: 0x04005D64 RID: 23908
		private const string _compilerOptionsAttribute = "CompilerOptions";

		// Token: 0x04005D65 RID: 23909
		private const string _enableSessionStateAttribute = "EnableSessionState";

		// Token: 0x04005D66 RID: 23910
		private const string _srcAttribute = "Src";

		// Token: 0x04005D67 RID: 23911
		private const string _traceAttribute = "Trace";

		// Token: 0x04005D68 RID: 23912
		private const string _traceModeAttribute = "TraceMode";

		// Token: 0x04005D69 RID: 23913
		private const string _bufferAttribute = "Buffer";

		// Token: 0x04005D6A RID: 23914
		private const string _enableViewStateAttribute = "EnableViewState";

		// Token: 0x04005D6B RID: 23915
		private const string _classNameAttribute = "ClassName";

		// Token: 0x04005D6C RID: 23916
		private const string _inheritsAttribute = "Inherits";

		// Token: 0x04005D6D RID: 23917
		internal const string _masterPageFileAttribute = "MasterPageFile";

		// Token: 0x04005D6E RID: 23918
		private const string IDAttribute = "ID";

		// Token: 0x04005D6F RID: 23919
		private const string OnLoadAttribute = "onload";

		// Token: 0x04005D70 RID: 23920
		private const string RunatAttribute = "runat";

		// Token: 0x04005D71 RID: 23921
		internal bool _ghostedPage;

		// Token: 0x04005D72 RID: 23922
		private string _publicKeyToken;

		// Token: 0x04005D73 RID: 23923
		internal string _WSS12AssemblyNameString;

		// Token: 0x04005D74 RID: 23924
		internal string _WSS12WebPartPageTypeAssemblyQualifiedName;

		// Token: 0x04005D75 RID: 23925
		protected ArrayList _compatRecordArrayList = new ArrayList(1);

		// Token: 0x04005D76 RID: 23926
		protected CompatRecord _abortRecord;

		// Token: 0x04005D77 RID: 23927
		internal bool _havePageDirective;

		// Token: 0x04005D78 RID: 23928
		internal bool _haveScriptTag;

		// Token: 0x04005D79 RID: 23929
		internal bool _pageContainsWebPartPagesNamespace;

		// Token: 0x04005D7A RID: 23930
		internal bool _pageContainsSharepointNamespace;

		// Token: 0x04005D7B RID: 23931
		internal bool _defaultRegisterDirectivesAdded;

		// Token: 0x04005D7C RID: 23932
		private static string[] _pageAttributesAlwaysRemoveArray = new string[] { "Transaction", "CodeBehind", "AutoEventWireUp", "CompilerOptions", "EnableSessionState", "Src", "Trace", "TraceMode" };

		// Token: 0x04005D7D RID: 23933
		private static string[] _pageAttributesRemoveIfNotDerivedArray = new string[] { "Buffer", "EnableViewState" };

		// Token: 0x04005D7E RID: 23934
		private ArrayList _renamedWebPartZoneIdArrayList;

		// Token: 0x04005D7F RID: 23935
		protected bool _usingMasterPageFile;

		// Token: 0x04005D80 RID: 23936
		private bool _hasWebPartManager;

		// Token: 0x04005D81 RID: 23937
		protected bool _hasFormTag;

		// Token: 0x04005D82 RID: 23938
		private Hashtable _registerTags;

		// Token: 0x04005D83 RID: 23939
		internal bool _addSPWebPartManager;

		// Token: 0x04005D84 RID: 23940
		internal bool _hasOwsCSSReference;

		// Token: 0x04005D85 RID: 23941
		internal bool _hasCSSLink;

		// Token: 0x04005D86 RID: 23942
		internal bool _addCSSLink;

		// Token: 0x02000F95 RID: 3989
		internal class RegisterTagData
		{
			// Token: 0x0600A2B2 RID: 41650 RVA: 0x0041DA53 File Offset: 0x0041BC53
			internal RegisterTagData(string prefix, string assemblyNameString, AssemblyName assemblyName, string namespaceName)
			{
				this.Prefix = prefix;
				this.AssemblyNameString = assemblyNameString;
				this.AssemblyName = assemblyName;
				this.NamespaceName = namespaceName;
			}

			// Token: 0x04005D87 RID: 23943
			internal string Prefix;

			// Token: 0x04005D88 RID: 23944
			internal string AssemblyNameString;

			// Token: 0x04005D89 RID: 23945
			internal AssemblyName AssemblyName;

			// Token: 0x04005D8A RID: 23946
			internal string NamespaceName;

			// Token: 0x04005D8B RID: 23947
			internal bool IsReferenced;
		}

		// Token: 0x02000F96 RID: 3990
		internal enum TagTypeName : byte
		{
			// Token: 0x04005D8D RID: 23949
			Unknown,
			// Token: 0x04005D8E RID: 23950
			WebPartZone,
			// Token: 0x04005D8F RID: 23951
			WebPart,
			// Token: 0x04005D90 RID: 23952
			SPWebPartManager,
			// Token: 0x04005D91 RID: 23953
			CSSLink,
			// Token: 0x04005D92 RID: 23954
			Theme,
			// Token: 0x04005D93 RID: 23955
			HtmlForm,
			// Token: 0x04005D94 RID: 23956
			HtmlBody,
			// Token: 0x04005D95 RID: 23957
			ScriptManager
		}
	}
}
