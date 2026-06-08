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

namespace Microsoft.SharePoint
{
	// Token: 0x02000F93 RID: 3987
	internal abstract class PageParser
	{
		// Token: 0x0600A25F RID: 41567 RVA: 0x0041AFF4 File Offset: 0x004191F4
		static PageParser()
		{
			try
			{
				PageParser.RegisterDirectivesMax = SafeModeSettings.SafeModeDefaults.MaxControls + Utility.ConfigSettings.MaxZoneParts;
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
				string @string = SPResource.GetString("SafeModeCriticalEventHeader", new object[] { ex2.Message });
				ULSEvent.eventULS5719.Send(@string);
				PageParser.ConfigException = new WebPartPageUserException(SPResource.GetString("SafeModeFailedInitialize", new object[0]));
			}
		}

		// Token: 0x0600A260 RID: 41568 RVA: 0x0041B0BC File Offset: 0x004192BC
		public PageParser(Uri pageUri, string pageText, SPWeb spWeb)
		{
			if (PageParser._assemblyNamespaceHtmlControls == null)
			{
				PageParser._assemblyNamespaceHtmlControls = new AssemblyNamespace("System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.HtmlControls", true);
			}
			if (PageParser._assemblyNamespaceWebControls == null)
			{
				PageParser._assemblyNamespaceWebControls = new AssemblyNamespace("System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", true);
			}
			if (PageParser.ConfigException != null)
			{
				throw PageParser.ConfigException;
			}
			this._pageUri = pageUri;
			this._pageText = pageText;
			this._spWeb = spWeb;
			this._listPrefixes = new ListDictionary(CaseInsensitiveComparer.Default);
			this._userControlPrefixes = new ListDictionary(CaseInsensitiveComparer.Default);
			this._listPrefixes.Add("asp", PageParser._assemblyNamespaceWebControls);
		}

		// Token: 0x0600A261 RID: 41569 RVA: 0x0041B16E File Offset: 0x0041936E
		public PageParser(Uri pageUri, string pageText, SPWeb spWeb, bool getControlUsingAspNetParser)
			: this(pageUri, pageText, spWeb)
		{
			this._getControlUsingAspNetParser = getControlUsingAspNetParser;
		}

		// Token: 0x1700318B RID: 12683
		// (get) Token: 0x0600A262 RID: 41570 RVA: 0x0041B181 File Offset: 0x00419381
		public IServerDocumentDesigner ParsingDocumentDesigner
		{
			get
			{
				return this._parsingDocumentDesigner;
			}
		}

		// Token: 0x1700318C RID: 12684
		// (get) Token: 0x0600A263 RID: 41571 RVA: 0x0041B189 File Offset: 0x00419389
		protected TagParser CurrentTag
		{
			get
			{
				return this._currentTag;
			}
		}

		// Token: 0x1700318D RID: 12685
		// (get) Token: 0x0600A264 RID: 41572 RVA: 0x0041B191 File Offset: 0x00419391
		protected bool StackIsEmpty
		{
			get
			{
				return this._serverControlStack.Count == 0;
			}
		}

		// Token: 0x1700318E RID: 12686
		// (get) Token: 0x0600A265 RID: 41573 RVA: 0x0041B1A1 File Offset: 0x004193A1
		protected StackEntry StackTop
		{
			get
			{
				return (StackEntry)this._serverControlStack.Peek();
			}
		}

		// Token: 0x1700318F RID: 12687
		// (get) Token: 0x0600A266 RID: 41574 RVA: 0x0041B1B3 File Offset: 0x004193B3
		protected virtual bool IgnoreDuplicateAttributes
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003190 RID: 12688
		// (get) Token: 0x0600A267 RID: 41575 RVA: 0x0041B1B6 File Offset: 0x004193B6
		protected virtual bool ContinueParsing
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003191 RID: 12689
		// (get) Token: 0x0600A268 RID: 41576 RVA: 0x0041B1B9 File Offset: 0x004193B9
		protected int CurrentTagPosition
		{
			get
			{
				return this._curTagPosition;
			}
		}

