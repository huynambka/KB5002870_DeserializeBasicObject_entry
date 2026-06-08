using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002434 RID: 9268
	[ToolboxData("<{0}:ScriptLink runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ScriptLink : SPControl
	{
		// Token: 0x17006D67 RID: 28007
		// (get) Token: 0x06016C99 RID: 93337 RVA: 0x008B2464 File Offset: 0x008B0664
		// (set) Token: 0x06016C9A RID: 93338 RVA: 0x008B246C File Offset: 0x008B066C
		internal bool NoRenderAxdScripts { get; set; }

		// Token: 0x17006D68 RID: 28008
		// (get) Token: 0x06016C9B RID: 93339 RVA: 0x008B2475 File Offset: 0x008B0675
		// (set) Token: 0x06016C9C RID: 93340 RVA: 0x008B247D File Offset: 0x008B067D
		internal bool RenderJSLinkScript { get; set; }

		// Token: 0x17006D69 RID: 28009
		// (get) Token: 0x06016C9D RID: 93341 RVA: 0x008B2486 File Offset: 0x008B0686
		// (set) Token: 0x06016C9E RID: 93342 RVA: 0x008B248E File Offset: 0x008B068E
		public string Name
		{
			get
			{
				return this.m_strName;
			}
			set
			{
				this.m_strName = value;
				if (this.m_LocalizableCompatibilityCheckDelayed)
				{
					ScriptLink.AssertLocalizableCompatibility(this.m_strName, this.Localizable);
				}
			}
		}

		// Token: 0x17006D6A RID: 28010
		// (get) Token: 0x06016C9F RID: 93343 RVA: 0x008B24B0 File Offset: 0x008B06B0
		// (set) Token: 0x06016CA0 RID: 93344 RVA: 0x008B24B8 File Offset: 0x008B06B8
		public bool Localizable
		{
			get
			{
				return this.m_localizable;
			}
			set
			{
				this.m_localizable = value;
				if (string.IsNullOrEmpty(this.Name))
				{
					this.m_LocalizableCompatibilityCheckDelayed = true;
					return;
				}
				ScriptLink.AssertLocalizableCompatibility(this.Name, value);
			}
		}

		// Token: 0x17006D6B RID: 28011
		// (get) Token: 0x06016CA1 RID: 93345 RVA: 0x008B24E2 File Offset: 0x008B06E2
		// (set) Token: 0x06016CA2 RID: 93346 RVA: 0x008B251A File Offset: 0x008B071A
		public bool ManageAxdScripts
		{
			get
			{
				return this.m_manageAxdScripts && SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.WebApplication.WebService.ManageAxdScripts;
			}
			set
			{
				this.m_manageAxdScripts = value;
			}
		}

		// Token: 0x17006D6C RID: 28012
		// (get) Token: 0x06016CA3 RID: 93347 RVA: 0x008B2523 File Offset: 0x008B0723
		// (set) Token: 0x06016CA4 RID: 93348 RVA: 0x008B252B File Offset: 0x008B072B
		public bool LoadAfterUI
		{
			get
			{
				return this.m_loadAfterUI;
			}
			set
			{
				this.m_loadAfterUI = value;
			}
		}

		// Token: 0x17006D6D RID: 28013
		// (get) Token: 0x06016CA5 RID: 93349 RVA: 0x008B2534 File Offset: 0x008B0734
		// (set) Token: 0x06016CA6 RID: 93350 RVA: 0x008B253C File Offset: 0x008B073C
		public bool Defer
		{
			get
			{
				return this.m_defer;
			}
			set
			{
				this.m_defer = value;
				this.m_deferSet = true;
			}
		}

		// Token: 0x17006D6E RID: 28014
		// (get) Token: 0x06016CA7 RID: 93351 RVA: 0x008B254C File Offset: 0x008B074C
		// (set) Token: 0x06016CA8 RID: 93352 RVA: 0x008B2554 File Offset: 0x008B0754
		public bool OnDemand
		{
			get
			{
				return this.m_ondemand;
			}
			set
			{
				this.m_ondemand = value;
			}
		}

		// Token: 0x17006D6F RID: 28015
		// (get) Token: 0x06016CA9 RID: 93353 RVA: 0x008B255D File Offset: 0x008B075D
		// (set) Token: 0x06016CAA RID: 93354 RVA: 0x008B2565 File Offset: 0x008B0765
		public string Language
		{
			get
			{
				return this.m_language;
			}
			set
			{
				this.m_language = value;
			}
		}

		// Token: 0x17006D70 RID: 28016
		// (get) Token: 0x06016CAB RID: 93355 RVA: 0x008B256E File Offset: 0x008B076E
		// (set) Token: 0x06016CAC RID: 93356 RVA: 0x008B2576 File Offset: 0x008B0776
		public string UIVersion
		{
			get
			{
				return this.m_UIVersion;
			}
			set
			{
				this.m_UIVersion = value;
			}
		}

		// Token: 0x17006D71 RID: 28017
		// (get) Token: 0x06016CAD RID: 93357 RVA: 0x008B257F File Offset: 0x008B077F
		// (set) Token: 0x06016CAE RID: 93358 RVA: 0x008B2587 File Offset: 0x008B0787
		public bool EnableCustomActions
		{
			get
			{
				return this.m_enableCustomActions;
			}
			set
			{
				this.m_enableCustomActions = value;
			}
		}

		// Token: 0x17006D72 RID: 28018
		// (get) Token: 0x06016CAF RID: 93359 RVA: 0x008B2590 File Offset: 0x008B0790
		// (set) Token: 0x06016CB0 RID: 93360 RVA: 0x008B25CE File Offset: 0x008B07CE
		public static bool EnableScriptGlobalization
		{
			get
			{
				bool? flag = HttpContext.Current.Items["sp-scriptlinkglobalization"] as bool?;
				return flag != null && flag.Value;
			}
			set
			{
				HttpContext.Current.Items["sp-scriptlinkglobalization"] = value;
			}
		}

		// Token: 0x06016CB1 RID: 93361 RVA: 0x008B25EA File Offset: 0x008B07EA
		public static void Register(Page page, string name, bool localizable)
		{
			ScriptLink.Register(null, null, page, name, localizable, false);
		}

		// Token: 0x06016CB2 RID: 93362 RVA: 0x008B25F7 File Offset: 0x008B07F7
		public static void Register(Control ctrl, Page page, string name, bool localizable)
		{
			ScriptLink.Register(null, ctrl, page, name, localizable, false);
		}

		// Token: 0x06016CB3 RID: 93363 RVA: 0x008B2604 File Offset: 0x008B0804
		public static void Register(Page page, string name, bool localizable, bool defer)
		{
			ScriptLink.Register(null, null, page, name, localizable, defer);
		}

		// Token: 0x06016CB4 RID: 93364 RVA: 0x008B2611 File Offset: 0x008B0811
		public static void Register(Control ctrl, Page page, string name, bool localizable, bool defer)
		{
			ScriptLink.Register(null, ctrl, page, name, localizable, defer);
		}

		// Token: 0x06016CB5 RID: 93365 RVA: 0x008B261F File Offset: 0x008B081F
		public static void Register(string uiVersion, Page page, string name, bool localizable)
		{
			ScriptLink.Register(null, page, name, localizable, false, "javascript", uiVersion);
		}

		// Token: 0x06016CB6 RID: 93366 RVA: 0x008B2631 File Offset: 0x008B0831
		public static void Register(string uiVersion, Control ctrl, Page page, string name, bool localizable)
		{
			ScriptLink.Register(ctrl, page, name, localizable, false, "javascript", uiVersion);
		}

		// Token: 0x06016CB7 RID: 93367 RVA: 0x008B2644 File Offset: 0x008B0844
		public static void Register(string uiVersion, Page page, string name, bool localizable, bool defer)
		{
			ScriptLink.Register(null, page, name, localizable, defer, "javascript", uiVersion);
		}

		// Token: 0x06016CB8 RID: 93368 RVA: 0x008B2657 File Offset: 0x008B0857
		public static void Register(string uiVersion, Control ctrl, Page page, string name, bool localizable, bool defer)
		{
			ScriptLink.Register(ctrl, page, name, localizable, defer, "javascript", uiVersion);
		}

		// Token: 0x06016CB9 RID: 93369 RVA: 0x008B266C File Offset: 0x008B086C
		internal static List<ScriptLink.ScriptLinkInfo> GetScriptLinks()
		{
			List<ScriptLink.ScriptLinkInfo> list = HttpContext.Current.Items["sp-scriptlinks"] as List<ScriptLink.ScriptLinkInfo>;
			if (list == null)
			{
				list = new List<ScriptLink.ScriptLinkInfo>();
				HttpContext.Current.Items["sp-scriptlinks"] = list;
			}
			return list;
		}

		// Token: 0x06016CBA RID: 93370 RVA: 0x008B26B4 File Offset: 0x008B08B4
		private static List<ScriptReference> GetAxdReferences()
		{
			List<ScriptReference> list = HttpContext.Current.Items["sp-axdreferences"] as List<ScriptReference>;
			if (list == null)
			{
				list = new List<ScriptReference>();
				HttpContext.Current.Items["sp-axdreferences"] = list;
			}
			return list;
		}

		// Token: 0x06016CBB RID: 93371 RVA: 0x008B26FC File Offset: 0x008B08FC
		private static Dictionary<string, ScriptLink.ScriptLinkInfo> GetScriptLinkDict()
		{
			Dictionary<string, ScriptLink.ScriptLinkInfo> dictionary = HttpContext.Current.Items["sp-scriptlinkdict"] as Dictionary<string, ScriptLink.ScriptLinkInfo>;
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, ScriptLink.ScriptLinkInfo>(StringComparer.OrdinalIgnoreCase);
				HttpContext.Current.Items["sp-scriptlinkdict"] = dictionary;
			}
			return dictionary;
		}

		// Token: 0x06016CBC RID: 93372 RVA: 0x008B2748 File Offset: 0x008B0948
		private static List<string> GetProcessingScriptLinkList()
		{
			List<string> list = HttpContext.Current.Items["sp-procscriptlinkdict"] as List<string>;
			if (list == null)
			{
				list = new List<string>();
				HttpContext.Current.Items["sp-procscriptlinkdict"] = list;
			}
			return list;
		}

		// Token: 0x06016CBD RID: 93373 RVA: 0x008B278E File Offset: 0x008B098E
		internal static bool IsRegistered(string name, bool localizable, bool defer)
		{
			return ScriptLink.GetRegisteredScriptLink(name, localizable, defer) != null;
		}

		// Token: 0x06016CBE RID: 93374 RVA: 0x008B27A0 File Offset: 0x008B09A0
		private static ScriptLink.ScriptLinkInfo GetRegisteredScriptLink(string name, bool localizable, bool defer)
		{
			Dictionary<string, ScriptLink.ScriptLinkInfo> scriptLinkDict = ScriptLink.GetScriptLinkDict();
			string keyName = ScriptLink.ScriptLinkInfo.GetKeyName(ScriptLink.ExtractFilename(name), localizable);
			IEnumerable<string> enumerable = ScriptLink.ExtractSections(name);
			ScriptLink.ScriptLinkInfo scriptLinkInfo;
			if (scriptLinkDict.TryGetValue(keyName, out scriptLinkInfo) && scriptLinkInfo.Defer == defer && scriptLinkInfo.Sections.Intersect<string>(enumerable).Count<string>() == enumerable.Count<string>())
			{
				return scriptLinkInfo;
			}
			return null;
		}

		// Token: 0x06016CBF RID: 93375 RVA: 0x008B27F7 File Offset: 0x008B09F7
		private static string ExtractFilename(string name)
		{
			if (string.IsNullOrEmpty(name) || !SPUtility.IsScriptResourceReference(name))
			{
				return name;
			}
			return SPUtility.GetScriptResourceReferenceFilename(name);
		}

		// Token: 0x06016CC0 RID: 93376 RVA: 0x008B2811 File Offset: 0x008B0A11
		private static IEnumerable<string> ExtractSections(string name)
		{
			if (string.IsNullOrEmpty(name) || !SPUtility.IsScriptResourceReference(name))
			{
				return new string[0];
			}
			return SPUtility.GetScriptResourceReferenceSections(name);
		}

		// Token: 0x17006D73 RID: 28019
		// (get) Token: 0x06016CC1 RID: 93377 RVA: 0x008B2830 File Offset: 0x008B0A30
		// (set) Token: 0x06016CC2 RID: 93378 RVA: 0x008B2858 File Offset: 0x008B0A58
		internal static bool IsMinimalMode
		{
			get
			{
				return HttpContext.Current.Items["sp-MinimalScriptKey"] as string == "MinimalScriptMode";
			}
			set
			{
				string text = (value ? "MinimalScriptMode" : string.Empty);
				HttpContext.Current.Items["sp-MinimalScriptKey"] = text;
			}
		}

		// Token: 0x06016CC3 RID: 93379 RVA: 0x008B288A File Offset: 0x008B0A8A
		internal static bool IsCoreRegistered()
		{
			return ScriptLink.IsCoreRegisteredDeferred(false);
		}

		// Token: 0x06016CC4 RID: 93380 RVA: 0x008B2892 File Offset: 0x008B0A92
		internal static bool IsCoreRegisteredDeferred(bool isDeferred)
		{
			return ScriptLink.IsRegistered("core.js", false, isDeferred);
		}

		// Token: 0x06016CC5 RID: 93381 RVA: 0x008B28A0 File Offset: 0x008B0AA0
		public static void RegisterCore(Page page, bool defer)
		{
			ScriptLink.RegisterCore(null, page, defer);
		}

		// Token: 0x06016CC6 RID: 93382 RVA: 0x008B28AA File Offset: 0x008B0AAA
		public static void RegisterCore(Control ctrl, Page page, bool defer)
		{
			if (defer)
			{
				ScriptLink.RegisterOnDemand(ctrl, page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
				return;
			}
			ScriptLink.Register(ctrl, page, "core.js", SPUtility.ContextCompatibilityLevel < 15, defer);
		}

		// Token: 0x06016CC7 RID: 93383 RVA: 0x008B28DC File Offset: 0x008B0ADC
		public static void Register(Page page, string name, bool localizable, bool defer, string language)
		{
			ScriptLink.Register(null, page, name, localizable, defer, false, language, null, null);
		}

		// Token: 0x06016CC8 RID: 93384 RVA: 0x008B28F8 File Offset: 0x008B0AF8
		public static void Register(Control ctrl, Page page, string name, bool localizable, bool defer, string language)
		{
			ScriptLink.Register(ctrl, page, name, localizable, defer, false, language, null, null);
		}

		// Token: 0x06016CC9 RID: 93385 RVA: 0x008B2918 File Offset: 0x008B0B18
		public static void Register(Page page, string name, bool localizable, bool defer, string language, string uiVersion)
		{
			ScriptLink.Register(null, page, name, localizable, defer, false, language, uiVersion, null);
		}

		// Token: 0x06016CCA RID: 93386 RVA: 0x008B2938 File Offset: 0x008B0B38
		public static void Register(Control ctrl, Page page, string name, bool localizable, bool defer, string language, string uiVersion)
		{
			ScriptLink.Register(ctrl, page, name, localizable, defer, false, language, uiVersion, null);
		}

		// Token: 0x06016CCB RID: 93387 RVA: 0x008B2958 File Offset: 0x008B0B58
		public static void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer)
		{
			ScriptLink.Register(null, page, name, localizable, defer, true, "javascript", null, null);
		}

		// Token: 0x06016CCC RID: 93388 RVA: 0x008B2978 File Offset: 0x008B0B78
		public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, bool defer)
		{
			ScriptLink.Register(ctrl, page, name, localizable, defer, true, "javascript", null, null);
		}

		// Token: 0x06016CCD RID: 93389 RVA: 0x008B2998 File Offset: 0x008B0B98
		public static void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer, string uiVersion)
		{
			ScriptLink.Register(null, page, name, localizable, defer, true, "javascript", uiVersion, null);
		}

		// Token: 0x06016CCE RID: 93390 RVA: 0x008B29B8 File Offset: 0x008B0BB8
		public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, bool defer, string uiVersion)
		{
			ScriptLink.Register(ctrl, page, name, localizable, defer, true, "javascript", uiVersion, null);
		}

		// Token: 0x06016CCF RID: 93391 RVA: 0x008B29DC File Offset: 0x008B0BDC
		public static void RegisterScriptAfterUI(Page page, string name, bool localizable, bool defer, string uiVersion, string ctag)
		{
			ScriptLink.Register(null, page, name, localizable, defer, true, "javascript", uiVersion, ctag);
		}

		// Token: 0x06016CD0 RID: 93392 RVA: 0x008B2A00 File Offset: 0x008B0C00
		public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, bool defer, string uiVersion, string ctag)
		{
			ScriptLink.Register(ctrl, page, name, localizable, defer, true, "javascript", uiVersion, ctag);
		}

		// Token: 0x06016CD1 RID: 93393 RVA: 0x008B2A22 File Offset: 0x008B0C22
		public static void RegisterScriptAfterUI(Page page, string name, bool localizable)
		{
			ScriptLink.RegisterScriptAfterUI(null, page, name, localizable, false);
		}

		// Token: 0x06016CD2 RID: 93394 RVA: 0x008B2A2E File Offset: 0x008B0C2E
		public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable)
		{
			ScriptLink.RegisterScriptAfterUI(ctrl, page, name, localizable, false);
		}

		// Token: 0x06016CD3 RID: 93395 RVA: 0x008B2A3A File Offset: 0x008B0C3A
		public static void RegisterScriptAfterUI(Page page, string name, bool localizable, string uiVersion)
		{
			ScriptLink.RegisterScriptAfterUI(null, page, name, localizable, false, uiVersion);
		}

		// Token: 0x06016CD4 RID: 93396 RVA: 0x008B2A47 File Offset: 0x008B0C47
		public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, string uiVersion)
		{
			ScriptLink.RegisterScriptAfterUI(ctrl, page, name, localizable, false, uiVersion);
		}

		// Token: 0x06016CD5 RID: 93397 RVA: 0x008B2A55 File Offset: 0x008B0C55
		public static void RegisterScriptAfterUI(Page page, string name, bool localizable, string uiVersion, string ctag)
		{
			ScriptLink.RegisterScriptAfterUI(null, page, name, localizable, false, uiVersion, ctag);
		}

		// Token: 0x06016CD6 RID: 93398 RVA: 0x008B2A64 File Offset: 0x008B0C64
		public static void RegisterScriptAfterUI(Control ctrl, Page page, string name, bool localizable, string uiVersion, string ctag)
		{
			ScriptLink.RegisterScriptAfterUI(ctrl, page, name, localizable, false, uiVersion, ctag);
		}

		// Token: 0x06016CD7 RID: 93399 RVA: 0x008B2A74 File Offset: 0x008B0C74
		private static void Register(Control ctrl, Page page, string name, bool localizable, bool defer, bool loadAfterUI, string language, string uiVersion, string ctag = null)
		{
			if (page == null)
			{
				return;
			}
			ScriptLink.AssertLocalizableCompatibility(name, localizable);
			SPContext spcontext = SPContext.Current;
			if (spcontext != null && spcontext.Web != null)
			{
				if (SPUtility.UIVersionsAreCompatible(spcontext.Web.UIVersion, uiVersion))
				{
					if (string.IsNullOrWhiteSpace(ctag))
					{
						ScriptLink.RegisterForControl(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, false, false, false);
						return;
					}
					ScriptLink.RegisterForControlCache(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, false, false, false, ctag);
					return;
				}
			}
			else if (string.IsNullOrEmpty(uiVersion))
			{
				if (string.IsNullOrWhiteSpace(ctag))
				{
					ScriptLink.RegisterForControl(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, false, false, false);
					return;
				}
				ScriptLink.RegisterForControlCache(ctrl, page, name, localizable, defer, loadAfterUI, language, page.IsPostBack, false, false, false, ctag);
			}
		}

		// Token: 0x06016CD8 RID: 93400 RVA: 0x008B2B38 File Offset: 0x008B0D38
		internal static void RegisterForControl(Control ctrl, Page page, string name, bool localizable, bool defer, bool loadAfterUI, string language, bool injectNoDefer, bool controlRegistration, bool loadInlineLast = false, bool ignoreFileNotFound = false)
		{
			if (ctrl == null)
			{
				ctrl = page;
			}
			ScriptLink.RegisterStringsJsIfNecessary(name, page);
			if (string.Compare(name, "core.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "bform.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15, false);
				ScriptLink.RegisterOnDemand(ctrl, page, "SP.UI.Dialog.js", false);
				ScriptLink.RegisterOnDemand(ctrl, page, "SP.js", false);
			}
			if (string.Compare(name, "SP.Core.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (ScriptManager.GetCurrent(page) == null && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
				{
					page.ClientScript.RegisterClientScriptResource(typeof(ScriptManager), "MicrosoftAjax.js");
				}
				ScriptLink.SharePointClientJs_Register(page);
			}
			else if (string.Compare(name, "init.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ScriptLink.InitJs_Register(page);
			}
			else if (string.Compare(name, "SP.DateTimeUtil.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "hierarchytaskslist.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "sp.ui.reputation.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, "SP.UI.Blogs.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ScriptLink.EnableScriptGlobalization = true;
			}
			string text = null;
			bool flag = false;
			string text2 = null;
			if (!SPUtility.IsScriptResourceReference(name))
			{
				ScriptLink.ScriptDependency scriptDependency = ScriptLink.GetScriptDependency(name);
				if (scriptDependency != null)
				{
					foreach (ScriptLink.ScriptDependentFile scriptDependentFile in scriptDependency.DependentFiles)
					{
						if (string.IsNullOrEmpty(scriptDependentFile.ExpFeatureIdStr) || ((scriptDependentFile.IncludedForExpFeature || !ScriptLink.IsExpFeatureEnabled(scriptDependentFile.ExpFeatureIdStr)) && (!scriptDependentFile.IncludedForExpFeature || ScriptLink.IsExpFeatureEnabled(scriptDependentFile.ExpFeatureIdStr))))
						{
							if (scriptDependentFile.LoadDependency)
							{
								ScriptLink.RegisterForControl(ctrl, page, scriptDependentFile.Name, scriptDependentFile.Localized, defer, loadAfterUI, language, injectNoDefer, controlRegistration, loadInlineLast, false);
							}
							else
							{
								ScriptLink.RegisterOnDemand(ctrl, page, scriptDependentFile.Name, scriptDependentFile.Localized);
							}
						}
					}
					text = scriptDependency.AlternateName;
					flag = scriptDependency.IncludedForExpFeature;
					text2 = scriptDependency.ExpFeatureIdStr;
				}
			}
			if (injectNoDefer)
			{
				defer = false;
			}
			Dictionary<string, ScriptLink.ScriptLinkInfo> scriptLinkDict = ScriptLink.GetScriptLinkDict();
			if (!string.IsNullOrEmpty(name))
			{
				if (controlRegistration || HttpContext.Current.Items["sp-ScriptLinkControlRegistered"] == null)
				{
					ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(ctrl, name, localizable, defer, loadAfterUI, language, false, ignoreFileNotFound, text, flag, text2);
					string text3 = scriptLinkInfo.Key;
					if (!scriptLinkDict.ContainsKey(text3))
					{
						scriptLinkDict[text3] = scriptLinkInfo;
					}
					if (controlRegistration)
					{
						ScriptManager.RegisterClientScriptInclude(ctrl, typeof(ScriptLink), text3, scriptLinkInfo.ToScriptUrl(page));
						return;
					}
					if (loadAfterUI)
					{
						ScriptManager.RegisterStartupScript(page, typeof(ScriptLink), text3, scriptLinkInfo.ToScriptBlock(page), false);
						return;
					}
					ScriptManager.RegisterClientScriptBlock(page, typeof(ScriptLink), text3, scriptLinkInfo.ToScriptBlock(page), false);
					return;
				}
				else
				{
					ScriptLink.ScriptLinkInfo scriptLinkInfo = null;
					string text3 = ScriptLink.ScriptLinkInfo.GetKeyName(ScriptLink.ExtractFilename(name), localizable);
					if (scriptLinkDict.TryGetValue(text3, out scriptLinkInfo))
					{
						ScriptLink.LoadTimeLevel loadTimeLevel = ScriptLink.GetLoadTimeLevel(false, loadAfterUI, defer, loadInlineLast);
						ScriptLink.LoadTimeLevel loadTimeLevel2 = ScriptLink.GetLoadTimeLevel(scriptLinkInfo);
						if (loadTimeLevel < loadTimeLevel2)
						{
							scriptLinkInfo.OnDemand = false;
							scriptLinkInfo.OnDemandKey = null;
							scriptLinkInfo.Defer = defer;
							scriptLinkInfo.LoadAfterUI = loadAfterUI;
							scriptLinkInfo.LoadInlineLast = loadInlineLast;
						}
						scriptLinkInfo.AddSections(ScriptLink.ExtractSections(name));
						return;
					}
					scriptLinkInfo = new ScriptLink.ScriptLinkInfo(ctrl, name, localizable, defer, loadAfterUI, language, loadInlineLast, ignoreFileNotFound, text, flag, text2);
					scriptLinkDict[text3] = scriptLinkInfo;
					ScriptLink.GetScriptLinks().Add(scriptLinkInfo);
				}
			}
		}

		// Token: 0x06016CD9 RID: 93401 RVA: 0x008B2EA0 File Offset: 0x008B10A0
		internal static void RegisterForControlCache(Control ctrl, Page page, string name, bool localizable, bool defer, bool loadAfterUI, string language, bool injectNoDefer, bool controlRegistration, bool loadInlineLast, bool ignoreFileNotFound, string clientTag)
		{
			ScriptLink.RegisterForControl(ctrl, page, name, localizable, defer, loadAfterUI, language, injectNoDefer, controlRegistration, loadInlineLast, ignoreFileNotFound);
			if (!string.IsNullOrEmpty(clientTag))
			{
				ScriptLink.ScriptLinkInfo registeredScriptLink = ScriptLink.GetRegisteredScriptLink(name, localizable, defer);
				if (registeredScriptLink != null)
				{
					registeredScriptLink.ClientTag = clientTag;
				}
			}
		}

		// Token: 0x06016CDA RID: 93402 RVA: 0x008B2EE2 File Offset: 0x008B10E2
		private static string ConvertToDocumentWriteStatement(string scriptRef)
		{
			return "document.write('" + scriptRef.Replace("</script>", "</' + 'script>") + "');";
		}

		// Token: 0x06016CDB RID: 93403 RVA: 0x008B2F03 File Offset: 0x008B1103
		public static void RegisterOnDemand(Page page, string strFile, bool localizable)
		{
			ScriptLink.RegisterOnDemand(null, page, null, strFile, localizable);
		}

		// Token: 0x06016CDC RID: 93404 RVA: 0x008B2F0F File Offset: 0x008B110F
		public static void RegisterOnDemand(Control ctrl, Page page, string strFile, bool localizable)
		{
			ScriptLink.RegisterOnDemand(ctrl, page, null, strFile, localizable);
		}

		// Token: 0x06016CDD RID: 93405 RVA: 0x008B2F1C File Offset: 0x008B111C
		public static string BuildInteractiveOnDemandScript(string strFileKey, string strMethod, params string[] scriptSafeArgs)
		{
			string text = ScriptLink.BuildSodArgString(scriptSafeArgs);
			return string.Concat(new string[]
			{
				"EnsureScript('",
				strFileKey,
				"', TypeofFullName('",
				strMethod,
				"'), function(){",
				strMethod,
				"(",
				text.ToString(),
				");});"
			});
		}

		// Token: 0x06016CDE RID: 93406 RVA: 0x008B2F7C File Offset: 0x008B117C
		public static string BuildDelayedExecutionScript(string strFileKey, string strMethod, params string[] scriptSafeArgs)
		{
			string text = ScriptLink.BuildSodArgString(scriptSafeArgs);
			return string.Concat(new string[] { "ExecuteOrDelayUntilScriptLoaded(function(){", strMethod, "(", text, ");}, '", strFileKey, "')" });
		}

		// Token: 0x06016CDF RID: 93407 RVA: 0x008B2FC9 File Offset: 0x008B11C9
		public static void RegisterDelayedExecutionScript(Page page, string strFileKey, string scriptBlockId, string strMethod, params string[] scriptSafeArgs)
		{
			if (page != null)
			{
				SPPageContentManager.RegisterStartupScript(page, typeof(ScriptLink), scriptBlockId, ScriptLink.BuildDelayedExecutionScript(strFileKey, strMethod, scriptSafeArgs));
			}
		}

		// Token: 0x06016CE0 RID: 93408 RVA: 0x008B2FE8 File Offset: 0x008B11E8
		private static string BuildSodArgString(string[] scriptSafeArgs)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (scriptSafeArgs != null)
			{
				foreach (string text in scriptSafeArgs)
				{
					stringBuilder.Append((stringBuilder.Length == 0) ? text : (", " + text));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016CE1 RID: 93409 RVA: 0x008B3035 File Offset: 0x008B1235
		internal static void RegisterStringsJsIfNecessary(string strFile, Page page)
		{
			if (string.Compare(strFile, "init.js", StringComparison.OrdinalIgnoreCase) == 0 && !ScriptLink.IsRegistered("strings.js", true, false) && SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RegisterOnDemand(page, "strings.js", true);
			}
		}

		// Token: 0x06016CE2 RID: 93410 RVA: 0x008B3068 File Offset: 0x008B1268
		private static void AssertLocalizableCompatibility(string strFile, bool localizable)
		{
			bool isCompatibilityLevel15Up = SPUtility.IsCompatibilityLevel15Up;
			if (isCompatibilityLevel15Up && !ULS.ShouldTrace(ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose))
			{
				return;
			}
			if (string.IsNullOrEmpty(strFile) || !ScriptLink.ScriptLinkInfo.MigratedCoreJSFiles.Contains(strFile) || (isCompatibilityLevel15Up ^ localizable))
			{
				return;
			}
			if (isCompatibilityLevel15Up)
			{
				ULS.SendTraceTag(6420246U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, strFile + " is no longer localized in o15,  call with attribute Localizable = \"false\".");
				return;
			}
			ULS.SendTraceTag(6420247U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, strFile + " is should be localized in o14,  call with attribute Localizable = \"true\".");
			throw new ArgumentException(strFile);
		}

		// Token: 0x06016CE3 RID: 93411 RVA: 0x008B30EC File Offset: 0x008B12EC
		internal static void RegisterOnDemand(Control ctrl, Page page, string strKey, string strFile, bool localizable)
		{
			ScriptLink.AssertLocalizableCompatibility(strFile, localizable);
			Dictionary<string, ScriptLink.ScriptLinkInfo> scriptLinkDict = ScriptLink.GetScriptLinkDict();
			List<string> processingScriptLinkList = ScriptLink.GetProcessingScriptLinkList();
			string keyName = ScriptLink.ScriptLinkInfo.GetKeyName(ScriptLink.ExtractFilename(strFile), localizable);
			if (scriptLinkDict.ContainsKey(keyName) || processingScriptLinkList.Contains(keyName))
			{
				return;
			}
			processingScriptLinkList.Add(keyName);
			if (string.Compare(strFile, "init.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15, false);
				return;
			}
			ScriptLink.RegisterStringsJsIfNecessary(strFile, page);
			if (string.Compare(strFile, "core.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15, false);
				ScriptLink.RegisterOnDemand(ctrl, page, "SP.UI.Dialog.js", false);
			}
			else if (string.Compare(strFile, "SP.Core.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (ScriptManager.GetCurrent(page) == null && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
				{
					page.ClientScript.RegisterClientScriptResource(typeof(ScriptManager), "MicrosoftAjax.js");
				}
				ScriptLink.SharePointClientJs_Register(page);
			}
			else if (string.Compare(strFile, "SP.DateTimeUtil.js", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(strFile, "SP.UI.Blogs.js", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ScriptLink.EnableScriptGlobalization = true;
			}
			ScriptLink.ScriptDependency scriptDependency = null;
			string onDemandScriptKey = ScriptLink.GetOnDemandScriptKey(strKey, strFile, true, ctrl, page, ref scriptDependency);
			ScriptLink.ScriptLinkInfo scriptLinkInfo;
			if (scriptDependency != null)
			{
				scriptLinkInfo = new ScriptLink.ScriptLinkInfo(ctrl, strFile, localizable, true, true, "javascript", false, false, scriptDependency.AlternateName, scriptDependency.IncludedForExpFeature, scriptDependency.ExpFeatureIdStr);
			}
			else
			{
				scriptLinkInfo = new ScriptLink.ScriptLinkInfo(ctrl, strFile, localizable, true, true, "javascript", false, false, null, false, null);
			}
			scriptLinkInfo.OnDemand = true;
			scriptLinkInfo.OnDemandKey = onDemandScriptKey;
			scriptLinkDict[keyName] = scriptLinkInfo;
			ScriptLink.GetScriptLinks().Add(scriptLinkInfo);
			if (page != null && HttpContext.Current.Items["sp-ScriptLinkControlRegistered"] == null)
			{
				ScriptManager.RegisterStartupScript(page, typeof(SPControl), strKey, scriptLinkInfo.ToScriptBlock(page), false);
			}
		}

		// Token: 0x06016CE4 RID: 93412 RVA: 0x008B32AC File Offset: 0x008B14AC
		private static string GetOnDemandScriptKey(string strKey, string strFile, bool registerDependencies, Control ctrl, Page page, ref ScriptLink.ScriptDependency dependency)
		{
			if (!SPUtility.IsScriptResourceReference(strFile))
			{
				dependency = ScriptLink.GetScriptDependency(strFile);
				if (string.IsNullOrEmpty(strKey))
				{
					if (dependency != null)
					{
						strKey = dependency.OnDemandKey;
					}
					else
					{
						strKey = strFile.ToLowerInvariant();
					}
				}
				if (!registerDependencies || dependency == null)
				{
					return strKey;
				}
				using (List<ScriptLink.ScriptDependentFile>.Enumerator enumerator = dependency.DependentFiles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ScriptLink.ScriptDependentFile scriptDependentFile = enumerator.Current;
						if (string.IsNullOrEmpty(scriptDependentFile.ExpFeatureIdStr) || ((scriptDependentFile.IncludedForExpFeature || !ScriptLink.IsExpFeatureEnabled(scriptDependentFile.ExpFeatureIdStr)) && (!scriptDependentFile.IncludedForExpFeature || ScriptLink.IsExpFeatureEnabled(scriptDependentFile.ExpFeatureIdStr))))
						{
							ScriptLink.RegisterOnDemand(ctrl, page, scriptDependentFile.Name, scriptDependentFile.Localized);
						}
					}
					return strKey;
				}
			}
			if (string.IsNullOrEmpty(strKey))
			{
				strKey = strFile;
				int num = strKey.IndexOf('?');
				if (num > 0)
				{
					strKey = strFile.Substring(0, num).ToLowerInvariant() + strFile.Substring(num);
				}
				else
				{
					strKey = strFile.ToLowerInvariant();
				}
			}
			return strKey;
		}

		// Token: 0x06016CE5 RID: 93413 RVA: 0x008B33C8 File Offset: 0x008B15C8
		public static string GetRegisterOnDemandScriptStatement(Page page, string fileName, bool localizable)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentNullException("fileName");
			}
			ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(null, fileName, localizable, true, true, "javascript", false, false, null, false, null);
			scriptLinkInfo.OnDemand = true;
			ScriptLink.ScriptDependency scriptDependency = null;
			scriptLinkInfo.OnDemandKey = ScriptLink.GetOnDemandScriptKey(null, fileName, false, null, null, ref scriptDependency);
			if (scriptDependency != null)
			{
				scriptLinkInfo.AlternateName = scriptDependency.AlternateName;
				scriptLinkInfo.IncludedForExpFeature = scriptDependency.IncludedForExpFeature;
				scriptLinkInfo.ExpFeatureIdStr = scriptDependency.ExpFeatureIdStr;
			}
			return scriptLinkInfo.ToOnDemandBlock(page, false);
		}

		// Token: 0x06016CE6 RID: 93414 RVA: 0x008B3458 File Offset: 0x008B1658
		public static string GetScriptUrl(Page page, string fileName, bool localizable)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentNullException("fileName");
			}
			ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(null, fileName, localizable, false, false, "javascript", false, false, null, false, null);
			return scriptLinkInfo.ToScriptUrl(page);
		}

		// Token: 0x06016CE7 RID: 93415 RVA: 0x008B34A4 File Offset: 0x008B16A4
		internal static string GetScriptUrl(string fileName, bool localizable)
		{
			ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(null, fileName, localizable, false, false, "javascript", false, false, null, false, null);
			return scriptLinkInfo.ToScriptUrl(false);
		}

		// Token: 0x06016CE8 RID: 93416 RVA: 0x008B34D0 File Offset: 0x008B16D0
		internal static void RegisterEachJSLink(Control ctrl, Page page, string pipeDelimitedJSLinks)
		{
			SPWeb spweb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
			string text = ((spweb == null) ? string.Empty : spweb.SiteClientTag.ToString(CultureInfo.InvariantCulture));
			string[] array = pipeDelimitedJSLinks.Split(new char[] { '|' });
			foreach (string text2 in array)
			{
				if (!string.IsNullOrWhiteSpace(text2))
				{
					string text3 = text2.Trim();
					if (text3.EndsWith("(d)", StringComparison.OrdinalIgnoreCase))
					{
						ScriptLink.RegisterOnDemand(page, text3.Substring(0, text3.Length - 3), false);
					}
					else
					{
						string text4 = (text3.StartsWith("~", StringComparison.OrdinalIgnoreCase) ? text : string.Empty);
						ScriptLink.RegisterForControlCache(ctrl, page, text3, false, false, false, "javascript", page.IsPostBack, false, true, true, text4);
					}
				}
			}
		}

		// Token: 0x06016CE9 RID: 93417 RVA: 0x008B35B4 File Offset: 0x008B17B4
		internal static void RegisterDemandDependency(Control ctrl, Page page, string strKey, string strDep)
		{
			Dictionary<string, ScriptLink.ScriptLinkInfo> scriptLinkDict = ScriptLink.GetScriptLinkDict();
			string text = ScriptLink.ExtractFilename(strKey) + "_dep_" + strDep;
			text = text.ToLowerInvariant();
			if (!scriptLinkDict.ContainsKey(text))
			{
				ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(ctrl, strKey, false, true, true, "javascript", false, false, null, false, null);
				scriptLinkInfo.OnDemandKey = strDep;
				scriptLinkDict[text] = scriptLinkInfo;
				ScriptLink.GetScriptLinks().Add(scriptLinkInfo);
			}
		}

		// Token: 0x06016CEA RID: 93418 RVA: 0x008B3618 File Offset: 0x008B1818
		private static void RenderOnDemandDependency(Page page, StringBuilder sb, ScriptLink.ScriptLinkInfo si)
		{
			string text = "RegisterSodDep(\"{0}\", \"{1}\");";
			if (!SPUtility.IsScriptResourceReference(si.Filename))
			{
				ScriptLink.ScriptDependency scriptDependency = ScriptLink.GetScriptDependency(si.Filename);
				if (scriptDependency != null)
				{
					Dictionary<string, ScriptLink.ScriptLinkInfo> scriptLinkDict = ScriptLink.GetScriptLinkDict();
					foreach (ScriptLink.ScriptDependentFile scriptDependentFile in scriptDependency.DependentFiles)
					{
						string text2 = ScriptLink.ExtractFilename(scriptDependentFile.Name) + scriptDependentFile.Localized.ToString();
						text2 = text2.ToLowerInvariant();
						if (scriptLinkDict.ContainsKey(text2))
						{
							ScriptLink.ScriptLinkInfo scriptLinkInfo = scriptLinkDict[text2];
							if (scriptLinkInfo.OnDemand && (string.IsNullOrEmpty(scriptDependentFile.ExpFeatureIdStr) || ((scriptDependentFile.IncludedForExpFeature || !ScriptLink.IsExpFeatureEnabled(scriptDependentFile.ExpFeatureIdStr)) && (!scriptDependentFile.IncludedForExpFeature || ScriptLink.IsExpFeatureEnabled(scriptDependentFile.ExpFeatureIdStr)))) && scriptDependentFile.LoadDependency)
							{
								sb.AppendFormat(text, si.OnDemandKey, scriptLinkInfo.OnDemandKey);
							}
						}
					}
				}
			}
		}

		// Token: 0x06016CEB RID: 93419 RVA: 0x008B3734 File Offset: 0x008B1934
		private static string GetReferenceFromAxdReference(ScriptManager sm, ScriptReference scriptReference)
		{
			ScriptLink.OpenScriptReference openScriptReference = new ScriptLink.OpenScriptReference(scriptReference);
			return openScriptReference.GetUrl(sm);
		}

		// Token: 0x06016CEC RID: 93420 RVA: 0x008B3754 File Offset: 0x008B1954
		private static string GenerateCompatibilityScriptBlock(Page page, bool afterUI)
		{
			if (!afterUI)
			{
				ScriptManager current = ScriptManager.GetCurrent(page);
				foreach (ScriptReference scriptReference in ScriptLink.GetAxdReferences())
				{
					string referenceFromAxdReference = ScriptLink.GetReferenceFromAxdReference(current, scriptReference);
					ScriptLink.Register(page, referenceFromAxdReference, false);
				}
			}
			List<ScriptLink.ScriptLinkInfo> scriptLinks = ScriptLink.GetScriptLinks();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			stringBuilder.Append("<script id=\"sp-js-parallelizer\" type=\"text/javascript\">\n");
			foreach (ScriptLink.ScriptLinkInfo scriptLinkInfo in scriptLinks)
			{
				if (!scriptLinkInfo.OnDemand)
				{
					if (!string.IsNullOrEmpty(scriptLinkInfo.OnDemandKey) && afterUI)
					{
						flag = true;
					}
					else if (scriptLinkInfo.LoadAfterUI == afterUI)
					{
						stringBuilder.Append(ScriptLink.ConvertToDocumentWriteStatement(scriptLinkInfo.ToScriptBlock(page)));
						stringBuilder.Append("\n");
					}
				}
			}
			stringBuilder.Append("</script>\n");
			foreach (ScriptLink.ScriptLinkInfo scriptLinkInfo2 in scriptLinks)
			{
				if (scriptLinkInfo2.OnDemand)
				{
					if (afterUI)
					{
						stringBuilder.Append(scriptLinkInfo2.ToScriptBlock(page));
						stringBuilder.Append("\n");
					}
					else if (scriptLinkInfo2.LoadAfterUI == afterUI)
					{
						stringBuilder.Append(scriptLinkInfo2.ToScriptBlock(page));
						stringBuilder.Append("\n");
					}
				}
			}
			if (flag)
			{
				stringBuilder.Append("<script type=\"text/javascript\">");
				foreach (ScriptLink.ScriptLinkInfo scriptLinkInfo3 in scriptLinks)
				{
					if (!scriptLinkInfo3.OnDemand && !string.IsNullOrEmpty(scriptLinkInfo3.OnDemandKey))
					{
						stringBuilder.AppendFormat("RegisterSodDep(\"{0}\", \"{1}\");", scriptLinkInfo3.Filename, scriptLinkInfo3.OnDemandKey);
					}
				}
				stringBuilder.Append("</script>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016CED RID: 93421 RVA: 0x008B3980 File Offset: 0x008B1B80
		internal static void RenderScriptBlock(Control ctrl, Page page, HtmlTextWriter writer, bool afterUI, bool noRenderAxdScripts, bool renderJSLinkScript)
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RenderScriptBlockInternal(ctrl, page, afterUI, writer, false, noRenderAxdScripts, renderJSLinkScript);
				return;
			}
			writer.Write(ScriptLink.GenerateCompatibilityScriptBlock(page, afterUI));
		}

		// Token: 0x06016CEE RID: 93422 RVA: 0x008B39A7 File Offset: 0x008B1BA7
		internal static void RenderScriptBlockDeltaPage(DeltaPage deltaPage, HtmlTextWriter writer, bool afterUI)
		{
			ScriptLink.RenderScriptBlockInternal(null, deltaPage, afterUI, writer, true, false, false);
		}

		// Token: 0x06016CEF RID: 93423 RVA: 0x008B39B8 File Offset: 0x008B1BB8
		internal static void RenderScriptBlockInternal(Control ctrl, Page page, bool afterUI, HtmlTextWriter writer, bool deltaPage, bool noRenderAxdScripts = false, bool renderJSLinkScript = false)
		{
			if (!afterUI && !noRenderAxdScripts)
			{
				ScriptManager current = ScriptManager.GetCurrent(page);
				foreach (ScriptReference scriptReference in ScriptLink.GetAxdReferences())
				{
					string referenceFromAxdReference = ScriptLink.GetReferenceFromAxdReference(current, scriptReference);
					if (deltaPage)
					{
						DeltaPage.EncodeString(writer, "scriptBlock", "ScriptPath", referenceFromAxdReference);
					}
					else
					{
						ScriptLink.Register(ctrl, page, referenceFromAxdReference, false);
						ScriptLink.Register(ctrl, page, "blank.js", false);
					}
				}
			}
			List<ScriptLink.ScriptLinkInfo> scriptLinks = ScriptLink.GetScriptLinks();
			Dictionary<ScriptLink.LoadTimeLevel, StringBuilder> dictionary = new Dictionary<ScriptLink.LoadTimeLevel, StringBuilder>();
			bool flag = false;
			foreach (ScriptLink.LoadTimeLevel loadTimeLevel in ScriptLink.LoadTimeLevels)
			{
				dictionary[loadTimeLevel] = new StringBuilder();
				foreach (ScriptLink.ScriptLinkInfo scriptLinkInfo in scriptLinks)
				{
					if (ScriptLink.GetLoadTimeLevel(scriptLinkInfo) == loadTimeLevel)
					{
						if (scriptLinkInfo.OnDemand)
						{
							ScriptLink.RenderScriptBlockOnDemand(page, afterUI, deltaPage, dictionary[loadTimeLevel], scriptLinkInfo);
						}
						else if (!string.IsNullOrEmpty(scriptLinkInfo.OnDemandKey) && !afterUI)
						{
							flag = true;
						}
						else if (string.IsNullOrEmpty(scriptLinkInfo.OnDemandKey) && !afterUI)
						{
							ScriptLink.RenderScriptBlockInline(page, writer, deltaPage, dictionary[loadTimeLevel], scriptLinkInfo);
						}
					}
				}
			}
			StringBuilder stringBuilder = dictionary[ScriptLink.LoadTimeLevel.Level7];
			if (flag)
			{
				if (!deltaPage)
				{
					stringBuilder.Append("<script type=\"text/javascript\">");
				}
				foreach (ScriptLink.ScriptLinkInfo scriptLinkInfo2 in scriptLinks)
				{
					if (!scriptLinkInfo2.OnDemand && !string.IsNullOrEmpty(scriptLinkInfo2.OnDemandKey))
					{
						stringBuilder.AppendFormat("RegisterSodDep(\"{0}\", \"{1}\");", scriptLinkInfo2.Filename, scriptLinkInfo2.OnDemandKey);
					}
				}
				if (!deltaPage)
				{
					stringBuilder.Append("</script>");
				}
			}
			ScriptLink.RenderUpdateUrlWhenServerRedirectsSciptBlock(page, writer, deltaPage);
			ScriptLink.RenderOnePageSnapshotSciptBlock(page, writer, deltaPage);
			ScriptLink.RenderKillSwitchScriptBlock(page, writer, deltaPage);
			if (renderJSLinkScript)
			{
				ScriptLink.RenderStartupJSLinkScript(writer);
			}
			if (deltaPage)
			{
				DeltaPage deltaPage2 = page as DeltaPage;
				deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", stringBuilder.ToString());
				return;
			}
			foreach (ScriptLink.LoadTimeLevel loadTimeLevel2 in ScriptLink.LoadTimeLevels)
			{
				writer.Write(dictionary[loadTimeLevel2].ToString());
			}
		}

		// Token: 0x06016CF0 RID: 93424 RVA: 0x008B3C48 File Offset: 0x008B1E48
		private static void RenderScriptBlockInline(Page page, HtmlTextWriter writer, bool deltaPage, StringBuilder sb, ScriptLink.ScriptLinkInfo s)
		{
			if (deltaPage)
			{
				DeltaPage.EncodeString(writer, "scriptBlock", "ScriptPath", s.ToScriptUrl(page));
				return;
			}
			sb.Append(s.ToScriptBlock(page));
			sb.Append("\n");
		}

		// Token: 0x06016CF1 RID: 93425 RVA: 0x008B3C81 File Offset: 0x008B1E81
		private static void RenderScriptBlockOnDemand(Page page, bool afterUI, bool deltaPage, StringBuilder sbSOD, ScriptLink.ScriptLinkInfo s)
		{
			if (!afterUI)
			{
				sbSOD.Append(s.ToOnDemandBlock(page, !deltaPage));
				sbSOD.Append("\n");
			}
		}

		// Token: 0x06016CF2 RID: 93426 RVA: 0x008B3CA8 File Offset: 0x008B1EA8
		private static void RenderKillSwitchScriptBlock(Page page, HtmlTextWriter writer, bool deltaPage)
		{
			string text = "var g_SPOffSwitches=" + ScriptLink.GetJsonKillSwitchesObject() + ";";
			if (deltaPage)
			{
				DeltaPage deltaPage2 = page as DeltaPage;
				deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", text);
				return;
			}
			writer.Write("<script type=\"text/javascript\">");
			writer.WriteLine("// <![CDATA[ \n");
			writer.WriteLine(text);
			writer.WriteLine("// ]]>");
			writer.WriteLine("</script>");
		}

		// Token: 0x06016CF3 RID: 93427 RVA: 0x008B3D1C File Offset: 0x008B1F1C
		private static void RenderUpdateUrlWhenServerRedirectsSciptBlock(Page page, HtmlTextWriter writer, bool deltaPage)
		{
			if (!SPKillSwitch.IsActivated(ScriptLink.RegisterUpdateUrlWhenServerRedirectsKillSwitch, "5/18/2017", "RenderUpdateUrlWhenServerRedirectsSciptBlock") && SPRequestModule.PageServerRedirectFeatureEnabled && SPContext.IsCurrentContextInitialized && SPContext.Current.HttpRequestContext != null && SPContext.Current.HttpRequestContext.Request != null)
			{
				HttpRequest request = SPContext.Current.HttpRequestContext.Request;
				string text = request.ServerVariables["ServerRedirectUrl"];
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						UriBuilder uriBuilder = new UriBuilder(text);
						if (string.CompareOrdinal(uriBuilder.Scheme.ToLowerInvariant(), "http") == 0 && SPGlobal.IsSPO)
						{
							uriBuilder.Scheme = "https";
						}
						text = ((!SPKillSwitch.IsActivated(ScriptLink.ServerReidrectUrlLiteralEncodingKillSwitch, "08/02/2017", "ServerReidrectUrlLiteralEncodingKillSwitch")) ? SPHttpUtility.EcmaScriptStringLiteralEncode(uriBuilder.Uri.AbsoluteUri) : uriBuilder.Uri.AbsoluteUri);
						string text2 = ((!SPKillSwitch.IsActivated(ScriptLink.ServerReidrectUrlFallBackBugFixKillSwitch, "06/19/2017", "ServerReidrectUrlFallBackBugFixKillSwitch")) ? string.Concat(new string[] { "\r\nif (Boolean(window.history) && Boolean(window.history.replaceState)) {\r\n    window.history.replaceState({reason: 'SPServerRedirect'}, 'SPServerRedirect', '", text, "');\r\n} else {\r\n    window.location.href = '", text, "';\r\n}" }) : string.Concat(new string[] { "\r\nif (Boolean(window.history) && Boolean(window.history.replaceState)) {\r\n    window.history.replaceState({reason: 'SPServerRedirect'}, 'SPServerRedirect', '", text, "');\r\n} else {\r\n    window.location.href = '", text, "';\r\n}" }));
						if (deltaPage)
						{
							DeltaPage deltaPage2 = page as DeltaPage;
							deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", text2);
						}
						else
						{
							writer.Write("<script type=\"text/javascript\">");
							writer.WriteLine("// <![CDATA[ \n");
							writer.WriteLine(text2);
							writer.WriteLine("// ]]>");
							writer.WriteLine("</script>");
						}
					}
					catch (UriFormatException)
					{
						ULS.SendTraceTag(23094428U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "register UpdateUrlWhenServerRedirectsSciptBlock uri format error for this url: {0}", new object[] { text });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23094429U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "register UpdateUrlWhenServerRedirectsSciptBlock error: {0}", new object[] { ex });
					}
				}
			}
		}

		// Token: 0x06016CF4 RID: 93428 RVA: 0x008B3F64 File Offset: 0x008B2164
		private static void RenderOnePageSnapshotSciptBlock(Page page, HtmlTextWriter writer, bool deltaPage)
		{
			if (DeltaPage.ClassicToModernOnePageNavigationEnabled)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("var _initGlobalSnapShot = {};");
				stringBuilder.Append("try { ");
				stringBuilder.Append("   if (Object.keys(_initGlobalSnapShot).length == 0) { ");
				stringBuilder.Append("      for (var memberIndex in window) { ");
				stringBuilder.Append("         if (Boolean(memberIndex)) { ");
				stringBuilder.Append("             _initGlobalSnapShot[memberIndex] = 1;");
				stringBuilder.Append("         }");
				stringBuilder.Append("      }");
				stringBuilder.Append("   }");
				stringBuilder.Append("} catch (ex) {};");
				if (deltaPage)
				{
					DeltaPage deltaPage2 = page as DeltaPage;
					deltaPage2.EncodeDynamicToken("scriptStartupBlock", "ScriptContentNoTags", stringBuilder.ToString());
					return;
				}
				writer.Write("<script type=\"text/javascript\">");
				writer.WriteLine("// <![CDATA[ \n");
				writer.WriteLine(stringBuilder.ToString());
				writer.WriteLine("// ]]>");
				writer.WriteLine("</script>");
			}
		}

		// Token: 0x06016CF5 RID: 93429 RVA: 0x008B4052 File Offset: 0x008B2252
		private static void RenderStartupJSLinkScript(HtmlTextWriter writer)
		{
			writer.Write("<script type=\"text/javascript\">");
			writer.WriteLine("// <![CDATA[ \n");
			writer.WriteLine(XsltListViewWebPart.StartupJSLinkScript);
			writer.WriteLine("// ]]>");
			writer.WriteLine("</script>");
		}

		// Token: 0x06016CF6 RID: 93430 RVA: 0x008B408C File Offset: 0x008B228C
		internal static string GetJsonKillSwitchesObject()
		{
			IReadOnlyCollection<Guid> activatedKillSwitches = SPKillSwitch.GetActivatedKillSwitches();
			StringBuilder stringBuilder = new StringBuilder(41 * activatedKillSwitches.Count + 2);
			stringBuilder.Append("{");
			bool flag = true;
			foreach (Guid guid in activatedKillSwitches)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("\"");
				stringBuilder.Append(guid.ToString("D", CultureInfo.InvariantCulture).ToUpperInvariant());
				stringBuilder.Append("\":1");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x06016CF7 RID: 93431 RVA: 0x008B4154 File Offset: 0x008B2354
		private void ResolveScriptReferenceHandler(object sender, ScriptReferenceEventArgs e)
		{
			if (string.IsNullOrEmpty(e.Script.Path) && !ScriptManager.GetCurrent(this.Page).IsInAsyncPostBack)
			{
				ScriptReference scriptReference = (string.IsNullOrEmpty(e.Script.Path) ? new ScriptReference(e.Script.Name, e.Script.Assembly) : new ScriptReference(e.Script.Path));
				scriptReference.ResourceUICultures = e.Script.ResourceUICultures;
				scriptReference.ScriptMode = ScriptMode.Auto;
				ScriptLink.GetAxdReferences().Add(scriptReference);
				ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(null, "blank.js", false, false, false, null, false, false, null, false, null);
				e.Script.Path = scriptLinkInfo.ToScriptUrl(this.Page);
				e.Script.Assembly = string.Empty;
				e.Script.Name = string.Empty;
			}
		}

		// Token: 0x06016CF8 RID: 93432 RVA: 0x008B423C File Offset: 0x008B243C
		private void ResolveCompositeScriptReference(object sender, CompositeScriptReferenceEventArgs e)
		{
			if (!ScriptManager.GetCurrent(this.Page).IsInAsyncPostBack)
			{
				bool flag = false;
				foreach (ScriptReference scriptReference in e.CompositeScript.Scripts)
				{
					if (string.Compare(scriptReference.Name, "MicrosoftAjax.js", StringComparison.InvariantCultureIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				if (flag && !string.IsNullOrEmpty(e.CompositeScript.Path))
				{
					ScriptReference scriptReference2 = new ScriptReference(e.CompositeScript.Path);
					scriptReference2.ResourceUICultures = e.CompositeScript.ResourceUICultures;
					scriptReference2.ScriptMode = ScriptMode.Auto;
					ScriptLink.GetAxdReferences().Add(scriptReference2);
					ScriptLink.ScriptLinkInfo scriptLinkInfo = new ScriptLink.ScriptLinkInfo(null, "blank.js", false, false, false, null, false, false, null, false, null);
					e.CompositeScript.Path = scriptLinkInfo.ToScriptUrl(this.Page);
				}
			}
		}

		// Token: 0x06016CF9 RID: 93433 RVA: 0x008B4330 File Offset: 0x008B2530
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Context.Items["sp-ScriptLinkControlRegistered"] = ScriptLink.EmptyObject;
			if (string.IsNullOrEmpty(this.Name))
			{
				ScriptLink.IsMinimalMode = true;
			}
		}

		// Token: 0x06016CFA RID: 93434 RVA: 0x008B4368 File Offset: 0x008B2568
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!string.IsNullOrEmpty(this.Name))
			{
				if (this.OnDemand)
				{
					ScriptLink.RegisterOnDemand(this.Page, this.Page, this.Name, this.Localizable);
				}
				else if (this.LoadAfterUI)
				{
					ScriptLink.RegisterScriptAfterUI(this.Page, this.Page, this.Name, this.Localizable, !this.m_deferSet || this.Defer);
				}
				else
				{
					ScriptLink.Register(this.Page, this.Page, this.Name, this.Localizable, this.Defer, this.Language);
				}
			}
			this._scriptManager = ScriptManager.GetCurrent(this.Page);
			if (this.ManageAxdScripts && this._scriptManager != null && !this.Page.IsCallback)
			{
				this._scriptManager.ResolveScriptReference += this.ResolveScriptReferenceHandler;
				this._scriptManager.ResolveCompositeScriptReference += this.ResolveCompositeScriptReference;
			}
		}

		// Token: 0x06016CFB RID: 93435 RVA: 0x008B4470 File Offset: 0x008B2670
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(ScriptLink), "flighting") && SPContext.Current != null && SPUtility.ContextCompatibilityLevel >= 15)
			{
				VariantConfigurationSnapshot defaultSnapshot = VariantConfiguration.GetDefaultSnapshot(SPContext.Current);
				string snippetForJavaScript = defaultSnapshot.SnippetForJavaScript;
				if (snippetForJavaScript != null)
				{
					SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ScriptLink), "flighting", snippetForJavaScript);
				}
				defaultSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.Test, new KeyValuePair<string, string>[0]);
			}
		}

		// Token: 0x06016CFC RID: 93436 RVA: 0x008B44F0 File Offset: 0x008B26F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("ScriptLink Control Render"))
			{
				if (this.Page.Items["sp-ScriptLinkRendered"] == null)
				{
					if (this.NoRenderAxdScripts)
					{
						ScriptLink.GetScriptLinks().Clear();
					}
					else
					{
						if (this.m_enableCustomActions && !DeltaPage.IsStartPage)
						{
							using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
							{
								try
								{
									this.AddCustomActions();
								}
								catch (UnauthorizedAccessException)
								{
									ULS.SendTraceTag(6420248U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ScriptLink.Render - Suppressing UnauthorizedAccessException while adding custom actions since it's not required for guest users.");
								}
							}
						}
						ScriptLink.RenderScriptBlock(this, this.Page, writer, false, this.NoRenderAxdScripts, this.RenderJSLinkScript);
						if (SPUtility.ContextCompatibilityLevel < 15)
						{
							ScriptManager.RegisterStartupScript(this, typeof(ScriptLink), "script", ScriptLink.GenerateCompatibilityScriptBlock(this.Page, true), false);
						}
						if (ScriptLink.EnableScriptGlobalization)
						{
							string globalizationScript = this.GlobalizationScript;
							if (globalizationScript != null)
							{
								SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ScriptLink), "SPGlob", globalizationScript);
							}
						}
						SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ScriptLink), "DeferWebFormInitCallback", "if (typeof(DeferWebFormInitCallback) == 'function') DeferWebFormInitCallback();");
						this.Page.Items["sp-ScriptLinkRendered"] = ScriptLink.EmptyObject;
					}
				}
			}
		}

		// Token: 0x06016CFD RID: 93437 RVA: 0x008B4680 File Offset: 0x008B2880
		private void AddCustomActions()
		{
			SPWeb spweb = ((SPContext.Current == null) ? null : SPContext.Current.Web);
			if (spweb == null)
			{
				return;
			}
			SPList list = SPContext.Current.List;
			SPListItem splistItem = SPContext.Current.Item as SPListItem;
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			if (availableProvider != null)
			{
				List<SPCustomActionElement> list2 = availableProvider.QueryForCustomActions(SPContext.Current.Web, SPContext.Current.List, null, "ScriptLink", null);
				if (list2 != null && list2.Count > 0)
				{
					bool flag = spweb.CurrentUser != null && spweb.CurrentUser.IsSiteAuditor;
					foreach (SPCustomActionElement spcustomActionElement in list2)
					{
						bool flag2 = flag;
						if (!flag)
						{
							SPBasePermissions rights = spcustomActionElement.Rights;
							if (splistItem != null && !splistItem.IsNew)
							{
								flag2 = splistItem.DoesUserHavePermissionsForUI(rights);
							}
							else if (list != null)
							{
								flag2 = list.DoesUserHavePermissionsForUI(rights);
							}
							else
							{
								flag2 = spweb.DoesUserHavePermissions(rights);
							}
						}
						if (flag2)
						{
							if (!string.IsNullOrEmpty(spcustomActionElement.ScriptSrc))
							{
								ScriptLink.Register(this, this.Page, spcustomActionElement.ScriptSrc, false);
							}
							if (!string.IsNullOrEmpty(spcustomActionElement.ScriptBlock))
							{
								string text = SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(spcustomActionElement.ScriptBlock);
								SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ScriptLink), spcustomActionElement.Id, text);
							}
						}
					}
				}
			}
		}

		// Token: 0x06016CFE RID: 93438 RVA: 0x008B4800 File Offset: 0x008B2A00
		private static ScriptLink.LoadTimeLevel GetLoadTimeLevel(bool onDemand, bool loadAfterUI, bool defer, bool loadInlineLast)
		{
			int num = ((int)Convert.ToUInt16(onDemand) << 3) | ((int)Convert.ToUInt16(loadAfterUI) << 1) | ((int)Convert.ToUInt16(defer) << 2) | (int)Convert.ToUInt16(loadInlineLast);
			return ScriptLink.LoadTimeLevelsByFlags[num];
		}

		// Token: 0x06016CFF RID: 93439 RVA: 0x008B4836 File Offset: 0x008B2A36
		private static ScriptLink.LoadTimeLevel GetLoadTimeLevel(ScriptLink.ScriptLinkInfo s)
		{
			return ScriptLink.GetLoadTimeLevel(s.OnDemand, s.LoadAfterUI, s.Defer, s.LoadInlineLast);
		}

		// Token: 0x06016D00 RID: 93440 RVA: 0x008B4858 File Offset: 0x008B2A58
		private static ScriptLink.ScriptDependency GetScriptDependency(string name)
		{
			name = name.ToLowerInvariant();
			ScriptLink.ScriptDependency scriptDependency = null;
			string text = SPUtility.ContextCompatibilityLevel.ToString(CultureInfo.InvariantCulture) + "|" + name;
			if (ScriptLink.s_scriptDependencies.TryGetValue(text, out scriptDependency))
			{
				return scriptDependency;
			}
			string text2 = null;
			if (name.EndsWith(".debug.js"))
			{
				text2 = name.Substring(0, name.Length - ".debug.js".Length);
			}
			else if (name.EndsWith(".js"))
			{
				text2 = name.Substring(0, name.Length - ".js".Length);
			}
			if (string.IsNullOrEmpty(text2))
			{
				return scriptDependency;
			}
			string text3 = text2 + ".js";
			text2 += ".xml";
			string text4 = SPUtility.GetVersionedGenericSetupPath("template\\xml", SPUtility.ContextCompatibilityLevel) + "\\" + text2;
			scriptDependency = ScriptLink.LoadScriptDependency(text4);
			if (scriptDependency != null && string.IsNullOrEmpty(scriptDependency.OnDemandKey))
			{
				scriptDependency.OnDemandKey = text3;
			}
			ScriptLink.s_scriptDependencies[text] = scriptDependency;
			return scriptDependency;
		}

		// Token: 0x06016D01 RID: 93441 RVA: 0x008B495C File Offset: 0x008B2B5C
		private static ScriptLink.ScriptDependency LoadScriptDependency(string fullName)
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						if (!File.Exists(fullName))
						{
							return null;
						}
						xmlDocument.Load(fullName);
					}
				}
				catch
				{
					throw;
				}
			}
			catch (IOException)
			{
				return null;
			}
			List<ScriptLink.ScriptDependentFile> list = new List<ScriptLink.ScriptDependentFile>();
			ScriptLink.ScriptDependency scriptDependency = new ScriptLink.ScriptDependency(null);
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					if (xmlNode.Name.Equals("File", StringComparison.OrdinalIgnoreCase))
					{
						bool flag = false;
						bool flag2 = true;
						string innerText = xmlNode.InnerText;
						XmlAttribute xmlAttribute = xmlNode.Attributes["Localized"];
						if (xmlAttribute != null && bool.Parse(xmlAttribute.Value))
						{
							flag = true;
						}
						xmlAttribute = xmlNode.Attributes["LoadDependency"];
						if (xmlAttribute != null && !bool.Parse(xmlAttribute.Value))
						{
							flag2 = false;
						}
						ScriptLink.ScriptDependentFile scriptDependentFile;
						if (xmlNode.Attributes["ExcludedForExpFeature"] != null)
						{
							scriptDependentFile = new ScriptLink.ScriptDependentFile(innerText, flag, flag2, false, xmlNode.Attributes["ExcludedForExpFeature"].Value);
						}
						else if (xmlNode.Attributes["IncludedForExpFeature"] != null)
						{
							scriptDependentFile = new ScriptLink.ScriptDependentFile(innerText, flag, flag2, true, xmlNode.Attributes["IncludedForExpFeature"].Value);
						}
						else
						{
							scriptDependentFile = new ScriptLink.ScriptDependentFile(innerText, flag, flag2);
						}
						list.Add(scriptDependentFile);
					}
					else if (xmlNode.Name.Equals("AlternateName", StringComparison.OrdinalIgnoreCase))
					{
						if (xmlNode.Attributes["ExcludedForExpFeature"] != null)
						{
							scriptDependency.AlternateName = xmlNode.InnerText;
							scriptDependency.IncludedForExpFeature = false;
							scriptDependency.ExpFeatureIdStr = xmlNode.Attributes["ExcludedForExpFeature"].Value;
						}
						else if (xmlNode.Attributes["IncludedForExpFeature"] != null)
						{
							scriptDependency.AlternateName = xmlNode.InnerText;
							scriptDependency.IncludedForExpFeature = true;
							scriptDependency.ExpFeatureIdStr = xmlNode.Attributes["IncludedForExpFeature"].Value;
						}
					}
				}
			}
			scriptDependency.DependentFiles = list;
			if (xmlDocument.DocumentElement.Attributes["OnDemandKey"] != null)
			{
				scriptDependency.OnDemandKey = xmlDocument.DocumentElement.Attributes["OnDemandKey"].Value;
			}
			return scriptDependency;
		}

		// Token: 0x06016D02 RID: 93442 RVA: 0x008B4C54 File Offset: 0x008B2E54
		internal static bool IsExpFeatureEnabled(string featureIdStr)
		{
			int num;
			return int.TryParse(featureIdStr, out num) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, (ExpFeatureId)num);
		}

		// Token: 0x06016D03 RID: 93443 RVA: 0x008B4C84 File Offset: 0x008B2E84
		internal static string GetPageContextInfoJs()
		{
			if (SPContext.Current != null)
			{
				SPWeb web = SPContext.Current.Web;
				SPSite site = SPContext.Current.Site;
				string text = (string.IsNullOrEmpty(web.SiteLogoUrl) ? (SPUtility.GetLayoutsFolder(web) + "/images/siteicon.png") : web.SiteLogoUrl);
				StringBuilder stringBuilder = new StringBuilder();
				if (web != null)
				{
					stringBuilder.Append("var _fV4UI=");
					stringBuilder.Append((web.UIVersion > 3) ? "true;" : "false;");
					stringBuilder.Append("var _spPageContextInfo = {webServerRelativeUrl: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.ServerRelativeUrl));
					stringBuilder.Append("\", webAbsoluteUrl: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.Url));
					stringBuilder.Append("\", siteAbsoluteUrl: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.Site.Url));
					stringBuilder.Append("\", serverRequestPath: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(HttpContext.Current.Request.Path));
					stringBuilder.Append("\", layoutsUrl: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.ContextLayoutsFolder));
					stringBuilder.Append("\", webTitle: \"");
					if (web.DoesUserHavePermissions(SPBasePermissions.Open))
					{
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.Title));
					}
					else
					{
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(""));
					}
					stringBuilder.Append("\", webTemplate: \"");
					if (web.DoesUserHavePermissions(SPBasePermissions.Open))
					{
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.WebTemplateId.ToString(CultureInfo.InvariantCulture)));
					}
					else
					{
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(""));
					}
					stringBuilder.Append("\", tenantAppVersion: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPTenantAppUtils.GetTenantAppEtag(web)));
					stringBuilder.Append("\", isAppWeb: ");
					stringBuilder.Append(web.IsAppWeb ? "true" : "false");
					if (DateOptions.SupportsJapaneseEmperorNewEra2019())
					{
						stringBuilder.Append(", Has2019Era: ");
						stringBuilder.Append("true");
					}
					stringBuilder.Append(", hasManageWebPermissions: ");
					stringBuilder.Append(web.DoesUserHavePermissions(SPBasePermissions.ManageWeb) ? "true" : "false");
					stringBuilder.Append(", webLogoUrl: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
					stringBuilder.Append("\", webLanguage: ");
					stringBuilder.Append(web.Language);
					stringBuilder.Append(", currentLanguage: ");
					stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.LCID);
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
					{
						stringBuilder.Append(", supportPoundStorePath: ");
						stringBuilder.Append("true");
						stringBuilder.Append(", supportPercentStorePath: ");
						stringBuilder.Append("true");
					}
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportNGSCForTS))
					{
						web.SiteSubscriptionSettingsCache.EnsureCache();
						if (web.SiteSubscriptionSettingsCache.ShowNGSCDialogForSyncOnTS)
						{
							stringBuilder.Append(", showNGSCDialogForSyncOnTS: ");
							stringBuilder.Append("true");
							if (SPFarm.IsSPO)
							{
								stringBuilder.Append(", isSPO: ");
								stringBuilder.Append("true");
							}
						}
					}
					stringBuilder.Append(", currentUICultureName: \"");
					stringBuilder.Append(Thread.CurrentThread.CurrentUICulture.Name);
					stringBuilder.Append("\", currentCultureName: \"");
					stringBuilder.Append(Thread.CurrentThread.CurrentCulture.Name);
					stringBuilder.Append("\", clientServerTimeDelta: new Date(\"");
					stringBuilder.Append(DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
					stringBuilder.Append("\") - new Date()");
					DateTime utcNow = DateTime.UtcNow;
					stringBuilder.Append(", updateFormDigestPageLoaded: new Date(\"");
					stringBuilder.Append(utcNow.ToString("o", CultureInfo.InvariantCulture));
					stringBuilder.Append("\")");
					stringBuilder.Append(", siteClientTag: \"");
					stringBuilder.Append(web.SiteClientTag.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append("\", crossDomainPhotosEnabled:");
					stringBuilder.Append(site.WebApplication.CrossDomainPhotosEnabled ? "true" : "false");
					stringBuilder.Append(", webUIVersion:");
					stringBuilder.Append(web.UIVersion.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(", webPermMasks:");
					stringBuilder.Append(SPUtility.BasePermissionsToJson(web.EffectiveBasePermissions));
					if (SPContext.Current.ListId != Guid.Empty)
					{
						stringBuilder.AppendFormat(",pageListId:\"{0}\"", SPContext.Current.ListId.ToString("B"));
					}
					if (SPContext.IsPageDoclibItem)
					{
						stringBuilder.AppendFormat(",pageItemId:{0}", SPContext.Current.PageItemId);
					}
					PersonalizationScope personalizationScope;
					if (web.WebPartManager != null)
					{
						personalizationScope = web.WebPartManager.Scope;
					}
					else
					{
						personalizationScope = PersonalizationScope.Shared;
					}
					stringBuilder.AppendFormat(", pagePersonalizationScope:{0}", (int)personalizationScope);
					if (web.CurrentUser != null)
					{
						stringBuilder.Append(",userId:");
						stringBuilder.Append(web.CurrentUser.ID.ToString(CultureInfo.InvariantCulture));
						string text2 = web.CurrentUser.LoginName;
						if (web.Site.WebApplication.UseClaimsAuthentication && SPClaimProviderManager.IsEncodedClaim(text2))
						{
							SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(text2);
							if (spclaim != null)
							{
								text2 = spclaim.Value;
							}
						}
						stringBuilder.AppendFormat(",userLoginName:\"{0}\"", SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
						stringBuilder.AppendFormat(", systemUserKey:\"{0}\"", SPHttpUtility.EcmaScriptStringLiteralEncode(web.CurrentUser.SystemUserKey));
						stringBuilder.Append(", isAnonymousGuestUser: ");
						stringBuilder.Append(web.CurrentUser.IsShareByLinkGuestUser ? "true" : "false");
						stringBuilder.Append(", isEmailAuthenticationGuestUser: ");
						stringBuilder.Append(web.CurrentUser.IsEmailAuthenticationGuestUser ? "true" : "false");
					}
					if (site != null)
					{
						SPWebApplication webApplication = site.WebApplication;
						stringBuilder.Append(", alertsEnabled:");
						if (webApplication != null && webApplication.AlertsEnabled && webApplication.IsEmailServerSet)
						{
							stringBuilder.Append("true");
						}
						else
						{
							stringBuilder.Append("false");
						}
						stringBuilder.Append(", siteServerRelativeUrl: \"");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResourcePath.GetDecodedUrlOrDefault(site.ServerRelativePath)));
						stringBuilder.AppendFormat("\", allowSilverlightPrompt:'{0}'", site.WebApplication.AllowSilverlightPrompt);
					}
					stringBuilder.Append(", themeCacheToken: \"");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(web.ThemeToken));
					stringBuilder.Append("\"");
					string themedCssFolderUrl = SPUtility.GetThemedCssFolderUrl();
					if (!string.IsNullOrEmpty(themedCssFolderUrl))
					{
						stringBuilder.Append(",\"themedCssFolderUrl\" : \"" + themedCssFolderUrl + "\"");
						StringCollection stringCollection = new StringCollection();
						StringCollection stringCollection2 = new StringCollection();
						HashSet<string> hashSet = new HashSet<string>();
						HashSet<string> hashSet2 = new HashSet<string>();
						ScriptLink.AddImageToCollection(stringCollection, "spcommon.png", hashSet);
						ScriptLink.AddImageToCollection(stringCollection, "ellipsis.11x11x32.png", hashSet);
						ScriptLink.AddImageToCollection(stringCollection, "O365BrandSuite.95x30x32.png", hashSet);
						ScriptLink.AddImageToCollection(stringCollection, "socialcommon.png", hashSet);
						ScriptLink.AddImageToCollection(stringCollection, "spnav.png", hashSet);
						SPWebPartManager webPartManager = web.WebPartManager;
						WebPartCollection webPartCollection = null;
						if (webPartManager != null)
						{
							webPartCollection = webPartManager.WebParts;
						}
						if (webPartCollection != null)
						{
							for (int i = 0; i < webPartCollection.Count; i++)
							{
								Microsoft.SharePoint.WebPartPages.WebPart webPart = webPartCollection[i] as Microsoft.SharePoint.WebPartPages.WebPart;
								if (webPart != null)
								{
									ScriptLink.AddWebpartThemedImagesToCollection(stringCollection, webPart.GetThemedImages(), hashSet);
									ScriptLink.AddWebpartThemedImagesToCollection(stringCollection2, webPart.GetThemedLocalizedImages(), hashSet2);
								}
							}
						}
						ScriptLink.GenerateThemedImageJson(stringCollection, stringCollection2, stringBuilder);
					}
					if (SPContext.Current != null && SPContext.Current.HasRemoteContext && SPContext.Current.GetRemoteContext().IsGroupRemoteContext)
					{
						stringBuilder.Append(", isGroup: true");
					}
					bool flag = SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsSiteAdmin;
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", isSiteAdmin: {0}", new object[] { flag ? "true" : "false" });
					string text3;
					string text4;
					int num;
					int num2;
					bool flag2;
					if (SPUtility.TryGetGridInformation(SPFarm.Local, out text3, out text4, out num, out num2, out flag2) && !string.IsNullOrEmpty(text4))
					{
						stringBuilder.Append(", env: \"");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text4));
						stringBuilder.Append("\"");
					}
					if (SPRequestModule.PageServerRedirectFeatureEnabled && HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(HttpContext.Current.Request.ServerVariables["ServerRedirectUrl"]))
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ", serverRedirectedUrl: \"{0}\"", new object[] { HttpContext.Current.Request.ServerVariables["ServerRedirectUrl"] }));
					}
					stringBuilder.Append("};");
					return stringBuilder.ToString();
				}
			}
			return string.Empty;
		}

		// Token: 0x06016D04 RID: 93444 RVA: 0x008B55C4 File Offset: 0x008B37C4
		internal static void SharePointClientJs_Register(Page page)
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered(page, typeof(ScriptLink), "pagecontextinfo") && !SPRibbon.ToolbarRibbonAdapterDataRenderingOnly)
			{
				string text = null;
				if (!SPKillSwitch.IsActivated(ScriptLink.UseSPPageContextInfoKillSwitch, "1/25/2017", "SwitchToSPPageContextInfoClass"))
				{
					text = SPPageContextInfo.Script;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = ScriptLink.GetPageContextInfoJs();
				}
				if (!string.IsNullOrEmpty(text))
				{
					SPPageContentManager.RegisterClientScriptBlock(page, typeof(ScriptLink), "pagecontextinfo", text);
				}
			}
		}

		// Token: 0x06016D05 RID: 93445 RVA: 0x008B5639 File Offset: 0x008B3839
		private static void AddImageToCollection(StringCollection themedImages, string imageToAdd, HashSet<string> addedThemedImages)
		{
			if (themedImages != null && (addedThemedImages == null || !addedThemedImages.Contains(imageToAdd)))
			{
				themedImages.Add(imageToAdd);
				if (addedThemedImages != null)
				{
					addedThemedImages.Add(imageToAdd);
				}
			}
		}

		// Token: 0x06016D06 RID: 93446 RVA: 0x008B5660 File Offset: 0x008B3860
		private static void AddWebpartThemedImagesToCollection(StringCollection themedImages, string[] webpartThemedImagesToAdd, HashSet<string> addedThemedImages)
		{
			if (webpartThemedImagesToAdd != null)
			{
				foreach (string text in webpartThemedImagesToAdd)
				{
					ScriptLink.AddImageToCollection(themedImages, text, addedThemedImages);
				}
			}
		}

		// Token: 0x06016D07 RID: 93447 RVA: 0x008B568C File Offset: 0x008B388C
		private static void GenerateThemedImageJson(StringCollection StandardImageFileNames, StringCollection LocalizedImageFileNames, StringBuilder sb)
		{
			if (sb == null)
			{
				return;
			}
			bool flag = StandardImageFileNames != null && StandardImageFileNames.Count > 0;
			bool flag2 = LocalizedImageFileNames != null && LocalizedImageFileNames.Count > 0;
			if (flag || flag2)
			{
				sb.Append(",\"themedImageFileNames\" : {");
				if (flag)
				{
					ScriptLink.GenerateThemedImageJsonChunk(StandardImageFileNames, SPUtility.ContextImagesRoot, sb);
				}
				if (flag2)
				{
					if (flag)
					{
						sb.Append(",");
					}
					ScriptLink.GenerateThemedImageJsonChunk(LocalizedImageFileNames, SPUtility.LocalizedContextImagesRoot, sb);
				}
				sb.Append("}");
			}
		}

		// Token: 0x06016D08 RID: 93448 RVA: 0x008B5708 File Offset: 0x008B3908
		private static void GenerateThemedImageJsonChunk(StringCollection ThemedImageFileNames, string ImageRootPath, StringBuilder sb)
		{
			if (ThemedImageFileNames == null || ThemedImageFileNames.Count == 0 || string.IsNullOrEmpty(ImageRootPath) || sb == null)
			{
				return;
			}
			bool flag = true;
			foreach (string text in ThemedImageFileNames)
			{
				if (flag)
				{
					flag = false;
					sb.Append("\"");
				}
				else
				{
					sb.Append(",\"");
				}
				int num = text.LastIndexOf('.');
				if (num > 0)
				{
					string text2 = text.Substring(0, num);
					sb.Append(text);
					sb.Append("\" : \"");
					sb.Append(SPUtility.GetThemedImageFileName(ImageRootPath + text, text2));
					sb.Append("\"");
				}
			}
		}

		// Token: 0x06016D09 RID: 93449 RVA: 0x008B57DC File Offset: 0x008B39DC
		private static ScriptLink.JapaneseEra[] GetJapaneseEras()
		{
			if (ScriptLink._japaneseEraCollection == null)
			{
				MethodInfo method = typeof(JapaneseCalendar).GetMethod("GetEraInfo", BindingFlags.Static | BindingFlags.NonPublic);
				object[] array = (object[])method.Invoke(null, null);
				Type type = Type.GetType("System.Globalization.EraInfo");
				FieldInfo field = type.GetField("eraName", BindingFlags.Instance | BindingFlags.NonPublic);
				FieldInfo field2 = type.GetField("ticks", BindingFlags.Instance | BindingFlags.NonPublic);
				ScriptLink.JapaneseEra[] array2 = new ScriptLink.JapaneseEra[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					object obj = array[i];
					string text = (string)field.GetValue(obj);
					long num = (long)field2.GetValue(obj);
					DateTime dateTime = new DateTime(num);
					int year = dateTime.Year;
					int month = dateTime.Month;
					int day = dateTime.Day;
					array2[i] = new ScriptLink.JapaneseEra(text, year, month, day);
				}
				ScriptLink._japaneseEraCollection = array2;
			}
			return ScriptLink._japaneseEraCollection;
		}

		// Token: 0x17006D74 RID: 28020
		// (get) Token: 0x06016D0A RID: 93450 RVA: 0x008B58C4 File Offset: 0x008B3AC4
		private string GlobalizationScript
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				SPContext spcontext = SPContext.Current;
				if (spcontext == null)
				{
					return null;
				}
				SPRegionalSettings regionalSettings = spcontext.RegionalSettings;
				stringBuilder.Append("var _spRegionalSettings={");
				stringBuilder.AppendFormat("adjustHijriDays:{0},", regionalSettings.AdjustHijriDays);
				stringBuilder.AppendFormat("calendarType:{0},", regionalSettings.CalendarType);
				stringBuilder.AppendFormat("firstDayOfWeek:{0},", regionalSettings.FirstDayOfWeek);
				stringBuilder.AppendFormat("firstWeekOfYear:{0},", regionalSettings.FirstWeekOfYear);
				stringBuilder.AppendFormat("localeId:{0},", regionalSettings.LocaleId);
				SPTimeZone timeZone = regionalSettings.TimeZone;
				DateTime utcNow = DateTime.UtcNow;
				DateTime dateTime = timeZone.UTCToLocalTime(utcNow);
				TimeSpan timeSpan = dateTime.Subtract(utcNow);
				IntlDate intlDate = new IntlDate(dateTime.Year, dateTime.Month, dateTime.Day);
				intlDate.CalendarType = (SPCalendarType)regionalSettings.CalendarType;
				int num = intlDate.Year;
				ISPCalendar localCalendar = SPIntlCal.GetLocalCalendar(intlDate.CalendarType);
				num += localCalendar.GetEraOffset(intlDate.Era);
				try
				{
					if (regionalSettings.DateOptions.CalendarType == SPCalendarType.Japan)
					{
						ScriptLink.JapaneseEra[] japaneseEras = ScriptLink.GetJapaneseEras();
						if (japaneseEras != null && japaneseEras.Length > 0)
						{
							stringBuilder.AppendFormat("japaneseEras:{0},", ScriptLink.JapaneseEra.SerializeJapaneseEras(japaneseEras));
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(0U, ULSCat.msoulscat_WSS_General, ex, "There was an error trying to aquire the Japanese Eras", new object[0]);
				}
				try
				{
					stringBuilder.AppendFormat("currentDateInLocalCalendar: new Date({0}, {1}, {2}),", num, intlDate.Month - 1, intlDate.Day);
				}
				catch (ArgumentException)
				{
				}
				stringBuilder.AppendFormat("showWeeks:{0},", regionalSettings.ShowWeeks ? "1" : "0");
				stringBuilder.AppendFormat("timeZone:'{0}',", timeSpan.ToString());
				stringBuilder.AppendFormat("timeZoneInHours:{0},", Math.Round(timeSpan.TotalHours, 2).ToString(CultureInfo.InvariantCulture));
				stringBuilder.AppendFormat("workDayEnd:{0},", regionalSettings.WorkDayEndHour);
				stringBuilder.AppendFormat("workDayStart:{0},", regionalSettings.WorkDayStartHour);
				stringBuilder.AppendFormat("workDays:'{0}',", SPUtility.BitsToString(regionalSettings.WorkDays, 7));
				stringBuilder.AppendFormat("time24:{0}", regionalSettings.Time24 ? "1" : "0");
				stringBuilder.Append("};");
				stringBuilder.Append(ScriptLink.SPClientGlobalizationCultureInfo.GetScriptBlock());
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06016D0B RID: 93451 RVA: 0x008B5B64 File Offset: 0x008B3D64
		private static void InitJs_Register(Page page)
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered(page, typeof(ScriptLink), "init-js-var") && SPContext.Current != null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("var g_presenceEnabled = ");
					stringBuilder.Append(web.Site.WebApplication.PresenceEnabled ? "true;" : "false;");
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							SPDiagnosticsService local = SPDiagnosticsService.Local;
							bool flag = ScriptLink.BrowserCEIPEnabled(local);
							string text = ScriptLink.BrowserQoSDataPoints(local);
							bool flag2 = !(text == "[]") && ScriptLink.BrowserCEIPQoSEnabled(local, flag);
							bool flag3 = ScriptLink.BrowserCEIPRUMEnabled(local, flag);
							stringBuilder.Append("\nvar g_wsaEnabled = ");
							stringBuilder.Append(flag ? "true;" : "false;\n");
							stringBuilder.Append("\nvar g_correlationId = '");
							stringBuilder.Append(ULS.CorrelationGetVisibleID().ToString());
							stringBuilder.Append("';\n");
							stringBuilder.Append("var g_wsaQoSEnabled = ");
							stringBuilder.Append(flag2 ? "true;" : "false;\n");
							stringBuilder.Append("var g_wsaQoSDataPoints = ");
							stringBuilder.Append(text);
							stringBuilder.Append(";\n");
							stringBuilder.Append("var g_wsaRUMEnabled = ");
							stringBuilder.Append(flag3 ? "true;" : "false;\n");
							int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
							stringBuilder.Append("var g_wsaLCID = ");
							stringBuilder.Append(lcid);
							stringBuilder.Append(";\n");
							string text2 = ((SPContext.Current.List == null) ? "null" : ((int)SPContext.Current.List.BaseTemplate).ToString(CultureInfo.InvariantCulture));
							stringBuilder.Append("var g_wsaListTemplateId = ");
							stringBuilder.Append(text2);
							stringBuilder.Append(";\n");
							string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.WebTemplateConfiguration);
							stringBuilder.Append("var g_wsaSiteTemplateId = '");
							stringBuilder.Append(text3);
							stringBuilder.Append("';\n");
						}
						catch (UnauthorizedAccessException)
						{
						}
					}
					if (!page.Items.Contains("ULSClientConfig") && ULSClientConfig.ReportingEnabled)
					{
						stringBuilder.Append(ULSClientConfig.GetULSScriptObject());
					}
					SPPageContentManager.RegisterClientScriptBlock(page, typeof(ScriptLink), "init-js-var", stringBuilder.ToString());
				}
			}
			ScriptLink.SharePointClientJs_Register(page);
		}

		// Token: 0x06016D0C RID: 93452 RVA: 0x008B5E24 File Offset: 0x008B4024
		internal static bool BrowserCEIPEnabled(SPDiagnosticsService ds)
		{
			bool flag = false;
			try
			{
				SPFarm local = SPFarm.Local;
				if (ds.CEIPEnabled && local.Services.GetValue<SPWebService>().BrowserCEIPEnabled)
				{
					SPSite site = SPContext.Current.Site;
					SPWebApplication webApplication = site.WebApplication;
					if (webApplication != null)
					{
						flag = webApplication.BrowserCEIPEnabled;
					}
				}
				if (flag && SQM.IsSqmThrottled(89U, 0))
				{
					flag = false;
				}
			}
			catch (Exception ex)
			{
				if (ex is UnauthorizedAccessException)
				{
					ULS.SendTraceTag(6420252U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to access Properties from SubscriptionSettings. Turning BSQM Off");
				}
				else
				{
					ULS.SendExceptionTag(6420253U, ULSCat.msoulscat_WSS_General, ex, "There was an error during the checking of BSQM opt in state", new object[0]);
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06016D0D RID: 93453 RVA: 0x008B5EDC File Offset: 0x008B40DC
		private static bool BrowserCEIPQoSEnabled(SPDiagnosticsService ds, bool browserCEIPEnabled)
		{
			bool flag = false;
			try
			{
				if (ds != null)
				{
					if (browserCEIPEnabled)
					{
						flag = ds.CEIPQoSExtractionEnabled;
					}
					else
					{
						flag = ds.CEIPQoSExtractionEnabled && ds.CEIPQoSEnabled;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6420254U, ULSCat.msoulscat_WSS_WebControls, ex, "There was an error during the checking of BSQM QoS flag", new object[0]);
			}
			ULS.SendTraceTag(6420255U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "fQoSEnabled is " + flag.ToString());
			return flag;
		}

		// Token: 0x06016D0E RID: 93454 RVA: 0x008B5F68 File Offset: 0x008B4168
		private static bool BrowserCEIPRUMEnabled(SPDiagnosticsService ds, bool browserCEIPEnabled)
		{
			bool flag = false;
			try
			{
				if (ds != null && browserCEIPEnabled)
				{
					flag = ds.ClientPerformanceMeasurementEnabled;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6420256U, ULSCat.msoulscat_WSS_General, ex, "There was an error during the checking of BSQM RUM flag", new object[0]);
			}
			ULS.SendTraceTag(6420257U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "fRUMEnabled is " + flag.ToString());
			return flag;
		}

		// Token: 0x06016D0F RID: 93455 RVA: 0x008B5FE0 File Offset: 0x008B41E0
		private static string BrowserQoSDataPoints(SPDiagnosticsService ds)
		{
			string text = string.Empty;
			try
			{
				if (ds != null && ds.CEIPQoSExtractCriterias != null && ds.CEIPQoSExtractCriterias.Count > 0)
				{
					Dictionary<uint, string> ceipqoSExtractCriterias = ds.CEIPQoSExtractCriterias;
					bool flag = true;
					text += "[";
					foreach (KeyValuePair<uint, string> keyValuePair in ceipqoSExtractCriterias)
					{
						if (!flag)
						{
							text += ",";
						}
						text += keyValuePair.Key.ToString(CultureInfo.InvariantCulture);
						flag = false;
					}
					text += "]";
				}
				else
				{
					text = "[]";
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6420258U, ULSCat.msoulscat_WSS_General, ex, "There was an error during the checking of BSQM QoS data points", new object[0]);
				text = "[]";
			}
			ULS.SendTraceTag(6420259U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "QoS data point list: " + text);
			return text;
		}

		// Token: 0x0400E8B8 RID: 59576
		private const string ContextControlRegistered = "sp-ScriptLinkControlRegistered";

		// Token: 0x0400E8B9 RID: 59577
		private const string ContextRendered = "sp-ScriptLinkRendered";

		// Token: 0x0400E8BA RID: 59578
		private const string MinimalContextKey = "sp-MinimalScriptKey";

		// Token: 0x0400E8BB RID: 59579
		private const string IsMinimal = "MinimalScriptMode";

		// Token: 0x0400E8BC RID: 59580
		private const string KeyScriptLinks = "sp-scriptlinks";

		// Token: 0x0400E8BD RID: 59581
		private const string KeyScriptLinkDict = "sp-scriptlinkdict";

		// Token: 0x0400E8BE RID: 59582
		private const string KeyProcScriptLinkList = "sp-procscriptlinkdict";

		// Token: 0x0400E8BF RID: 59583
		private const string KeyScriptLinkGlobalization = "sp-scriptlinkglobalization";

		// Token: 0x0400E8C0 RID: 59584
		private const string KeyAxdRefs = "sp-axdreferences";

		// Token: 0x0400E8C1 RID: 59585
		internal const string BlankJsName = "blank.js";

		// Token: 0x0400E8C2 RID: 59586
		internal const string MsAjaxBundle = "msajaxbundle.js";

		// Token: 0x0400E8C3 RID: 59587
		internal const string MsAjaxBundleDebug = "msajaxbundle.debug.js";

		// Token: 0x0400E8C4 RID: 59588
		internal const string MsFormBundle = "msformbundle.js";

		// Token: 0x0400E8C5 RID: 59589
		private string m_strName;

		// Token: 0x0400E8C6 RID: 59590
		private string m_language;

		// Token: 0x0400E8C7 RID: 59591
		private bool m_localizable = true;

		// Token: 0x0400E8C8 RID: 59592
		private bool m_manageAxdScripts = true;

		// Token: 0x0400E8C9 RID: 59593
		private bool m_defer;

		// Token: 0x0400E8CA RID: 59594
		private bool m_ondemand;

		// Token: 0x0400E8CB RID: 59595
		private bool m_deferSet;

		// Token: 0x0400E8CC RID: 59596
		private bool m_loadAfterUI;

		// Token: 0x0400E8CD RID: 59597
		private string m_UIVersion;

		// Token: 0x0400E8CE RID: 59598
		private bool m_enableCustomActions = true;

		// Token: 0x0400E8CF RID: 59599
		private ScriptManager _scriptManager;

		// Token: 0x0400E8D0 RID: 59600
		private bool m_LocalizableCompatibilityCheckDelayed;

		// Token: 0x0400E8D1 RID: 59601
		private static readonly object EmptyObject = new object();

		// Token: 0x0400E8D2 RID: 59602
		private static readonly Guid RegisterUpdateUrlWhenServerRedirectsKillSwitch = new Guid("DC0DFB52-4F4C-479D-9D07-43DE94F3123F");

		// Token: 0x0400E8D3 RID: 59603
		private static readonly Guid ServerReidrectUrlFallBackBugFixKillSwitch = new Guid("CE7CBB08-9E7A-47ED-927D-444C5ED7D589");

		// Token: 0x0400E8D4 RID: 59604
		private static readonly Guid ServerReidrectUrlLiteralEncodingKillSwitch = new Guid("04B8A7E8-120C-402E-84F2-0FC15A80645A");

		// Token: 0x0400E8D5 RID: 59605
		private static readonly ScriptLink.LoadTimeLevel[] LoadTimeLevels = (ScriptLink.LoadTimeLevel[])Enum.GetValues(typeof(ScriptLink.LoadTimeLevel));

		// Token: 0x0400E8D6 RID: 59606
		private static readonly ScriptLink.LoadTimeLevel[] LoadTimeLevelsByFlags = new ScriptLink.LoadTimeLevel[]
		{
			ScriptLink.LoadTimeLevel.Level1,
			ScriptLink.LoadTimeLevel.Level2,
			ScriptLink.LoadTimeLevel.Level3,
			ScriptLink.LoadTimeLevel.Level4,
			ScriptLink.LoadTimeLevel.Level5,
			ScriptLink.LoadTimeLevel.Level6,
			ScriptLink.LoadTimeLevel.Level5,
			ScriptLink.LoadTimeLevel.Level6,
			ScriptLink.LoadTimeLevel.Level7,
			ScriptLink.LoadTimeLevel.Level8,
			ScriptLink.LoadTimeLevel.Level7,
			ScriptLink.LoadTimeLevel.Level8,
			ScriptLink.LoadTimeLevel.Level7,
			ScriptLink.LoadTimeLevel.Level8,
			ScriptLink.LoadTimeLevel.Level7,
			ScriptLink.LoadTimeLevel.Level8
		};

		// Token: 0x0400E8D7 RID: 59607
		private static SPVolatileCache<string, ScriptLink.ScriptDependency> s_scriptDependencies = new SPVolatileCache<string, ScriptLink.ScriptDependency>("Script Dependency Cache");

		// Token: 0x0400E8D8 RID: 59608
		internal static readonly Guid UseSPPageContextInfoKillSwitch = new Guid("6EB69E36-B2A0-4705-BC95-4A35A7A53AD7");

		// Token: 0x0400E8D9 RID: 59609
		private static ScriptLink.JapaneseEra[] _japaneseEraCollection;

		// Token: 0x02002435 RID: 9269
		private class OpenScriptReference : ScriptReference
		{
			// Token: 0x06016D12 RID: 93458 RVA: 0x008B61EC File Offset: 0x008B43EC
			public OpenScriptReference(ScriptReference reference)
			{
				base.Assembly = reference.Assembly;
				base.Name = reference.Name;
				base.Path = reference.Path;
				base.ResourceUICultures = reference.ResourceUICultures;
				base.ScriptMode = reference.ScriptMode;
			}

			// Token: 0x06016D13 RID: 93459 RVA: 0x008B623B File Offset: 0x008B443B
			public string GetUrl(ScriptManager scriptManager)
			{
				if (string.IsNullOrEmpty(base.Path))
				{
					return base.GetUrl(scriptManager, true);
				}
				return scriptManager.ResolveClientUrl(base.Path);
			}
		}

		// Token: 0x02002436 RID: 9270
		private enum LoadTimeLevel
		{
			// Token: 0x0400E8DD RID: 59613
			Level1,
			// Token: 0x0400E8DE RID: 59614
			Level2,
			// Token: 0x0400E8DF RID: 59615
			Level3,
			// Token: 0x0400E8E0 RID: 59616
			Level4,
			// Token: 0x0400E8E1 RID: 59617
			Level5,
			// Token: 0x0400E8E2 RID: 59618
			Level6,
			// Token: 0x0400E8E3 RID: 59619
			Level7 = 8,
			// Token: 0x0400E8E4 RID: 59620
			Level8
		}

		// Token: 0x02002437 RID: 9271
		internal class ScriptLinkInfo
		{
			// Token: 0x06016D14 RID: 93460 RVA: 0x008B6260 File Offset: 0x008B4460
			public ScriptLinkInfo(Control control, string name, bool localizable, bool defer, bool loadAfterUI, string language, bool loadInlineLast = false, bool ignoreFileNotFound = false, string alternateName = null, bool includedForExpFeature = false, string expFeatureIdStr = null)
			{
				this.m_control = control;
				this.m_filename = ScriptLink.ExtractFilename(name);
				this.m_sideBySideToken = SPUtility.SideBySideToken;
				this.m_localizable = localizable;
				this.m_defer = defer;
				this.m_loadAfterUI = loadAfterUI;
				this.m_language = language;
				this.m_loadInlineLast = loadInlineLast;
				this.m_ignoreFileNotFound = ignoreFileNotFound;
				this.AlternateName = ScriptLink.ExtractFilename(alternateName);
				this.IncludedForExpFeature = includedForExpFeature;
				this.ExpFeatureIdStr = expFeatureIdStr;
				if (SPUtility.IsScriptResourceReference(name))
				{
					this.AddSections(ScriptLink.ExtractSections(name));
				}
				ScriptLink.AssertLocalizableCompatibility(name, localizable);
			}

			// Token: 0x17006D75 RID: 28021
			// (get) Token: 0x06016D15 RID: 93461 RVA: 0x008B6303 File Offset: 0x008B4503
			public Control Control
			{
				get
				{
					return this.m_control;
				}
			}

			// Token: 0x17006D76 RID: 28022
			// (get) Token: 0x06016D16 RID: 93462 RVA: 0x008B630B File Offset: 0x008B450B
			public string Key
			{
				get
				{
					return ScriptLink.ScriptLinkInfo.GetKeyName(this.m_filename, this.m_localizable);
				}
			}

			// Token: 0x06016D17 RID: 93463 RVA: 0x008B631E File Offset: 0x008B451E
			internal static string GetKeyName(string filename, bool localizable)
			{
				return filename.ToUpperInvariant() + localizable.ToString();
			}

			// Token: 0x17006D77 RID: 28023
			// (get) Token: 0x06016D18 RID: 93464 RVA: 0x008B6332 File Offset: 0x008B4532
			public string Filename
			{
				get
				{
					return this.m_filename;
				}
			}

			// Token: 0x17006D78 RID: 28024
			// (get) Token: 0x06016D19 RID: 93465 RVA: 0x008B633A File Offset: 0x008B453A
			internal string SideBySideToken
			{
				get
				{
					return this.m_sideBySideToken;
				}
			}

			// Token: 0x17006D79 RID: 28025
			// (get) Token: 0x06016D1A RID: 93466 RVA: 0x008B6342 File Offset: 0x008B4542
			public IEnumerable<string> Sections
			{
				get
				{
					if (this.m_sections != null)
					{
						return this.m_sections;
					}
					return new string[0];
				}
			}

			// Token: 0x17006D7A RID: 28026
			// (get) Token: 0x06016D1B RID: 93467 RVA: 0x008B6359 File Offset: 0x008B4559
			public bool Localizable
			{
				get
				{
					return this.m_localizable;
				}
			}

			// Token: 0x17006D7B RID: 28027
			// (get) Token: 0x06016D1C RID: 93468 RVA: 0x008B6361 File Offset: 0x008B4561
			public string Language
			{
				get
				{
					return this.m_language;
				}
			}

			// Token: 0x17006D7C RID: 28028
			// (get) Token: 0x06016D1D RID: 93469 RVA: 0x008B6369 File Offset: 0x008B4569
			// (set) Token: 0x06016D1E RID: 93470 RVA: 0x008B6371 File Offset: 0x008B4571
			public bool Defer
			{
				get
				{
					return this.m_defer;
				}
				set
				{
					this.m_defer = value;
				}
			}

			// Token: 0x17006D7D RID: 28029
			// (get) Token: 0x06016D1F RID: 93471 RVA: 0x008B637A File Offset: 0x008B457A
			// (set) Token: 0x06016D20 RID: 93472 RVA: 0x008B638C File Offset: 0x008B458C
			public bool LoadAfterUI
			{
				get
				{
					return this.m_defer || this.m_loadAfterUI;
				}
				set
				{
					this.m_loadAfterUI = value;
				}
			}

			// Token: 0x17006D7E RID: 28030
			// (get) Token: 0x06016D21 RID: 93473 RVA: 0x008B6395 File Offset: 0x008B4595
			// (set) Token: 0x06016D22 RID: 93474 RVA: 0x008B639D File Offset: 0x008B459D
			public string ClientTag
			{
				get
				{
					return this.m_clientTag;
				}
				set
				{
					this.m_clientTag = value;
				}
			}

			// Token: 0x17006D7F RID: 28031
			// (get) Token: 0x06016D23 RID: 93475 RVA: 0x008B63A6 File Offset: 0x008B45A6
			// (set) Token: 0x06016D24 RID: 93476 RVA: 0x008B63AE File Offset: 0x008B45AE
			public bool IgnoreFileNotFound
			{
				get
				{
					return this.m_ignoreFileNotFound;
				}
				set
				{
					this.m_ignoreFileNotFound = value;
				}
			}

			// Token: 0x17006D80 RID: 28032
			// (get) Token: 0x06016D25 RID: 93477 RVA: 0x008B63B7 File Offset: 0x008B45B7
			// (set) Token: 0x06016D26 RID: 93478 RVA: 0x008B63BF File Offset: 0x008B45BF
			public bool LoadInlineLast
			{
				get
				{
					return this.m_loadInlineLast;
				}
				set
				{
					this.m_loadInlineLast = value;
				}
			}

			// Token: 0x17006D81 RID: 28033
			// (get) Token: 0x06016D27 RID: 93479 RVA: 0x008B63C8 File Offset: 0x008B45C8
			// (set) Token: 0x06016D28 RID: 93480 RVA: 0x008B63D0 File Offset: 0x008B45D0
			public bool OnDemand
			{
				get
				{
					return this.m_onDemand;
				}
				set
				{
					this.m_onDemand = value;
				}
			}

			// Token: 0x17006D82 RID: 28034
			// (get) Token: 0x06016D29 RID: 93481 RVA: 0x008B63D9 File Offset: 0x008B45D9
			// (set) Token: 0x06016D2A RID: 93482 RVA: 0x008B63E1 File Offset: 0x008B45E1
			public string OnDemandKey
			{
				get
				{
					return this.m_onDemandKey;
				}
				set
				{
					this.m_onDemandKey = value;
				}
			}

			// Token: 0x17006D83 RID: 28035
			// (get) Token: 0x06016D2B RID: 93483 RVA: 0x008B63EA File Offset: 0x008B45EA
			// (set) Token: 0x06016D2C RID: 93484 RVA: 0x008B63F2 File Offset: 0x008B45F2
			internal string AlternateName { get; set; }

			// Token: 0x17006D84 RID: 28036
			// (get) Token: 0x06016D2D RID: 93485 RVA: 0x008B63FB File Offset: 0x008B45FB
			// (set) Token: 0x06016D2E RID: 93486 RVA: 0x008B6403 File Offset: 0x008B4603
			internal bool IncludedForExpFeature { get; set; }

			// Token: 0x17006D85 RID: 28037
			// (get) Token: 0x06016D2F RID: 93487 RVA: 0x008B640C File Offset: 0x008B460C
			// (set) Token: 0x06016D30 RID: 93488 RVA: 0x008B6414 File Offset: 0x008B4614
			internal string ExpFeatureIdStr { get; set; }

			// Token: 0x06016D31 RID: 93489 RVA: 0x008B6420 File Offset: 0x008B4620
			public void AddSections(IEnumerable<string> additionalSections)
			{
				if (SPUtility.IsScriptResourceReference(this.Filename) && additionalSections != null && additionalSections.Count<string>() != 0)
				{
					this.m_sections = (this.Sections.Any<string>() ? this.Sections.Union<string>(additionalSections) : additionalSections.Distinct<string>()).ToArray<string>();
				}
			}

			// Token: 0x06016D32 RID: 93490 RVA: 0x008B6474 File Offset: 0x008B4674
			public string ToScriptUrl(Page page)
			{
				bool flag = false;
				ScriptManager current = ScriptManager.GetCurrent(page);
				if (current != null && current.IsDebuggingEnabled && !string.Equals(this.Filename, "blank.js"))
				{
					flag = true;
				}
				return this.ToScriptUrl(flag);
			}

			// Token: 0x06016D33 RID: 93491 RVA: 0x008B64B0 File Offset: 0x008B46B0
			public string ToScriptUrl(bool useDebugJs)
			{
				string text = this.Filename;
				if (!string.IsNullOrEmpty(this.AlternateName) && !string.IsNullOrEmpty(this.ExpFeatureIdStr) && ((!this.IncludedForExpFeature && !ScriptLink.IsExpFeatureEnabled(this.ExpFeatureIdStr)) || (this.IncludedForExpFeature && ScriptLink.IsExpFeatureEnabled(this.ExpFeatureIdStr))))
				{
					text = this.AlternateName;
				}
				string text2;
				if (SPUtility.IsScriptResourceReference(text))
				{
					text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeScriptResourceUrl(text + ((!this.Sections.Any<string>()) ? string.Empty : ("?" + SPUtility.EnumerableToString<string>(this.Sections, ","))), this.m_sideBySideToken), true);
					this.m_language = "javascript";
					if (!string.IsNullOrEmpty(text2) && -1 == text2.IndexOf("SCRIPTRESX.ASHX", StringComparison.OrdinalIgnoreCase))
					{
						text2 = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text2);
					}
				}
				else
				{
					bool flag = this.Localizable;
					if (ScriptLink.ScriptLinkInfo.MigratedCoreJSFiles.Contains(text))
					{
						flag = !SPUtility.IsCompatibilityLevel15Up;
					}
					if (useDebugJs)
					{
						text = ScriptLink.ScriptLinkInfo.GetDebugJsFileName(text, this.m_sideBySideToken, flag);
						if (string.IsNullOrEmpty(text))
						{
							text = this.Filename;
						}
					}
					if (!SPUtility.IsAxdReference(text) && !text.Contains("?") && !ScriptLink.ScriptLinkInfo.NonASCII.IsMatch(text))
					{
						text = text.ToLowerInvariant();
					}
					if (text.StartsWith("~", StringComparison.OrdinalIgnoreCase))
					{
						text2 = SPHttpUtility.UrlPathEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text), false);
					}
					else
					{
						if (!this.IgnoreFileNotFound)
						{
							text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl(text, this.SideBySideToken, flag), true);
						}
						else
						{
							try
							{
								text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.MakeBrowserCacheSafeLayoutsUrl(text, this.SideBySideToken, flag), true);
							}
							catch (SPException)
							{
								text2 = string.Empty;
							}
						}
						text2 = SPUtility.TransformLayoutsUrlToCdnUrlIfAppropriate(text2);
					}
				}
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(this.ClientTag))
				{
					char c = ((text2.IndexOf('?') == -1) ? '?' : '&');
					StringBuilder stringBuilder = new StringBuilder(text2);
					stringBuilder.Append(c);
					stringBuilder.Append("ctag=");
					stringBuilder.Append(this.ClientTag);
					text2 = stringBuilder.ToString();
				}
				return text2;
			}

			// Token: 0x06016D34 RID: 93492 RVA: 0x008B66C4 File Offset: 0x008B48C4
			public string ToScriptBlock(Page page)
			{
				string text = SPHttpUtility.HtmlUrlAttributeEncode(this.ToScriptUrl(page));
				if (string.IsNullOrEmpty(text))
				{
					return string.Empty;
				}
				if (!this.OnDemand)
				{
					string text2;
					if (!string.IsNullOrEmpty(this.Language))
					{
						text2 = "<script type=\"text/javascript\" src=\"" + text + "\"";
						text2 += "></script>";
					}
					else
					{
						text2 = "<script src=\"" + text + "\"";
						text2 += "></script>";
					}
					return text2;
				}
				if (DeltaPage.IsStartPage)
				{
					return string.Empty;
				}
				return this.ToOnDemandBlock(page, true);
			}

			// Token: 0x06016D35 RID: 93493 RVA: 0x008B6754 File Offset: 0x008B4954
			internal string ToOnDemandBlock(Page page, bool bAddScriptTag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (bAddScriptTag)
				{
					stringBuilder.Append("<script type=\"text/javascript\">");
				}
				string text = "RegisterSod(\"{0}\", \"{1}\");";
				stringBuilder.AppendFormat(text, this.OnDemandKey, SPHttpUtility.EcmaScriptStringLiteralEncode(this.ToScriptUrl(page)));
				ScriptLink.RenderOnDemandDependency(page, stringBuilder, this);
				if (bAddScriptTag)
				{
					stringBuilder.Append("</script>");
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06016D36 RID: 93494 RVA: 0x008B67B4 File Offset: 0x008B49B4
			internal static string GetDebugJsFileName(string name, string sideBySideToken, bool localizable)
			{
				name = name.ToLowerInvariant();
				if (!name.EndsWith(".js"))
				{
					return null;
				}
				if (name.EndsWith(".debug.js"))
				{
					return null;
				}
				int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
				string text = contextCompatibilityLevel.ToString(CultureInfo.InvariantCulture) + "|" + name;
				string text2 = ScriptLink.ScriptLinkInfo.s_debugJsFiles[text];
				if (text2 == null)
				{
					text2 = ScriptLink.ScriptLinkInfo.CheckForDebugJsFile(name, sideBySideToken, localizable, contextCompatibilityLevel);
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					ScriptLink.ScriptLinkInfo.s_debugJsFiles[text] = text2;
				}
				return text2;
			}

			// Token: 0x06016D37 RID: 93495 RVA: 0x008B6834 File Offset: 0x008B4A34
			private static string CheckForDebugJsFile(string name, string sideBySideToken, bool localizable, int contextCompatibilityLevel)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				string text = name.Substring(0, name.Length - 3) + ".debug.js";
				string text2 = SPUtility.GetVersionedGenericSetupPath("Template\\layouts", contextCompatibilityLevel) + "\\";
				if (!string.IsNullOrEmpty(sideBySideToken))
				{
					text2 = text2 + sideBySideToken + "\\";
				}
				if (localizable)
				{
					uint lcid = (uint)Thread.CurrentThread.CurrentUICulture.LCID;
					string text3 = text2 + lcid.ToString(CultureInfo.InvariantCulture) + "\\" + text;
					if (ScriptLink.ScriptLinkInfo.DoesFileExist(text3))
					{
						return text;
					}
					if (contextWeb != null && (long)contextWeb.Language != (long)((ulong)lcid))
					{
						text3 = text2 + contextWeb.Language.ToString(CultureInfo.InvariantCulture) + "\\" + text;
						if (ScriptLink.ScriptLinkInfo.DoesFileExist(text3))
						{
							return text;
						}
					}
				}
				else
				{
					string text3 = text2 + text;
					if (ScriptLink.ScriptLinkInfo.DoesFileExist(text3))
					{
						return text;
					}
				}
				return null;
			}

			// Token: 0x06016D38 RID: 93496 RVA: 0x008B6918 File Offset: 0x008B4B18
			private static bool DoesFileExist(string fileFullName)
			{
				bool flag;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						flag = File.Exists(fileFullName);
					}
				}
				catch
				{
					throw;
				}
				return flag;
			}

			// Token: 0x0400E8E5 RID: 59621
			private Control m_control;

			// Token: 0x0400E8E6 RID: 59622
			private string m_filename;

			// Token: 0x0400E8E7 RID: 59623
			private string m_sideBySideToken;

			// Token: 0x0400E8E8 RID: 59624
			private IEnumerable<string> m_sections;

			// Token: 0x0400E8E9 RID: 59625
			private bool m_localizable;

			// Token: 0x0400E8EA RID: 59626
			private string m_language;

			// Token: 0x0400E8EB RID: 59627
			private bool m_defer;

			// Token: 0x0400E8EC RID: 59628
			private bool m_loadAfterUI;

			// Token: 0x0400E8ED RID: 59629
			private string m_clientTag;

			// Token: 0x0400E8EE RID: 59630
			private bool m_ignoreFileNotFound;

			// Token: 0x0400E8EF RID: 59631
			private bool m_loadInlineLast;

			// Token: 0x0400E8F0 RID: 59632
			private bool m_onDemand;

			// Token: 0x0400E8F1 RID: 59633
			private string m_onDemandKey = string.Empty;

			// Token: 0x0400E8F2 RID: 59634
			private static Regex NonASCII = new Regex("[^\\u0000-\\u007F]", RegexOptions.Compiled);

			// Token: 0x0400E8F3 RID: 59635
			internal static readonly HashSet<string> MigratedCoreJSFiles = new HashSet<string>
			{
				"bform.js", "bpstd.js", "commonvalidation.js", "core.js", "ctp.js", "cvtp.js", "form.js", "groupboard.js", "ie50up.js", "ie55up.js",
				"imglib.js", "init.js", "menu.js", "non_ie.js", "ows.js", "owsbrows.js", "timecard.js", "xtp.js"
			};

			// Token: 0x0400E8F4 RID: 59636
			private static SPVolatileCache<string, string> s_debugJsFiles = new SPVolatileCache<string, string>("Debug JS File Cache");
		}

		// Token: 0x02002438 RID: 9272
		private class ScriptDependentFile
		{
			// Token: 0x06016D3A RID: 93498 RVA: 0x008B6A70 File Offset: 0x008B4C70
			public ScriptDependentFile(string name, bool localized, bool loadDependency)
			{
				this.Name = name;
				this.Localized = localized;
				this.LoadDependency = loadDependency;
			}

			// Token: 0x06016D3B RID: 93499 RVA: 0x008B6A8D File Offset: 0x008B4C8D
			internal ScriptDependentFile(string name, bool localized, bool loadDependency, bool includedForExpFeature, string expFeatureIdStr)
			{
				this.Name = name;
				this.Localized = localized;
				this.LoadDependency = loadDependency;
				this.IncludedForExpFeature = includedForExpFeature;
				this.ExpFeatureIdStr = expFeatureIdStr;
			}

			// Token: 0x0400E8F8 RID: 59640
			public string Name;

			// Token: 0x0400E8F9 RID: 59641
			public bool Localized;

			// Token: 0x0400E8FA RID: 59642
			public bool LoadDependency;

			// Token: 0x0400E8FB RID: 59643
			internal bool IncludedForExpFeature;

			// Token: 0x0400E8FC RID: 59644
			internal string ExpFeatureIdStr;
		}

		// Token: 0x02002439 RID: 9273
		private class ScriptDependency
		{
			// Token: 0x06016D3C RID: 93500 RVA: 0x008B6ABA File Offset: 0x008B4CBA
			public ScriptDependency(List<ScriptLink.ScriptDependentFile> depFiles)
			{
				this.DependentFiles = depFiles;
			}

			// Token: 0x17006D86 RID: 28038
			// (get) Token: 0x06016D3D RID: 93501 RVA: 0x008B6AC9 File Offset: 0x008B4CC9
			// (set) Token: 0x06016D3E RID: 93502 RVA: 0x008B6AD1 File Offset: 0x008B4CD1
			public string OnDemandKey { get; set; }

			// Token: 0x17006D87 RID: 28039
			// (get) Token: 0x06016D3F RID: 93503 RVA: 0x008B6ADA File Offset: 0x008B4CDA
			// (set) Token: 0x06016D40 RID: 93504 RVA: 0x008B6AE2 File Offset: 0x008B4CE2
			internal string AlternateName { get; set; }

			// Token: 0x17006D88 RID: 28040
			// (get) Token: 0x06016D41 RID: 93505 RVA: 0x008B6AEB File Offset: 0x008B4CEB
			// (set) Token: 0x06016D42 RID: 93506 RVA: 0x008B6AF3 File Offset: 0x008B4CF3
			internal bool IncludedForExpFeature { get; set; }

			// Token: 0x17006D89 RID: 28041
			// (get) Token: 0x06016D43 RID: 93507 RVA: 0x008B6AFC File Offset: 0x008B4CFC
			// (set) Token: 0x06016D44 RID: 93508 RVA: 0x008B6B04 File Offset: 0x008B4D04
			internal string ExpFeatureIdStr { get; set; }

			// Token: 0x0400E8FD RID: 59645
			public List<ScriptLink.ScriptDependentFile> DependentFiles;
		}

		// Token: 0x0200243A RID: 9274
		[DataContract]
		private class SPClientGlobalizationCultureInfo
		{
			// Token: 0x06016D45 RID: 93509 RVA: 0x008B6B10 File Offset: 0x008B4D10
			private SPClientGlobalizationCultureInfo()
			{
				SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)regionalSettings.LocaleId);
				this.name = cultureInfo.Name;
				this.numberFormat = new ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetNumberFormat(cultureInfo.NumberFormat);
				this.dateTimeFormat = new ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetDateTimeFormat(regionalSettings);
			}

			// Token: 0x06016D46 RID: 93510 RVA: 0x008B6B64 File Offset: 0x008B4D64
			public static string GetScriptBlock()
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ScriptLink.SPClientGlobalizationCultureInfo), new Type[]
				{
					typeof(ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetCalendar),
					typeof(ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetDateTimeFormat),
					typeof(ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetNumberFormat)
				});
				string @string;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					dataContractJsonSerializer.WriteObject(memoryStream, new ScriptLink.SPClientGlobalizationCultureInfo());
					@string = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
				return string.Format(CultureInfo.InvariantCulture, "Sys.CultureInfo.CurrentCulture = (function(a){{return new Sys.CultureInfo(a.name,a.numberFormat,a.dateTimeFormat)}})({0});", new object[] { @string });
			}

			// Token: 0x0400E902 RID: 59650
			[DataMember]
			private string name;

			// Token: 0x0400E903 RID: 59651
			[DataMember]
			private ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetNumberFormat numberFormat;

			// Token: 0x0400E904 RID: 59652
			[DataMember]
			private ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetDateTimeFormat dateTimeFormat;

			// Token: 0x0200243B RID: 9275
			[DataContract]
			private class AjaxDotNetNumberFormat
			{
				// Token: 0x06016D47 RID: 93511 RVA: 0x008B6C10 File Offset: 0x008B4E10
				public AjaxDotNetNumberFormat(NumberFormatInfo nfi)
				{
					this.CurrencyDecimalDigits = nfi.CurrencyDecimalDigits;
					this.CurrencyDecimalSeparator = nfi.CurrencyDecimalSeparator;
					this.IsReadOnly = nfi.IsReadOnly;
					this.CurrencyGroupSizes = nfi.CurrencyGroupSizes;
					this.NumberGroupSizes = nfi.NumberGroupSizes;
					this.PercentGroupSizes = nfi.PercentGroupSizes;
					this.CurrencyGroupSeparator = nfi.CurrencyGroupSeparator;
					this.CurrencySymbol = nfi.CurrencySymbol;
					this.NaNSymbol = nfi.NaNSymbol;
					this.CurrencyNegativePattern = nfi.CurrencyNegativePattern;
					this.NumberNegativePattern = nfi.NumberNegativePattern;
					this.PercentPositivePattern = nfi.PercentPositivePattern;
					this.PercentNegativePattern = nfi.PercentNegativePattern;
					this.NegativeInfinitySymbol = nfi.NegativeInfinitySymbol;
					this.NegativeSign = nfi.NegativeSign;
					this.NumberDecimalDigits = nfi.NumberDecimalDigits;
					this.NumberDecimalSeparator = nfi.NumberDecimalSeparator;
					this.NumberGroupSeparator = nfi.NumberGroupSeparator;
					this.CurrencyPositivePattern = nfi.CurrencyPositivePattern;
					this.PositiveInfinitySymbol = nfi.PositiveInfinitySymbol;
					this.PositiveSign = nfi.PositiveSign;
					this.PercentDecimalDigits = nfi.PercentDecimalDigits;
					this.PercentDecimalSeparator = nfi.PercentDecimalSeparator;
					this.PercentGroupSeparator = nfi.PercentGroupSeparator;
					this.PercentSymbol = nfi.PercentSymbol;
					this.PerMilleSymbol = nfi.PerMilleSymbol;
					this.NativeDigits = nfi.NativeDigits;
					this.DigitSubstitution = (int)nfi.DigitSubstitution;
				}

				// Token: 0x0400E905 RID: 59653
				[DataMember]
				public int CurrencyDecimalDigits;

				// Token: 0x0400E906 RID: 59654
				[DataMember]
				public string CurrencyDecimalSeparator;

				// Token: 0x0400E907 RID: 59655
				[DataMember]
				public bool IsReadOnly;

				// Token: 0x0400E908 RID: 59656
				[DataMember]
				public int[] CurrencyGroupSizes;

				// Token: 0x0400E909 RID: 59657
				[DataMember]
				public int[] NumberGroupSizes;

				// Token: 0x0400E90A RID: 59658
				[DataMember]
				public int[] PercentGroupSizes;

				// Token: 0x0400E90B RID: 59659
				[DataMember]
				public string CurrencyGroupSeparator;

				// Token: 0x0400E90C RID: 59660
				[DataMember]
				public string CurrencySymbol;

				// Token: 0x0400E90D RID: 59661
				[DataMember]
				public string NaNSymbol;

				// Token: 0x0400E90E RID: 59662
				[DataMember]
				public int CurrencyNegativePattern;

				// Token: 0x0400E90F RID: 59663
				[DataMember]
				public int NumberNegativePattern;

				// Token: 0x0400E910 RID: 59664
				[DataMember]
				public int PercentPositivePattern;

				// Token: 0x0400E911 RID: 59665
				[DataMember]
				public int PercentNegativePattern;

				// Token: 0x0400E912 RID: 59666
				[DataMember]
				public string NegativeInfinitySymbol;

				// Token: 0x0400E913 RID: 59667
				[DataMember]
				public string NegativeSign;

				// Token: 0x0400E914 RID: 59668
				[DataMember]
				public int NumberDecimalDigits;

				// Token: 0x0400E915 RID: 59669
				[DataMember]
				public string NumberDecimalSeparator;

				// Token: 0x0400E916 RID: 59670
				[DataMember]
				public string NumberGroupSeparator;

				// Token: 0x0400E917 RID: 59671
				[DataMember]
				public int CurrencyPositivePattern;

				// Token: 0x0400E918 RID: 59672
				[DataMember]
				public string PositiveInfinitySymbol;

				// Token: 0x0400E919 RID: 59673
				[DataMember]
				public string PositiveSign;

				// Token: 0x0400E91A RID: 59674
				[DataMember]
				public int PercentDecimalDigits;

				// Token: 0x0400E91B RID: 59675
				[DataMember]
				public string PercentDecimalSeparator;

				// Token: 0x0400E91C RID: 59676
				[DataMember]
				public string PercentGroupSeparator;

				// Token: 0x0400E91D RID: 59677
				[DataMember]
				public string PercentSymbol;

				// Token: 0x0400E91E RID: 59678
				[DataMember]
				public string PerMilleSymbol;

				// Token: 0x0400E91F RID: 59679
				[DataMember]
				public string[] NativeDigits;

				// Token: 0x0400E920 RID: 59680
				[DataMember]
				public int DigitSubstitution;
			}

			// Token: 0x0200243C RID: 9276
			[DataContract]
			private class AjaxDotNetDateTimeFormat
			{
				// Token: 0x06016D48 RID: 93512 RVA: 0x008B6D74 File Offset: 0x008B4F74
				public AjaxDotNetDateTimeFormat(SPRegionalSettings rs)
				{
					DateOptions dateOptions = rs.DateOptions;
					this.AMDesignator = dateOptions.AMDesignator;
					this.Calendar = new ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetCalendar(dateOptions.Calendar);
					this.DateSeparator = dateOptions.DateSeparator;
					this.FirstDayOfWeek = dateOptions.FirstDayOfWeek;
					this.CalendarWeekRule = (int)dateOptions.DateTimeFormat.CalendarWeekRule;
					this.FullDateTimePattern = dateOptions.LongDatePattern + " " + dateOptions.GetLongTimePattern(rs.Time24);
					this.LongDatePattern = dateOptions.LongDatePattern;
					this.LongTimePattern = dateOptions.GetLongTimePattern(rs.Time24);
					this.MonthDayPattern = dateOptions.MonthDayPattern;
					this.PMDesignator = dateOptions.PMDesignator;
					this.RFC1123Pattern = dateOptions.DateTimeFormat.RFC1123Pattern;
					this.ShortDatePattern = dateOptions.ShortDatePattern;
					this.ShortTimePattern = dateOptions.GetShortTimePattern(rs.Time24);
					this.SortableDateTimePattern = dateOptions.DateTimeFormat.SortableDateTimePattern;
					this.TimeSeparator = dateOptions.TimeSeparator;
					this.UniversalSortableDateTimePattern = dateOptions.DateTimeFormat.UniversalSortableDateTimePattern;
					this.YearMonthPattern = dateOptions.DateTimeFormat.YearMonthPattern;
					this.AbbreviatedDayNames = dateOptions.GetDaysAbbreviation();
					this.ShortestDayNames = dateOptions.GetDaysSuperShortAbbreviation();
					this.DayNames = dateOptions.DayNames;
					this.AbbreviatedMonthNames = dateOptions.GetMonthNamesAbbreviation();
					this.MonthNames = dateOptions.GetMonthNames();
					this.IsReadOnly = true;
					this.NativeCalendarName = dateOptions.DateTimeFormat.NativeCalendarName;
					this.AbbreviatedMonthGenitiveNames = dateOptions.DateTimeFormat.AbbreviatedMonthGenitiveNames;
					this.MonthGenitiveNames = dateOptions.DateTimeFormat.MonthGenitiveNames;
					this.AbbreviatedLeapMonthNames = dateOptions.GetLeapMonthNamesAbbreviation();
					this.LeapMonthNames = dateOptions.GetLeapMonthNames();
					this.eras = dateOptions.JsonEraList;
				}

				// Token: 0x0400E921 RID: 59681
				[DataMember]
				public string AMDesignator;

				// Token: 0x0400E922 RID: 59682
				[DataMember]
				public ScriptLink.SPClientGlobalizationCultureInfo.AjaxDotNetCalendar Calendar;

				// Token: 0x0400E923 RID: 59683
				[DataMember]
				public string DateSeparator;

				// Token: 0x0400E924 RID: 59684
				[DataMember]
				public int FirstDayOfWeek;

				// Token: 0x0400E925 RID: 59685
				[DataMember]
				public int CalendarWeekRule;

				// Token: 0x0400E926 RID: 59686
				[DataMember]
				public string FullDateTimePattern;

				// Token: 0x0400E927 RID: 59687
				[DataMember]
				public string LongDatePattern;

				// Token: 0x0400E928 RID: 59688
				[DataMember]
				public string LongTimePattern;

				// Token: 0x0400E929 RID: 59689
				[DataMember]
				public string MonthDayPattern;

				// Token: 0x0400E92A RID: 59690
				[DataMember]
				public string PMDesignator;

				// Token: 0x0400E92B RID: 59691
				[DataMember]
				public string RFC1123Pattern;

				// Token: 0x0400E92C RID: 59692
				[DataMember]
				public string ShortDatePattern;

				// Token: 0x0400E92D RID: 59693
				[DataMember]
				public string ShortTimePattern;

				// Token: 0x0400E92E RID: 59694
				[DataMember]
				public string SortableDateTimePattern;

				// Token: 0x0400E92F RID: 59695
				[DataMember]
				public string TimeSeparator;

				// Token: 0x0400E930 RID: 59696
				[DataMember]
				public string UniversalSortableDateTimePattern;

				// Token: 0x0400E931 RID: 59697
				[DataMember]
				public string YearMonthPattern;

				// Token: 0x0400E932 RID: 59698
				[DataMember]
				public string[] AbbreviatedDayNames;

				// Token: 0x0400E933 RID: 59699
				[DataMember]
				public string[] ShortestDayNames;

				// Token: 0x0400E934 RID: 59700
				[DataMember]
				public string[] DayNames;

				// Token: 0x0400E935 RID: 59701
				[DataMember]
				public string[] AbbreviatedMonthNames;

				// Token: 0x0400E936 RID: 59702
				[DataMember]
				public string[] MonthNames;

				// Token: 0x0400E937 RID: 59703
				[DataMember]
				public bool IsReadOnly;

				// Token: 0x0400E938 RID: 59704
				[DataMember]
				public string NativeCalendarName;

				// Token: 0x0400E939 RID: 59705
				[DataMember]
				public string[] AbbreviatedMonthGenitiveNames;

				// Token: 0x0400E93A RID: 59706
				[DataMember]
				public string[] MonthGenitiveNames;

				// Token: 0x0400E93B RID: 59707
				[DataMember]
				public ArrayList eras;

				// Token: 0x0400E93C RID: 59708
				[DataMember]
				public string[] AbbreviatedLeapMonthNames;

				// Token: 0x0400E93D RID: 59709
				[DataMember]
				public string[] LeapMonthNames;
			}

			// Token: 0x0200243D RID: 9277
			[DataContract]
			private class AjaxDotNetCalendar
			{
				// Token: 0x06016D49 RID: 93513 RVA: 0x008B6F34 File Offset: 0x008B5134
				public AjaxDotNetCalendar(Calendar cal)
				{
					GregorianCalendar gregorianCalendar = cal as GregorianCalendar;
					this.MinSupportedDateTime = new DateTime(cal.MinSupportedDateTime.Ticks, DateTimeKind.Utc);
					this.MaxSupportedDateTime = new DateTime(cal.MaxSupportedDateTime.Ticks, DateTimeKind.Utc);
					this.AlgorithmType = (int)cal.AlgorithmType;
					this.CalendarType = (int)((gregorianCalendar != null) ? gregorianCalendar.CalendarType : ((GregorianCalendarTypes)(-1)));
					this.Eras = cal.Eras;
					this.TwoDigitYearMax = cal.TwoDigitYearMax;
					this.IsReadOnly = cal.IsReadOnly;
				}

				// Token: 0x0400E93E RID: 59710
				[DataMember]
				public DateTime MinSupportedDateTime;

				// Token: 0x0400E93F RID: 59711
				[DataMember]
				public DateTime MaxSupportedDateTime;

				// Token: 0x0400E940 RID: 59712
				[DataMember]
				public int AlgorithmType;

				// Token: 0x0400E941 RID: 59713
				[DataMember]
				public int CalendarType;

				// Token: 0x0400E942 RID: 59714
				[DataMember]
				public int[] Eras;

				// Token: 0x0400E943 RID: 59715
				[DataMember]
				public int TwoDigitYearMax;

				// Token: 0x0400E944 RID: 59716
				[DataMember]
				public bool IsReadOnly;
			}
		}

		// Token: 0x0200243E RID: 9278
		[DataContract]
		internal class JapaneseEra
		{
			// Token: 0x06016D4A RID: 93514 RVA: 0x008B6FC4 File Offset: 0x008B51C4
			internal JapaneseEra(string eraName, int year, int month, int day)
			{
				this.eraName = eraName;
				this.year = year;
				this.month = month;
				this.day = day;
			}

			// Token: 0x06016D4B RID: 93515 RVA: 0x008B6FEC File Offset: 0x008B51EC
			internal static string SerializeJapaneseEras(ScriptLink.JapaneseEra[] eras)
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ScriptLink.JapaneseEra[]));
				string @string;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					dataContractJsonSerializer.WriteObject(memoryStream, eras);
					@string = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
				return @string;
			}

			// Token: 0x0400E945 RID: 59717
			[DataMember]
			internal string eraName;

			// Token: 0x0400E946 RID: 59718
			[DataMember]
			internal int year;

			// Token: 0x0400E947 RID: 59719
			[DataMember]
			internal int month;

			// Token: 0x0400E948 RID: 59720
			[DataMember]
			internal int day;
		}
	}
}