		// Token: 0x0600A269 RID: 41577 RVA: 0x0041B1C4 File Offset: 0x004193C4
		protected void Parse(bool inDesign)
		{
			object obj = null;
			try
			{
				if (HttpContext.Current != null)
				{
					obj = HttpContext.Current.Items["designRender"];
					HttpContext.Current.Items["designRender"] = inDesign;
				}
				this._serverControlStack = new Stack();
				int i = 0;
				bool flag = false;
				while (i < this._pageText.Length)
				{
					if (!this.ContinueParsing)
					{
						flag = true;
						break;
					}
					this._currentTag = null;
					i = this._pageText.IndexOf('<', i);
					if (i < 0)
					{
						break;
					}
					this._curTagPosition = i;
					int num = this.ProcessLT(i);
					if (num == i)
					{
						i++;
					}
					else
					{
						i = (this._anchorPos = num);
					}
				}
				if (!flag && this._anchorPos < this._pageText.Length - 1)
				{
					this.ProcessLiteral(this._anchorPos, this._pageText.Length - 1);
				}
				this.OnEndOfFile();
			}
			finally
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current.Items["designRender"] = obj;
				}
			}
		}

		// Token: 0x0600A26A RID: 41578 RVA: 0x0041B2DC File Offset: 0x004194DC
		protected virtual void ProcessLiteral(int beginPos, int endPos)
		{
			string text = this._pageText.Substring(beginPos, endPos - beginPos + 1);
			if (text.Length > 0 && this.HasNonWhiteSpaceChar(text))
			{
				this.AddControl(new LiteralControl(text), null, false, null);
			}
		}

		// Token: 0x0600A26B RID: 41579 RVA: 0x0041B31C File Offset: 0x0041951C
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

		// Token: 0x0600A26C RID: 41580 RVA: 0x0041B358 File Offset: 0x00419558
		protected void ProcessCurrentLiteral()
		{
			this.ProcessLiteral(this._anchorPos, this.CurrentTag.StartPos - 1);
		}

		// Token: 0x0600A26D RID: 41581 RVA: 0x0041B373 File Offset: 0x00419573
		protected virtual bool OnHtmlComment()
		{
			if (this.CurrentTag.IsServerInclude)
			{
				throw new WebPartPageUserException(SPResource.GetString("NoServerSideInclude", new object[0]));
			}
			return false;
		}

		// Token: 0x0600A26E RID: 41582 RVA: 0x0041B39C File Offset: 0x0041959C
		private int ProcessLTExclamation(int textPos)
		{
			TagParser tagParser = new TagParser(this._pageText, textPos, this.IgnoreDuplicateAttributes);
			if (!tagParser.IsValidTag || !tagParser.IsHtmlComment)
			{
				return textPos;
			}
			this._currentTag = tagParser;
			return this.TextPosFromConsumed(tagParser, this.OnHtmlComment());
		}

		// Token: 0x0600A26F RID: 41583 RVA: 0x0041B3E4 File Offset: 0x004195E4
		private int ProcessLT(int textPos)
		{
			if (textPos + 1 >= this._pageText.Length)
			{
				return textPos;
			}
			char c = this._pageText[textPos + 1];
			if (c == '!')
			{
				return this.ProcessLTExclamation(textPos);
			}
			if (c == '%')
			{
				return this.ProcessLTPercent(textPos);
			}
			if (c != '/')
			{
				return this.ProcessBeginTag(textPos);
			}
			return this.ProcessEndTag(textPos);
		}

		// Token: 0x0600A270 RID: 41584 RVA: 0x0041B444 File Offset: 0x00419644
		private int ProcessLTPercent(int textPos)
		{
			TagParser tagParser = new TagParser(this._pageText, textPos, this.IgnoreDuplicateAttributes);
			if (!tagParser.IsValidTag || !tagParser.IsAsp || (!tagParser.IsDirective && !tagParser.IsAspComment))
			{
				if (tagParser.IsValidTag)
				{
					this._currentTag = tagParser;
					this._currentTag = tagParser;
					return this.TextPosFromConsumed(tagParser, this.OnScriptTag());
				}
				return this.OnInvalidASPBlock(textPos);
			}
			else
			{
				this._currentTag = tagParser;
				if (tagParser.IsAspComment)
				{
					return this.TextPosFromConsumed(tagParser, this.OnAspComment());
				}
				bool flag;
				if (!tagParser.ParseName())
				{
					flag = this.OnUnknownDirective();
					return this.TextPosFromConsumed(tagParser, flag);
				}
				if (tagParser.CompareName("register") == 0)
				{
					if (!tagParser.ParseAttributes())
					{
						return this.TextPosFromConsumed(tagParser, this.OnBadDirective());
					}
					flag = this.OnRegisterDirective();
				}
				else if (tagParser.CompareName("page") == 0)
				{
					if (!tagParser.ParseAttributes())
					{
						return this.TextPosFromConsumed(tagParser, this.OnBadDirective());
					}
					flag = this.OnPageDirective();
				}
				else if (tagParser.CompareName("master") == 0)
				{
					if (!tagParser.ParseAttributes())
					{
						return this.TextPosFromConsumed(tagParser, this.OnBadDirective());
					}
					flag = this.OnMasterDirective();
				}
				else
				{
					flag = this.OnUnknownDirective();
				}
				return this.TextPosFromConsumed(tagParser, flag);
			}
		}

		// Token: 0x0600A271 RID: 41585 RVA: 0x0041B57C File Offset: 0x0041977C
		private int ProcessBeginTag(int textPos)
		{
			TagParser tagParser = new TagParser(this._pageText, textPos, this.IgnoreDuplicateAttributes);
			if (!tagParser.IsValidTag)
			{
				return textPos;
			}
			if (!tagParser.ParseName())
			{
				return textPos;
			}
			this._currentTag = tagParser;
			return this.TextPosFromConsumed(tagParser, this.OnBeginTag());
		}

		// Token: 0x0600A272 RID: 41586 RVA: 0x0041B5C4 File Offset: 0x004197C4
		private int ProcessEndTag(int textPos)
		{
			TagParser tagParser = new TagParser(this._pageText, textPos, this.IgnoreDuplicateAttributes);
			if (!tagParser.IsValidTag || !tagParser.IsEndTag)
			{
				return textPos;
			}
			if (!tagParser.ParseName())
			{
				return textPos;
			}
			this._currentTag = tagParser;
			return this.TextPosFromConsumed(tagParser, this.OnEndTag());
		}

		// Token: 0x0600A273 RID: 41587 RVA: 0x0041B614 File Offset: 0x00419814
		private int TextPosFromConsumed(TagParser tagParser, bool consumed)
		{
			if (!consumed)
			{
				return tagParser.StartPos;
			}
			return tagParser.EndPos + 1;
		}

		// Token: 0x0600A274 RID: 41588
		protected abstract bool OnAspComment();

		// Token: 0x0600A275 RID: 41589
		protected abstract bool OnPageDirective();

		// Token: 0x0600A276 RID: 41590
		protected abstract bool OnMasterDirective();

		// Token: 0x0600A277 RID: 41591
		protected abstract bool OnUnknownDirective();

		// Token: 0x0600A278 RID: 41592 RVA: 0x0041B628 File Offset: 0x00419828
		protected virtual bool OnBadDirective()
		{
			throw new WebPartPageUserException(SPResource.GetString("BadAspx", new object[0]));
		}

		// Token: 0x0600A279 RID: 41593 RVA: 0x0041B63F File Offset: 0x0041983F
		protected virtual int OnInvalidASPBlock(int textPos)
		{
			return textPos;
		}

		// Token: 0x0600A27A RID: 41594
		protected abstract bool OnRegisterDirective();

		// Token: 0x0600A27B RID: 41595 RVA: 0x0041B642 File Offset: 0x00419842
		protected virtual bool OnScriptTag()
		{
			throw new WebPartPageUserException(SPResource.GetString("NoServerScriptAllowed", new object[0]));
		}

		// Token: 0x0600A27C RID: 41596 RVA: 0x0041B65C File Offset: 0x0041985C
		protected virtual bool OnBeginTag()
		{
			TagParser currentTag = this.CurrentTag;
			Control control = null;
			if (currentTag.ContainsRunAt && !currentTag.ParseAttributes())
			{
				throw new WebPartPageUserException(SPResource.GetString("BadAspx", new object[0]));
			}
			if (!currentTag.ContainsRunAt || string.Compare((string)currentTag.Attributes["runat"], "server", true) != 0)
			{
				if (!this.StackIsEmpty)
				{
					StackEntry stackTop = this.StackTop;
					if (currentTag.CompareName(stackTop.tagParser.Name) == 0)
					{
						stackTop.repeatCount++;
					}
				}
				return false;
			}
			if (currentTag.CompareName("script") == 0)
			{
				return this.OnScriptTag();
			}
			Type type = this.ObtainControlType(currentTag.Name, currentTag.Attributes);
			if (type != null && ++this._serverControlsCount > this._currentServerControlsMax)
			{
				throw new MaxServerControlsExceededException(SPResource.GetString("TooManyServerControls", new object[0]));
			}
			if (this.OnBeforeCreateInstance(type))
			{
				bool flag = false;
				if (type != null)
				{
					if (this._getControlUsingAspNetParser && (!type.IsSubclassOf(typeof(WebPart)) || SPWebPartManager.GetEffectiveWebPartType(type, SerializationTarget.Designer) == EffectiveWebPartType.AspNet || this.ChildrenAsPropertiesSet(type)))
					{
						flag = true;
						control = PlaceHolderAspNetMarkupControl.GetPlaceHolderControl();
					}
					else
					{
						control = this.CreateInstanceOfType(type, currentTag);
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
					throw new WebPartPageUserException(SPResource.GetString("BadControl", new object[] { currentTag.Name }));
				}
				bool flag2 = !currentTag.IsEmpty;
				if (flag2 && control is HtmlControl && !(control is HtmlContainerControl))
				{
					flag2 = false;
				}
				if (flag2)
				{
					this.PushControl(control, currentTag, flag);
				}
				else
				{
					this.AddControl(control, currentTag, flag, null);
				}
			}
			return true;
		}

		// Token: 0x0600A27D RID: 41597 RVA: 0x0041B858 File Offset: 0x00419A58
		protected virtual bool OnEndTag()
		{
			if (this.StackIsEmpty)
			{
				return false;
			}
			StackEntry stackTop = this.StackTop;
			if (stackTop.tagParser.CompareName(this.CurrentTag) != 0)
			{
				return false;
			}
			if (stackTop.repeatCount > 0)
			{
				stackTop.repeatCount--;
				return false;
			}
			if (this.ShouldProcessCurrentLiteralOnEndTag())
			{
				this.ProcessCurrentLiteral();
			}
			stackTop.tagParser.MatchingTag = this.CurrentTag;
			this.CurrentTag.MatchingTag = stackTop.tagParser;
			if (!this.StackIsEmpty)
			{
				this.PopControl();
			}
			this.AddControl(stackTop.control, stackTop.tagParser, stackTop.useAspNetToParseMarkup, stackTop.DefaultPropertyChildTag);
			return true;
		}

		// Token: 0x0600A27E RID: 41598 RVA: 0x0041B902 File Offset: 0x00419B02
		protected virtual bool ShouldProcessCurrentLiteralOnEndTag()
		{
			return true;
		}

		// Token: 0x0600A27F RID: 41599 RVA: 0x0041B905 File Offset: 0x00419B05
		protected virtual void OnEndOfFile()
		{
			if (!this.StackIsEmpty)
			{
				throw new WebPartPageUserException(SPResource.GetString("BadAspx", new object[0]));
			}
		}

		// Token: 0x0600A280 RID: 41600 RVA: 0x0041B925 File Offset: 0x00419B25
		protected virtual bool OnBeforeCreateInstance(Type t)
		{
			return true;
		}

		// Token: 0x0600A281 RID: 41601 RVA: 0x0041B928 File Offset: 0x00419B28
		private Control CreateInstanceOfType(Type type, TagParser tagParser)
		{
			Control control = SafeControls.SafeControl.CreateControl(this._spWeb, this._pageUri, type);
			this.ProcessCurrentLiteral();
			tagParser.Attributes.Remove("runat");
			if (control is WebPartZone)
			{
				string text = tagParser.Attributes["ID"] as string;
				if (text == null || text.Length < 1)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("NoIDForWebPartZone"));
				}
			}
			SafeControls.SafeControl.ApplyAttributes(control, tagParser.Attributes);
			return control;
		}

		// Token: 0x0600A282 RID: 41602 RVA: 0x0041B9A8 File Offset: 0x00419BA8
		protected virtual void PushControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup)
		{
			StackEntry stackEntry = new StackEntry(control, beginTag);
			if (useAspNetToParseMarkup || (!this.StackIsEmpty && this.StackTop.useAspNetToParseMarkup))
			{
				stackEntry.useAspNetToParseMarkup = true;
			}
			this._serverControlStack.Push(stackEntry);
		}

		// Token: 0x0600A283 RID: 41603 RVA: 0x0041B9E8 File Offset: 0x00419BE8
		private Control PopControl()
		{
			this._lastStackEntry = this.StackTop;
			return ((StackEntry)this._serverControlStack.Pop()).control;
		}

		// Token: 0x0600A284 RID: 41604 RVA: 0x0041BA0C File Offset: 0x00419C0C
		protected virtual void AddControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup, TagParser childTag)
		{
			if (!this.StackIsEmpty)
			{
				StackEntry stackTop = this.StackTop;
				Control control2 = stackTop.control;
				((IParserAccessor)control2).AddParsedSubObject(control);
				return;
			}
			this.AddControlToPage(control);
		}

		// Token: 0x0600A285 RID: 41605 RVA: 0x0041BA3E File Offset: 0x00419C3E
		protected virtual void AddControlToPage(Control control)
		{
		}

		// Token: 0x0600A286 RID: 41606 RVA: 0x0041BA40 File Offset: 0x00419C40
		internal static void RegisterTagPrefixes(ListDictionary listPrefixes, IServerDocumentDesigner documentDesigner, ref int lastRegisteredPos)
		{
			DictionaryEntry[] array = new DictionaryEntry[listPrefixes.Count];
			listPrefixes.CopyTo(array, 0);
			int i = lastRegisteredPos;
			while (i < array.Length)
			{
				string text = (string)array[i].Key;
				int num = text.IndexOf(':');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				if (string.Compare(text, "asp", true, CultureInfo.InvariantCulture) != 0)
				{
					RegisterDirectiveSuffix registerDirectiveSuffix = (RegisterDirectiveSuffix)array[i].Value;
					PageParser.AddRegisterDirectives(documentDesigner, text, registerDirectiveSuffix);
				}
				i++;
				lastRegisteredPos++;
			}
		}

		// Token: 0x0600A287 RID: 41607 RVA: 0x0041BAD0 File Offset: 0x00419CD0
		internal static void AddRegisterDirectives(IServerDocumentDesigner documentDesigner, string tagPrefix, RegisterDirectiveSuffix suffix)
		{
			if (suffix is AssemblyNamespace)
			{
				documentDesigner.AddCustomControlRegisterDirective(tagPrefix, ((AssemblyNamespace)suffix).Namespace, ((AssemblyNamespace)suffix).AssemblyName);
				return;
			}
			documentDesigner.AddUserControlRegisterDirective(tagPrefix, ((TagNameSrc)suffix).TagName, ((TagNameSrc)suffix).Src);
		}

		// Token: 0x0600A288 RID: 41608 RVA: 0x0041BB20 File Offset: 0x00419D20
		internal static IServerDocumentDesigner CreateAndInitializeDocumentDesigner(string pageUrl, SPWeb web, string contextUrl, List<RegisterDirectiveData> registerDirectiveDataList, MarkupOption markupOption, IServerWebApplication webApplication)
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(new ReflectionPermission(ReflectionPermissionFlag.MemberAccess));
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode | SecurityPermissionFlag.ControlEvidence | SecurityPermissionFlag.ControlPolicy | SecurityPermissionFlag.ControlPrincipal));
			permissionSet.AddPermission(new FileIOPermission(PermissionState.None)
			{
				AllFiles = FileIOPermissionAccess.PathDiscovery
			});
			permissionSet.Assert();
			IServerDocumentDesigner serverDocumentDesigner;
			try
			{
				serverDocumentDesigner = ServerDocumentDesignerFactory.CreateDocumentDesigner(pageUrl, web.Url, contextUrl, webApplication);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (markupOption.ShouldGetPreview())
			{
				serverDocumentDesigner.IncludeDesignerAttributes = true;
			}
			else
			{
				serverDocumentDesigner.IncludeDesignerAttributes = false;
			}
			SPPageParserNativeProvider.AddAssemblyReferences(web, serverDocumentDesigner);
			if (registerDirectiveDataList != null && registerDirectiveDataList.Count > 0)
			{
				foreach (RegisterDirectiveData registerDirectiveData in registerDirectiveDataList)
				{
					PageParser.AddRegisterDirectives(serverDocumentDesigner, registerDirectiveData.TagPrefix, registerDirectiveData.RegisterDirectiveSuffix);
				}
			}
			return serverDocumentDesigner;
		}

		// Token: 0x0600A289 RID: 41609 RVA: 0x0041BC0C File Offset: 0x00419E0C
		protected string GetVSMarkup(TagParser beginTag)
		{
			return this._pageText.Substring(beginTag.StartPos, this.CurrentTag.EndPos - beginTag.StartPos + 1);
		}

		// Token: 0x0600A28A RID: 41610 RVA: 0x0041BC34 File Offset: 0x00419E34
		protected Control ParseVSAttributeMarkupAsControl(TagParser beginTag, SPWebPartManager manager)
		{
			Control control = null;
			string vsmarkup = this.GetVSMarkup(beginTag);
			if (this.LastRegisteredPrefixPosParsing < this._listPrefixes.Count)
			{
				PageParser.RegisterTagPrefixes(this._listPrefixes, this._parsingDocumentDesigner, ref this.LastRegisteredPrefixPosParsing);
			}
			string text = null;
			Exception ex = null;
			try
			{
				EditingPageParser.VerifyControlOnSafeList(vsmarkup, null, this._spWeb, true, false);
			}
			catch (SafeControls.UnsafeControlException ex2)
			{
				ULS.SendTraceTag(539068486U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ParseVSAttributeMarkupAsControl catch exception on VerifyControlOnSafeList Exception: {0}", new object[] { ex2 });
			}
			try
			{
				using (new AllowUnsafeControlsOverride())
				{
					control = this._parsingDocumentDesigner.ParseControl(vsmarkup);
				}
			}
			catch (SafeControls.UnsafeControlException ex3)
			{
				ex = ex3;
				text = ex3.Message;
			}
			catch (Exception ex4)
			{
				ex = ex4;
				text = WebPartPageResource.GetString("WebPartMarkupNotDeserialized");
			}
			if (control == null && text == null)
			{
				text = WebPartPageResource.GetString("WebPartMarkupNotDeserialized");
			}
			if (text != null)
			{
				control = new ErrorWebPart(manager, null, ex, true, text);
			}
			return control;
		}

		// Token: 0x0600A28B RID: 41611 RVA: 0x0041BD50 File Offset: 0x00419F50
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

		// Token: 0x0600A28C RID: 41612 RVA: 0x0041BDC4 File Offset: 0x00419FC4
		internal static RegisterDirectiveSuffix CreateRegisterDirectiveSuffix(string ns, string assembly, string tagName, string src, Uri pageUri)
		{
			RegisterDirectiveSuffix registerDirectiveSuffix = null;
			if (tagName != null && src != null)
			{
				registerDirectiveSuffix = new TagNameSrc(tagName, src);
			}
			else
			{
				try
				{
					registerDirectiveSuffix = new AssemblyNamespace(assembly, ns, true);
				}
				catch (FileNotFoundException)
				{
					throw new WebPartPageUserException(SPResource.GetString("RegisterDirectiveFileNotFound", new object[] { assembly }));
				}
				catch (FileLoadException)
				{
					throw new WebPartPageUserException(SPResource.GetString("RegisterDirectiveFileNotFound", new object[] { assembly }));
				}
			}
			return registerDirectiveSuffix;
		}

		// Token: 0x0600A28D RID: 41613 RVA: 0x0041BE48 File Offset: 0x0041A048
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
			if (tagPrefix == null || tagPrefix.Length == 0 || PageParser.ContainsWhiteSpace(tagPrefix))
			{
				throw new WebPartPageUserException(SPResource.GetString("RegisterDirective", new object[0]));
			}
			foreach (object obj in attribs.Keys)
			{
				string text5 = (string)obj;
				string text6;
				if ((text6 = text5.ToLower(CultureInfo.InvariantCulture)) == null || (!(text6 == "assembly") && !(text6 == "tagprefix") && !(text6 == "namespace") && !(text6 == "tagname") && !(text6 == "src")))
				{
					throw new WebPartPageUserException(SPResource.GetString("UnknownDirectiveOrAttributes", new object[0]));
				}
			}
			bool flag = false;
			if (tagPrefix != null && ((text2 == null && text == null && !string.IsNullOrWhiteSpace(text3) && !string.IsNullOrWhiteSpace(text4)) || (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrEmpty(text) && text3 == null && text4 == null)))
			{
				flag = true;
			}
			if (!flag)
			{
				throw new WebPartPageUserException(SPResource.GetString("RegisterDirective", new object[0]));
			}
			return PageParser.CreateRegisterDirectiveSuffix(text2, text, text3, text4, pageUri);
		}

		// Token: 0x0600A28E RID: 41614 RVA: 0x0041C04C File Offset: 0x0041A24C
		protected void AddRegisterDirective(TagParser tagParser)
		{
			IDictionary attributes = tagParser.Attributes;
			string text = null;
			RegisterDirectiveSuffix registerDirectiveSuffix = PageParser.GetRegisterDirectiveSuffix(attributes, this._pageUri, ref text);
			if (this._listPrefixes.Count >= PageParser.RegisterDirectivesMax)
			{
				throw new WebPartPageUserException(SPResource.GetString("TooManyRegisterDirectives", new object[0]));
			}
			try
			{
				if (!(registerDirectiveSuffix is AssemblyNamespace) && this._listPrefixes.Contains(text))
				{
					string text2 = text + ":" + ((TagNameSrc)registerDirectiveSuffix).TagName;
					if (!this._userControlPrefixes.Contains(text2))
					{
						this._userControlPrefixes.Add(text2, registerDirectiveSuffix);
					}
				}
				else
				{
					this._listPrefixes.Add(text, registerDirectiveSuffix);
				}
				if (this._stsPrefix == null && registerDirectiveSuffix is AssemblyNamespace && string.Compare(((AssemblyNamespace)registerDirectiveSuffix).Namespace, "Microsoft.SharePoint.WebPartPages", true, CultureInfo.InvariantCulture) == 0)
				{
					this._stsPrefix = text;
				}
			}
			catch (ArgumentException)
			{
				throw new WebPartPageUserException(SPResource.GetString("RegisterDirectiveDuplicatePrefix", new object[] { text }));
			}
		}

		// Token: 0x0600A28F RID: 41615 RVA: 0x0041C158 File Offset: 0x0041A358
		protected Type ObtainControlType(string tagName, IDictionary attributeBag)
		{
			int num = tagName.IndexOf(':');
			if (num < 0)
			{
				return this.ObtainHtmlControlType(tagName, attributeBag);
			}
			string text = tagName.Substring(0, num);
			string text2 = tagName.Substring(num + 1);
			object obj = this._listPrefixes[text];
			if (obj == null)
			{
				return null;
			}
			if (obj is AssemblyNamespace)
			{
				AssemblyNamespace assemblyNamespace = (AssemblyNamespace)obj;
				return PageParser.GetControlType(assemblyNamespace.Assembly, assemblyNamespace.GetTypeName(text2), false);
			}
			return PageParser.UserControlType;
		}

		// Token: 0x0600A290 RID: 41616 RVA: 0x0041C1CC File Offset: 0x0041A3CC
		internal static Type GetControlType(string assemblyQualifiedName, string typeFullName, bool throwOnTypeNotFound)
		{
			Assembly assembly = SPAssemblyLoader.Load(assemblyQualifiedName);
			return PageParser.GetControlType(assembly, typeFullName, throwOnTypeNotFound);
		}

		// Token: 0x0600A291 RID: 41617 RVA: 0x0041C1E8 File Offset: 0x0041A3E8
		internal static Type GetControlType(Assembly assembly, string typeFullName, bool throwOnTypeNotFound)
		{
			if (PageParser._tagMappings == null)
			{
				Dictionary<Type, Type> dictionary = new Dictionary<Type, Type>();
				PagesSection pagesSection = ConfigurationManager.GetSection("system.web/pages") as PagesSection;
				if (pagesSection != null)
				{
					TagMapCollection tagMapping = pagesSection.TagMapping;
					if (tagMapping != null && tagMapping.Count > 0)
					{
						foreach (object obj in tagMapping)
						{
							TagMapInfo tagMapInfo = (TagMapInfo)obj;
							Type type = BuildManager.GetType(tagMapInfo.TagType, false, false);
							Type type2 = BuildManager.GetType(tagMapInfo.MappedTagType, false, false);
							if (null != type && null != type2)
							{
								dictionary.Add(type, type2);
							}
							else if (null == type)
							{
								ULS.SendTraceTag(959473780U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping tagType {0}:{1}.", new object[]
								{
									string.Empty,
									tagMapInfo.TagType
								});
							}
							else
							{
								ULS.SendTraceTag(959473781U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to GetType for TagMapping mappedTagType {0}.", new object[] { tagMapInfo.MappedTagType });
							}
						}
					}
				}
				PageParser._tagMappings = dictionary;
			}
			Type type3 = assembly.GetType(typeFullName, throwOnTypeNotFound, true);
			Type type4;
			if (null != type3 && PageParser._tagMappings.TryGetValue(type3, out type4))
			{
				type3 = type4;
			}
			return type3;
		}

		// Token: 0x0600A292 RID: 41618 RVA: 0x0041C35C File Offset: 0x0041A55C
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

		// Token: 0x0600A293 RID: 41619 RVA: 0x0041C394 File Offset: 0x0041A594
		private Type ObtainHtmlControlTypeInput(IDictionary attributeBag)
		{
			bool flag = true;
			string text = (string)attributeBag["type"];
			if (text == null)
			{
				return typeof(HtmlInputText);
			}
			string text2;
			if ((text2 = text.ToLower()) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a07f-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a07f-1 = new Dictionary<string, int>(10)
					{
						{ "button", 0 },
						{ "submit", 1 },
						{ "reset", 2 },
						{ "image", 3 },
						{ "checkbox", 4 },
						{ "radio", 5 },
						{ "hidden", 6 },
						{ "file", 7 },
						{ "password", 8 },
						{ "text", 9 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600a07f-1.TryGetValue(text2, out num))
				{
					Type type;
					switch (num)
					{
					case 0:
						type = typeof(HtmlInputButton);
						break;
					case 1:
					case 2:
						flag = false;
						type = typeof(HtmlInputButton);
						break;
					case 3:
						type = typeof(HtmlInputImage);
						break;
					case 4:
						type = typeof(HtmlInputCheckBox);
						break;
					case 5:
						type = typeof(HtmlInputRadioButton);
						break;
					case 6:
						type = typeof(HtmlInputHidden);
						break;
					case 7:
						type = typeof(HtmlInputFile);
						break;
					case 8:
						flag = false;
						type = typeof(HtmlInputText);
						break;
					case 9:
						type = typeof(HtmlInputText);
						break;
					default:
						goto IL_0184;
					}
					if (flag)
					{
						attributeBag.Remove("type");
					}
					return type;
				}
			}
			IL_0184:
			throw new WebPartPageUserException(SPResource.GetString("InvalidInput", new object[0]));
		}

		// Token: 0x0600A294 RID: 41620 RVA: 0x0041C54C File Offset: 0x0041A74C
		private bool ChildrenAsPropertiesSet(Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(ParseChildrenAttribute), true);
			if (customAttributes.Length != 0)
			{
				ParseChildrenAttribute parseChildrenAttribute = customAttributes[0] as ParseChildrenAttribute;
				return parseChildrenAttribute.ChildrenAsProperties;
			}
			return false;
		}

		// Token: 0x0600A295 RID: 41621 RVA: 0x0041C584 File Offset: 0x0041A784
		private Type ObtainHtmlControlType(string tagName, IDictionary attributeBag)
		{
			string text;
			switch (text = tagName.ToLower())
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
				return this.ObtainHtmlControlTypeInput(attributeBag);
			}
			return typeof(HtmlGenericControl);
		}

		// Token: 0x04005D3E RID: 23870
		private const string ASSEMBLY = "assembly";

		// Token: 0x04005D3F RID: 23871
		private const string TAGPREFIX = "tagprefix";

		// Token: 0x04005D40 RID: 23872
		private const string NAMESPACE = "namespace";

		// Token: 0x04005D41 RID: 23873
		private const string TAGNAME = "tagname";

		// Token: 0x04005D42 RID: 23874
		private const string SRC = "src";

		// Token: 0x04005D43 RID: 23875
		private static AssemblyNamespace _assemblyNamespaceHtmlControls;

		// Token: 0x04005D44 RID: 23876
		private static AssemblyNamespace _assemblyNamespaceWebControls;

		// Token: 0x04005D45 RID: 23877
		private static readonly int RegisterDirectivesMax = 50;

		// Token: 0x04005D46 RID: 23878
		internal static WebPartPageUserException ConfigException;

		// Token: 0x04005D47 RID: 23879
		private static Dictionary<Type, Type> _tagMappings;

		// Token: 0x04005D48 RID: 23880
		protected bool _getControlUsingAspNetParser;

		// Token: 0x04005D49 RID: 23881
		protected int _currentServerControlsMax = SafeModeSettings.SafeModeDefaults.MaxControls;

		// Token: 0x04005D4A RID: 23882
		protected Uri _pageUri;

		// Token: 0x04005D4B RID: 23883
		protected string _pageText;

		// Token: 0x04005D4C RID: 23884
		protected SPWeb _spWeb;

		// Token: 0x04005D4D RID: 23885
		protected Stack _serverControlStack;

		// Token: 0x04005D4E RID: 23886
		protected ListDictionary _listPrefixes;

		// Token: 0x04005D4F RID: 23887
		protected ListDictionary _userControlPrefixes;

		// Token: 0x04005D50 RID: 23888
		protected IServerDocumentDesigner _parsingDocumentDesigner;

		// Token: 0x04005D51 RID: 23889
		protected int LastRegisteredPrefixPosParsing;

		// Token: 0x04005D52 RID: 23890
		protected int LastUserControlPrefixPosParsing;

		// Token: 0x04005D53 RID: 23891
		private TagParser _currentTag;

		// Token: 0x04005D54 RID: 23892
		internal int _curTagPosition;

		// Token: 0x04005D55 RID: 23893
		private int _anchorPos;

		// Token: 0x04005D56 RID: 23894
		private int _serverControlsCount;

		// Token: 0x04005D57 RID: 23895
		protected StackEntry _lastStackEntry;

		// Token: 0x04005D58 RID: 23896
		protected string _stsPrefix;

		// Token: 0x04005D59 RID: 23897
		protected static Type ZoneType = typeof(WebPartZone);

		// Token: 0x04005D5A RID: 23898
		protected static Type ThemeType = typeof(Theme);

		// Token: 0x04005D5B RID: 23899
		protected static Type UserControlType = typeof(UserControl);
	}
}
