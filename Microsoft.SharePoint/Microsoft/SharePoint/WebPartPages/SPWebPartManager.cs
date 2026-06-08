using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F2F RID: 12079
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPWebPartManager : WebPartManager, IPostBackEventHandler
	{
		// Token: 0x170096E1 RID: 38625
		// (get) Token: 0x0601D33D RID: 119613 RVA: 0x009FCAC8 File Offset: 0x009FACC8
		public static WebPartDisplayMode GallerySearchDisplayMode
		{
			get
			{
				return SPWebPartManager.m_gallerySearchDisplayMode;
			}
		}

		// Token: 0x170096E2 RID: 38626
		// (get) Token: 0x0601D33E RID: 119614 RVA: 0x009FCACF File Offset: 0x009FACCF
		public static WebPartDisplayMode ImportDisplayMode
		{
			get
			{
				return SPWebPartManager.m_importDisplayMode;
			}
		}

		// Token: 0x170096E3 RID: 38627
		// (get) Token: 0x0601D33F RID: 119615 RVA: 0x009FCAD6 File Offset: 0x009FACD6
		public static WebPartDisplayMode NavigationDisplayMode
		{
			get
			{
				return SPWebPartManager.m_navigationDisplayMode;
			}
		}

		// Token: 0x170096E4 RID: 38628
		// (get) Token: 0x0601D340 RID: 119616 RVA: 0x009FCADD File Offset: 0x009FACDD
		public static WebPartDisplayMode DownLevelWebPartMenuDisplayMode
		{
			get
			{
				return SPWebPartManager.m_downLevelWebPartMenuDisplayMode;
			}
		}

		// Token: 0x170096E5 RID: 38629
		// (get) Token: 0x0601D341 RID: 119617 RVA: 0x009FCAE4 File Offset: 0x009FACE4
		public static WebPartDisplayMode ToolPaneErrorDisplayMode
		{
			get
			{
				return SPWebPartManager.m_toolPaneErrorDisplayMode;
			}
		}

		// Token: 0x170096E6 RID: 38630
		// (get) Token: 0x0601D342 RID: 119618 RVA: 0x009FCAEB File Offset: 0x009FACEB
		public static WebPartDisplayMode ExtensibleViewDisplayMode
		{
			get
			{
				return SPWebPartManager.m_extensibleViewDisplayMode;
			}
		}

		// Token: 0x170096E7 RID: 38631
		// (get) Token: 0x0601D343 RID: 119619 RVA: 0x009FCAF2 File Offset: 0x009FACF2
		// (set) Token: 0x0601D344 RID: 119620 RVA: 0x009FCB0D File Offset: 0x009FAD0D
		internal SPWebPartConnectionCollection ScoopedConnections
		{
			get
			{
				if (this.scoopedConnections == null)
				{
					this.scoopedConnections = new SPWebPartConnectionCollection();
				}
				return this.scoopedConnections;
			}
			set
			{
				this.scoopedConnections = value;
			}
		}

		// Token: 0x170096E8 RID: 38632
		// (get) Token: 0x0601D345 RID: 119621 RVA: 0x009FCB16 File Offset: 0x009FAD16
		internal List<string> BrokenConnections
		{
			get
			{
				if (this.brokenConnections == null)
				{
					this.brokenConnections = new List<string>();
				}
				return this.brokenConnections;
			}
		}

		// Token: 0x170096E9 RID: 38633
		// (get) Token: 0x0601D346 RID: 119622 RVA: 0x009FCB31 File Offset: 0x009FAD31
		internal bool ConnectionsLoadedFromDB
		{
			get
			{
				return this.m_spConnectionsLoadedFromDB;
			}
		}

		// Token: 0x170096EA RID: 38634
		// (get) Token: 0x0601D347 RID: 119623 RVA: 0x009FCB39 File Offset: 0x009FAD39
		internal string ImportedZoneId
		{
			get
			{
				return this.m_importedZoneId;
			}
		}

		// Token: 0x170096EB RID: 38635
		// (get) Token: 0x0601D348 RID: 119624 RVA: 0x009FCB41 File Offset: 0x009FAD41
		internal IList PendingChangesList
		{
			get
			{
				if (this.m_pendingChangesList == null)
				{
					this.m_pendingChangesList = new ArrayList();
				}
				return this.m_pendingChangesList;
			}
		}

		// Token: 0x170096EC RID: 38636
		// (get) Token: 0x0601D349 RID: 119625 RVA: 0x009FCB5C File Offset: 0x009FAD5C
		// (set) Token: 0x0601D34A RID: 119626 RVA: 0x009FCB64 File Offset: 0x009FAD64
		internal bool ForWebPartRender
		{
			get
			{
				return this._forWpRender;
			}
			set
			{
				this._forWpRender = value;
			}
		}

		// Token: 0x170096ED RID: 38637
		// (get) Token: 0x0601D34B RID: 119627 RVA: 0x009FCB70 File Offset: 0x009FAD70
		// (set) Token: 0x0601D34C RID: 119628 RVA: 0x009FCB9D File Offset: 0x009FAD9D
		internal static bool ShouldValidateWebPartProperties
		{
			get
			{
				bool flag = true;
				object obj = SPThreadContext.Get("ShouldValidateWebPartProperties");
				if (obj != null && obj is bool)
				{
					flag = (bool)obj;
				}
				return flag;
			}
			set
			{
				if (SPWebPartManager.temp == null)
				{
					SPWebPartManager.temp = new Hashtable();
				}
				SPThreadContext.Set("ShouldValidateWebPartProperties", value);
			}
		}

		// Token: 0x170096EE RID: 38638
		// (get) Token: 0x0601D34D RID: 119629 RVA: 0x009FCBC0 File Offset: 0x009FADC0
		internal SafeForScriptingManager SafeForScriptingManager
		{
			get
			{
				if (this.m_safeForScriptingManager == null)
				{
					this.m_safeForScriptingManager = new SafeForScriptingManager(this);
				}
				return this.m_safeForScriptingManager;
			}
		}

		// Token: 0x170096EF RID: 38639
		// (get) Token: 0x0601D34E RID: 119630 RVA: 0x009FCBDC File Offset: 0x009FADDC
		internal SPWebPartManager RawWebPartManager
		{
			get
			{
				if (this.m_rawWebPartManager == null)
				{
					this.m_initialState.Web.WebPartManager = null;
					this.m_rawWebPartManager = new SPWebPartManager(this.m_initialState);
					this.m_rawWebPartManager.LoadWebParts();
					SPWeb web = this.m_initialState.Web;
					this.Web.WebPartManager = this;
					web.WebPartManager = this;
				}
				return this.m_rawWebPartManager;
			}
		}

		// Token: 0x0601D34F RID: 119631 RVA: 0x009FCC44 File Offset: 0x009FAE44
		static SPWebPartManager()
		{
			SPWebPartManager.InitializeRuntimeFilter();
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items[Utility.IsThreadCultureSet] = null;
			}
		}

		// Token: 0x0601D350 RID: 119632 RVA: 0x009FCD3C File Offset: 0x009FAF3C
		public SPWebPartManager()
		{
			this.SPWebPartManagerCore(null);
		}

		// Token: 0x0601D351 RID: 119633 RVA: 0x009FCDA4 File Offset: 0x009FAFA4
		internal SPWebPartManager(SPWebPartCollectionInitialState initialState)
		{
			this.SPWebPartManagerCore(initialState);
		}

		// Token: 0x0601D352 RID: 119634 RVA: 0x009FCE0C File Offset: 0x009FB00C
		private void SPWebPartManagerCore(SPWebPartCollectionInitialState initialState)
		{
			HttpContext httpContext = HttpContext.Current;
			bool flag = true;
			this._webPartZones = new ArrayList();
			SPRequestModuleData sprequestModuleData = null;
			SPWebPartManager.m_staticWebPartManager = this;
			this.m_fullUrl = null;
			SPWebPartManager.CheckAndLogRuntimeFilterInitError();
			if (initialState == null)
			{
				if (httpContext != null && !SPRequestModule.IsExcludedPath(httpContext.Request.CurrentExecutionFilePath, false))
				{
					sprequestModuleData = SPRequestModuleData.GetRequestData(httpContext, false);
				}
				if (sprequestModuleData != null && sprequestModuleData.RequestedFile != null)
				{
					initialState = sprequestModuleData.RequestedFile.SPWebPartCollectionInitialState;
					this.m_requestedFileHash = sprequestModuleData.RequestedFile.GetVirtualPathProviderFileHash(httpContext, sprequestModuleData);
					this.m_fileLevel = sprequestModuleData.RequestedFile.Level;
					this.m_docId = sprequestModuleData.RequestedFile.DocId;
					initialState = this.CheckForResetPersonalization(sprequestModuleData, initialState);
					this.m_onPage = true;
				}
				flag = false;
			}
			if (initialState == null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
				Uri contextUri = SPAlternateUrl.ContextUri;
				initialState = new SPWebPartCollectionInitialState(contextWeb, contextUri, PageView.Default, 0, null, false, true, httpContext);
			}
			this.m_initialState = initialState;
			if (httpContext != null)
			{
				httpContext.Items["WebPartDataOrigin"] = initialState.DataOrigin;
			}
			if (initialState.DataOrigin == WebPartDataOrigin.FromDataBase)
			{
				this.m_webPartDataSet = new WebPartResultSet(initialState.ResultSet, initialState.Count);
				if (!flag)
				{
					flag = this.CanPreLoadWebParts;
				}
			}
			else if (initialState.DataOrigin == WebPartDataOrigin.FromMarkup)
			{
				this.m_webPartDataSet = new WebPartMarkupDataSet(initialState.WebPartDataList, initialState.DocumentDesigner, initialState.WebPartUpdater);
				this.m_connectionDataList = initialState.ConnectionDataList;
			}
			this.m_web = initialState.Web;
			this.m_personalizationScope = ((PageView.Personal == initialState.PageView) ? PersonalizationScope.User : PersonalizationScope.Shared);
			this.m_userMode = initialState.InitialUserMode;
			this.m_web.WebPartManager = this;
			this.m_isValid = true;
			if (!this.m_onPage || !initialState.ForRender || httpContext == null)
			{
				if (this.Page == null)
				{
					string text;
					string text2;
					Utility.SplitUrl(initialState.ServerRelativeUrl, out text, out text2);
					HttpRequest httpRequest = new HttpRequest(text2, initialState.PageUrl.ToString(), null);
					HttpResponse httpResponse = new HttpResponse(new StringWriter(CultureInfo.InvariantCulture));
					HttpContext httpContext2 = new HttpContext(httpRequest, httpResponse);
					Page page = new Page();
					new ReflectionPermission(ReflectionPermissionFlag.MemberAccess).Assert();
					try
					{
						FieldInfo field = typeof(Page).GetField("_context", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						field.SetValue(page, httpContext2);
						this.Page = page;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				this.m_limitedWebPartManager = new SPLimitedWebPartManager(this);
			}
			if (flag)
			{
				this.LoadWebParts();
				return;
			}
			this.InitializeScope();
		}

		// Token: 0x170096F0 RID: 38640
		// (get) Token: 0x0601D353 RID: 119635 RVA: 0x009FD074 File Offset: 0x009FB274
		internal bool OnPage
		{
			get
			{
				return this.m_onPage;
			}
		}

		// Token: 0x0601D354 RID: 119636 RVA: 0x009FD07C File Offset: 0x009FB27C
		private static void CheckAndLogRuntimeFilterInitError()
		{
			string text = SPWebPartManager.s_runtimeFilterInitErrorString;
			if (text != null)
			{
				string @string = WebPartPageResource.GetString("FailtoInitializeRuntimeFilterCriticalEvent", new object[] { text });
				ULSEvent.eventULS6631.Send(@string);
				SPWebPartManager.s_runtimeFilterInitErrorString = null;
			}
		}

		// Token: 0x0601D355 RID: 119637 RVA: 0x009FD0BC File Offset: 0x009FB2BC
		public override void Dispose()
		{
			base.Dispose();
			if (this.m_web != null && !this.m_web.IsClosed && this.m_web.IsOwnedByWebPartManager)
			{
				this.m_web.Dispose();
			}
			if (this.m_rawWebPartManager != null)
			{
				this.m_rawWebPartManager.Dispose();
			}
			this.m_isValid = false;
		}

		// Token: 0x0601D356 RID: 119638 RVA: 0x009FD116 File Offset: 0x009FB316
		internal static SPWebPartManager GetCurrent()
		{
			return SPWebPartManager.m_staticWebPartManager;
		}

		// Token: 0x170096F1 RID: 38641
		// (get) Token: 0x0601D357 RID: 119639 RVA: 0x009FD11D File Offset: 0x009FB31D
		internal SPUserStorageCollection LengthByUser
		{
			get
			{
				return new SPUserStorageCollection(this.m_web, this.m_initialState.ServerRelativeUrl);
			}
		}

		// Token: 0x0601D358 RID: 119640 RVA: 0x009FD138 File Offset: 0x009FB338
		private WebPartType GetWebPartTypeFromDataSet(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException();
			}
			int index = this.m_webPartDataSet.Index;
			WebPartType webPartType = WebPartType.Shared;
			Guid storageKey = WSSProps.GetStorageKey(webPart, this.AttachedProperties);
			this.m_webPartDataSet.Index = 0;
			while (this.m_webPartDataSet.Index < this.m_webPartDataSet.Count)
			{
				if (storageKey.Equals(this.m_webPartDataSet.StorageKey))
				{
					webPartType = this.m_webPartDataSet.WebPartType;
					break;
				}
				this.m_webPartDataSet.Index++;
			}
			this.m_webPartDataSet.Index = index;
			return webPartType;
		}

		// Token: 0x0601D359 RID: 119641 RVA: 0x009FD1D4 File Offset: 0x009FB3D4
		internal static bool HasValidUrlDisplayModeParam(Page page, ref WebPartDisplayMode displayMode)
		{
			displayMode = WebPartManager.BrowseDisplayMode;
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "DisplayMode");
				if (value != null && !page.IsPostBack)
				{
					SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
					WebPartDisplayMode webPartDisplayMode = spwebPartManager.SupportedDisplayModes[value];
					webPartDisplayMode = SPWebPartManager.FixupDisplayMode(webPartDisplayMode, value);
					if (webPartDisplayMode == WebPartManager.CatalogDisplayMode || webPartDisplayMode == SPWebPartManager.GallerySearchDisplayMode || webPartDisplayMode == SPWebPartManager.ImportDisplayMode || webPartDisplayMode == WebPartManager.EditDisplayMode || webPartDisplayMode == WebPartManager.DesignDisplayMode || webPartDisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
					{
						displayMode = webPartDisplayMode;
						return true;
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
			return false;
		}

		// Token: 0x0601D35A RID: 119642 RVA: 0x009FD278 File Offset: 0x009FB478
		internal static bool HasValidUrlParamView(Page page, ref WebPartDisplayMode displayMode)
		{
			displayMode = WebPartManager.BrowseDisplayMode;
			try
			{
				int? value = SPRequestParameterUtility.GetValue<int?>(HttpContext.Current.Request, "ToolPaneView");
				if (value != null && !page.IsPostBack)
				{
					WebPartDisplayMode displayMode2 = ToolPane.conversionTable.GetDisplayMode((ToolPane.ToolPaneView)value.Value);
					if (displayMode2 == WebPartManager.CatalogDisplayMode || displayMode2 == SPWebPartManager.GallerySearchDisplayMode || displayMode2 == SPWebPartManager.ImportDisplayMode || displayMode2 == WebPartManager.EditDisplayMode || displayMode2 == SPWebPartManager.ExtensibleViewDisplayMode)
					{
						displayMode = displayMode2;
						return true;
					}
				}
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
			return false;
		}

		// Token: 0x0601D35B RID: 119643 RVA: 0x009FD31C File Offset: 0x009FB51C
		private static WebPartDisplayMode FixupDisplayMode(WebPartDisplayMode paramDisplayMode, string displayModeNameField)
		{
			WebPartDisplayMode webPartDisplayMode = paramDisplayMode;
			if (paramDisplayMode == null)
			{
				if (displayModeNameField == "Edit")
				{
					webPartDisplayMode = WebPartManager.EditDisplayMode;
				}
				else if (displayModeNameField == "Catalog")
				{
					webPartDisplayMode = WebPartManager.CatalogDisplayMode;
				}
			}
			return webPartDisplayMode;
		}

		// Token: 0x170096F2 RID: 38642
		// (get) Token: 0x0601D35C RID: 119644 RVA: 0x009FD358 File Offset: 0x009FB558
		internal WebPartDisplayMode OldDisplayMode
		{
			get
			{
				if (this._oldDisplayMode == null)
				{
					if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOSPWebPartManager_OldDisplayModeName", SPRequestParameterSource.Form) != null)
					{
						string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "MSOSPWebPartManager_OldDisplayModeName", SPRequestParameterSource.Form);
						this._oldDisplayMode = base.SupportedDisplayModes[value];
						this._oldDisplayMode = SPWebPartManager.FixupDisplayMode(this._oldDisplayMode, value);
					}
					if (this._oldDisplayMode == null)
					{
						this._oldDisplayMode = WebPartManager.BrowseDisplayMode;
					}
				}
				return this._oldDisplayMode;
			}
		}

		// Token: 0x170096F3 RID: 38643
		// (get) Token: 0x0601D35D RID: 119645 RVA: 0x009FD3D8 File Offset: 0x009FB5D8
		// (set) Token: 0x0601D35E RID: 119646 RVA: 0x009FD3E0 File Offset: 0x009FB5E0
		internal bool IgnoreHiddenFieldDisplayModeValue
		{
			get
			{
				return this.m_ignoreHiddenFieldDisplayModeValue;
			}
			set
			{
				this.m_ignoreHiddenFieldDisplayModeValue = value;
			}
		}

		// Token: 0x0601D35F RID: 119647 RVA: 0x009FD3EC File Offset: 0x009FB5EC
		public WebPartDisplayMode GetDisplayMode()
		{
			WebPartDisplayMode webPartDisplayMode = WebPartManager.BrowseDisplayMode;
			if (!SPWebPartManager.HasValidUrlParamView(this.Page, ref webPartDisplayMode) && !SPWebPartManager.HasValidUrlDisplayModeParam(this.Page, ref webPartDisplayMode))
			{
				if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOSPWebPartManager_DisplayModeName", SPRequestParameterSource.Form) != null && !this.IgnoreHiddenFieldDisplayModeValue)
				{
					string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOSPWebPartManager_DisplayModeName", SPRequestParameterSource.Form);
					webPartDisplayMode = base.SupportedDisplayModes[value];
					webPartDisplayMode = SPWebPartManager.FixupDisplayMode(webPartDisplayMode, value);
					if (webPartDisplayMode == null)
					{
						webPartDisplayMode = WebPartManager.BrowseDisplayMode;
					}
				}
				else if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOTlPn_View", SPRequestParameterSource.Form) != null && !this.IgnoreHiddenFieldDisplayModeValue)
				{
					try
					{
						ToolPane.ToolPaneView toolPaneView = (ToolPane.ToolPaneView)Enum.Parse(typeof(ToolPane.ToolPaneView), SPRequestParameterUtility.GetValue<string>(this.Context.Request, "MSOTlPn_View", SPRequestParameterSource.Form));
						if (!Enum.IsDefined(typeof(ToolPane.ToolPaneView), toolPaneView))
						{
							toolPaneView = ToolPane.ToolPaneView.Closed;
						}
						webPartDisplayMode = ToolPane.conversionTable.GetDisplayMode(toolPaneView);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			webPartDisplayMode = SPWebPartManager.GetChangedDisplayModeIfDesignViewFieldSet(this.Page, webPartDisplayMode);
			if (!ToolPane.AllowDisplayModeForPage(this.Page, webPartDisplayMode))
			{
				webPartDisplayMode = WebPartManager.BrowseDisplayMode;
			}
			return webPartDisplayMode;
		}

		// Token: 0x0601D360 RID: 119648 RVA: 0x009FD520 File Offset: 0x009FB720
		internal static WebPartDisplayMode GetChangedDisplayModeIfDesignViewFieldSet(Page page, WebPartDisplayMode inputDisplayMode)
		{
			WebPartManager.GetCurrentWebPartManager(page);
			WebPartDisplayMode webPartDisplayMode = inputDisplayMode;
			if (webPartDisplayMode == WebPartManager.BrowseDisplayMode && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form) != null && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form) == "1")
			{
				webPartDisplayMode = WebPartManager.DesignDisplayMode;
			}
			return webPartDisplayMode;
		}

		// Token: 0x0601D361 RID: 119649 RVA: 0x009FD57D File Offset: 0x009FB77D
		public static string ReplaceTokens(HttpContext context, SPWeb web, WebPart webPart, string input)
		{
			return SPWebPartManager.ReplaceTokens(context, web, webPart, input, null, false, ReplacementTokensEncoding.None);
		}

		// Token: 0x0601D362 RID: 119650 RVA: 0x009FD58C File Offset: 0x009FB78C
		internal static string ReplaceTokens(HttpContext context, SPWeb web, WebPart webPart, string input, ReplacementTokens.ITokenLookup tokenLookup, bool minimalTokens, ReplacementTokensEncoding replacementTokenEncoding)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (input == null)
			{
				return "";
			}
			int num = input.IndexOf("_");
			if (num == -1)
			{
				return input;
			}
			int num2 = input.IndexOf("_", num + 1);
			if (num2 == -1)
			{
				return input;
			}
			StringBuilder stringBuilder = new StringBuilder("");
			if (num > 0)
			{
				stringBuilder.Append(input.Substring(0, num));
			}
			while (num2 != -1)
			{
				string text = input.Substring(num + 1, num2 - num - 1);
				bool flag = false;
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "WPID"))
					{
						if (!(text2 == "WPQ"))
						{
							if (text2 == "WebLocaleId")
							{
								flag = web == null || web.IsClosed || SPWebPartManager.AppendToken(stringBuilder, replacementTokenEncoding, web.Language.ToString(CultureInfo.InvariantCulture));
							}
						}
						else
						{
							flag = SPWebPartManager.AppendToken(stringBuilder, replacementTokenEncoding, SPWebPartManager.GetQualifier(webPart));
						}
					}
					else
					{
						flag = SPWebPartManager.AppendToken(stringBuilder, replacementTokenEncoding, webPart.ID);
					}
				}
				string text3;
				if (!flag && !minimalTokens && (text3 = text) != null)
				{
					if (!(text3 == "WPR"))
					{
						if (!(text3 == "WPSRR"))
						{
							if (text3 == "LogonUser")
							{
								string text4 = ((context != null && context.Request != null && context.Request.ServerVariables != null) ? context.Request.ServerVariables["LOGON_USER"] : string.Empty);
								flag = SPWebPartManager.AppendToken(stringBuilder, replacementTokenEncoding, text4);
							}
						}
						else
						{
							flag = SPWebPartManager.AppendToken(stringBuilder, replacementTokenEncoding, SPWebPartManager.GetServerRelativeClassResourcePath(web, webPart.GetType()));
						}
					}
					else
					{
						flag = SPWebPartManager.AppendToken(stringBuilder, replacementTokenEncoding, SPWebPartManager.GetClassResourcePath(web, webPart.GetType()));
					}
				}
				string text5;
				if (!flag && tokenLookup != null && tokenLookup.LookupToken(text, out text5))
				{
					flag = SPWebPartManager.AppendToken(stringBuilder, replacementTokenEncoding, text5);
				}
				if (!flag)
				{
					stringBuilder.Append(input.Substring(num, num2 - num));
					SPWebPartManager.AdvanceIndices(input, stringBuilder, ref num, ref num2, 0);
				}
				else
				{
					SPWebPartManager.AdvanceIndices(input, stringBuilder, ref num, ref num2, 1);
					if (num2 != -1)
					{
						if (num2 - num - 1 > 0)
						{
							stringBuilder.Append(input.Substring(num + 1, num2 - num - 1));
						}
						SPWebPartManager.AdvanceIndices(input, stringBuilder, ref num, ref num2, 0);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601D363 RID: 119651 RVA: 0x009FD7D4 File Offset: 0x009FB9D4
		private static bool AppendToken(StringBuilder output, ReplacementTokensEncoding tokenEncoding, string tokenValue)
		{
			switch (tokenEncoding)
			{
			case ReplacementTokensEncoding.EcmaScriptEncode:
				tokenValue = Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(tokenValue);
				break;
			case ReplacementTokensEncoding.UrlKeyValueEncode:
				tokenValue = Microsoft.SharePoint.Utilities.SPHttpUtility.UrlKeyValueEncode(tokenValue);
				break;
			}
			output.Append(tokenValue);
			return true;
		}

		// Token: 0x0601D364 RID: 119652 RVA: 0x009FD810 File Offset: 0x009FBA10
		public static string GetClassResourcePath(SPWeb web, Type webPartType)
		{
			if (null == webPartType)
			{
				throw new ArgumentNullException("webPartType");
			}
			if (web == null)
			{
				return null;
			}
			return SPWebPartManager.ClassResourcePathOfType(webPartType, web);
		}

		// Token: 0x0601D365 RID: 119653 RVA: 0x009FD844 File Offset: 0x009FBA44
		public static string GetServerRelativeClassResourcePath(SPWeb web, Type webPartType)
		{
			if (null == webPartType)
			{
				throw new ArgumentNullException("webPartType");
			}
			if (web == null)
			{
				return null;
			}
			return SPWebPartManager.ServerRelativeClassResourcePathOfType(webPartType, web);
		}

		// Token: 0x0601D366 RID: 119654 RVA: 0x009FD875 File Offset: 0x009FBA75
		internal static string GetClientName(WebPart webPart)
		{
			return "varPart" + SPWebPartManager.GetQualifier(webPart);
		}

		// Token: 0x0601D367 RID: 119655 RVA: 0x009FD887 File Offset: 0x009FBA87
		internal static string GetDomObjectID(WebPart webPart)
		{
			return "WebPart" + SPWebPartManager.GetQualifier(webPart);
		}

		// Token: 0x0601D368 RID: 119656 RVA: 0x009FD89C File Offset: 0x009FBA9C
		internal static string GetQualifier(WebPart webPart)
		{
			if (webPart is WebPart)
			{
				WebPart webPart2 = webPart as WebPart;
				return webPart2._wpq;
			}
			return webPart.ClientID;
		}

		// Token: 0x0601D369 RID: 119657 RVA: 0x009FD8C5 File Offset: 0x009FBAC5
		private static void AdvanceIndices(string input, StringBuilder output, ref int currentIndex, ref int nextIndex, int offset)
		{
			currentIndex = nextIndex;
			nextIndex = input.IndexOf("_", currentIndex + 1);
			if (nextIndex == -1 && currentIndex + offset < input.Length)
			{
				output.Append(input.Substring(currentIndex + offset));
			}
		}

		// Token: 0x0601D36A RID: 119658 RVA: 0x009FD900 File Offset: 0x009FBB00
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		internal static string ClassResourcePathOfType(Type type, SPWeb web)
		{
			return web.Url + "/" + web.TypeCache[type, web.IsAppWeb, false].WebRelativeClassResourcePath;
		}

		// Token: 0x0601D36B RID: 119659 RVA: 0x009FD92A File Offset: 0x009FBB2A
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		internal static string WebRelativeClassResourcePathOfType(Type type, SPWeb web)
		{
			return web.TypeCache[type, web.IsAppWeb, false].WebRelativeClassResourcePath;
		}

		// Token: 0x0601D36C RID: 119660 RVA: 0x009FD944 File Offset: 0x009FBB44
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		internal static string ServerRelativeClassResourcePathOfType(Type type, SPWeb web)
		{
			return web.GetServerRelativeUrlFromUrl(web.TypeCache[type, web.IsAppWeb, false].WebRelativeClassResourcePath);
		}

		// Token: 0x0601D36D RID: 119661 RVA: 0x009FD964 File Offset: 0x009FBB64
		internal HttpContext GetHttpContext()
		{
			return this.Context;
		}

		// Token: 0x0601D36E RID: 119662 RVA: 0x009FD96C File Offset: 0x009FBB6C
		internal bool IsStartPage()
		{
			return DeltaPage.IsStartPage;
		}

		// Token: 0x0601D36F RID: 119663 RVA: 0x009FD974 File Offset: 0x009FBB74
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this._currentBrowser = Utility.GetBrowserType(HttpContext.Current);
			this._downLevelRender = this._currentBrowser != BrowserType.Type1 && Utility.GetBrowserTier(HttpContext.Current) > 2;
			this._isIEBrowser = HttpContext.Current != null && Utility.BrowserIsIE(HttpContext.Current.Request.Browser);
			if (this.Page != null && !this.IsStartPage())
			{
				this.Page.InitComplete += this.OnPageInitComplete;
				this.Page.LoadComplete += this.OnPageLoadComplete;
				this.Page.PreRenderComplete += this.OnPagePreRenderComplete;
			}
			base.OnInit(e);
		}

		// Token: 0x0601D370 RID: 119664 RVA: 0x009FDA2F File Offset: 0x009FBC2F
		internal void SetSelectedWebPartInternal(WebPart part)
		{
			base.SetSelectedWebPart(part);
		}

		// Token: 0x0601D371 RID: 119665 RVA: 0x009FDA38 File Offset: 0x009FBC38
		private void OnPagePreRenderComplete(object sender, EventArgs e)
		{
			this.RegisterWPSCScript();
		}

		// Token: 0x0601D372 RID: 119666 RVA: 0x009FDA40 File Offset: 0x009FBC40
		internal void OnPageLoadComplete(object sender, EventArgs e)
		{
			this._allowCreateDisplayTitles = true;
			if (this.ExitingDesignModeHiddenFieldValue && SPContext.Current != null && SPContext.Current.IsValidFormPageForRelationships(true))
			{
				string serverRelativeUrlFromUrl = this.Web.GetServerRelativeUrlFromUrl(SPContext.Current.List.DefaultView.Url);
				SPUtility.Redirect(serverRelativeUrlFromUrl, SPRedirectFlags.Static, HttpContext.Current);
			}
		}

		// Token: 0x0601D373 RID: 119667 RVA: 0x009FDAA0 File Offset: 0x009FBCA0
		private void OnPageInitComplete(object sender, EventArgs e)
		{
			this._pageInitComplete = true;
			HtmlForm form = this.Page.Form;
			if (form != null)
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPWebPartManager), "FormNameVariable", "var MSOWebPartPageFormName = '" + form.Name + "';\n");
			}
			HttpContext httpContext = HttpContext.Current;
			if (this.m_onPage && httpContext != null && (this.WebPartZones.Count > 0 || (this.m_initialState != null && this.m_initialState.Count > 0)))
			{
				SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(httpContext, false);
				if (requestData != null)
				{
					requestData.DynamicWebPartsLoaded = true;
				}
			}
			this.SetDisplayMode();
			this.LoadWebParts();
			this.ShowToolPaneIfNecessary();
			this.AddRelationshipsControlToPageIfNecessary();
			this.LogWebPartUsage();
		}

		// Token: 0x0601D374 RID: 119668 RVA: 0x009FDB58 File Offset: 0x009FBD58
		private void LogWebPartUsage()
		{
			if (this.m_registeredWebParts == null)
			{
				return;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (local == null || !local.LoggingEnabled)
			{
				return;
			}
			if (this.DisplayMode != WebPartManager.BrowseDisplayMode)
			{
				return;
			}
			foreach (object obj in base.WebParts)
			{
				WebPart webPart = (WebPart)obj;
				WebPartTypeInfo webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
				if (this.FullUrl != null)
				{
					local.LogUsage(new SPFeatureUsageEntry
					{
						FeatureId = webPartTypeInfo.WebPartTypeId,
						SiteUrl = this.FullUrl.AbsoluteUri,
						FeatureName = webPartTypeInfo.TypeFullName
					});
				}
			}
		}

		// Token: 0x0601D375 RID: 119669 RVA: 0x009FDC2C File Offset: 0x009FBE2C
		private void AddRelationshipsControlToPageIfNecessary()
		{
			Control control = this.Page.Form;
			if (control == null)
			{
				control = this.Page;
			}
			if (this.InDesignMode || this.Page is WikiEditPage)
			{
				control.Controls.Add(new SPRelatedWebPartAdder());
			}
			if (SPContext.Current == null || !SPContext.Current.ShouldRegisterRelationshipsPageComponentOnPage(this.Page))
			{
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current != null)
				{
					current.TrimById("Ribbon.WebPartInsert.InsertRelatedDataToListForm");
				}
			}
		}

		// Token: 0x0601D376 RID: 119670 RVA: 0x009FDCA8 File Offset: 0x009FBEA8
		internal static string GetVerbOptionId(WebPart argPart, int idCount, WebPartVerb verb)
		{
			return string.Concat(new object[]
			{
				"partverb_",
				idCount,
				"_",
				(!string.IsNullOrEmpty(verb.ID)) ? verb.ID : "",
				"_",
				SPWebPartManager.GetDomObjectID(argPart)
			});
		}

		// Token: 0x0601D377 RID: 119671 RVA: 0x009FDD0C File Offset: 0x009FBF0C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null)
			{
				string[] array = eventArgument.Split(new char[] { ';' });
				if (array.Length == 2)
				{
					WebPart webPart = this.FindWebPartByEitherID(array[0]);
					if (webPart != null)
					{
						Microsoft.SharePoint.WebPartPages.Menu menu;
						if (webPart.Zone != null)
						{
							SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(webPart, SPChrome.ChromeSettingsLabel);
							SPChromeSettings spchromeSettings = ((spattachedProperty == null) ? null : ((SPChromeSettings)spattachedProperty.Value));
							SPChrome spchrome = ((WebPartZone)webPart.Zone).WebPartChrome as SPChrome;
							menu = spchrome.GetMenu(webPart, spchromeSettings, true);
						}
						else
						{
							SPChrome.SPChromeHelper spchromeHelper = new SPChrome.SPChromeHelper(null, this, this.Web, false);
							menu = spchromeHelper.GetMenu(webPart, null, true);
						}
						WebPart.MenuOptionClick(menu, webPart, array[1]);
					}
				}
			}
		}

		// Token: 0x0601D378 RID: 119672 RVA: 0x009FDDC8 File Offset: 0x009FBFC8
		public override void BeginWebPartEditing(WebPart webPart)
		{
			if (this.DisplayMode == WebPartManager.EditDisplayMode && !Utility.CheckForCustomToolpane(this.Page))
			{
				base.BeginWebPartEditing(webPart);
				return;
			}
			if (base.SelectedWebPart != null)
			{
				this.EndWebPartEditing();
				if (base.SelectedWebPart != null)
				{
					return;
				}
			}
			WebPartCancelEventArgs e = new WebPartCancelEventArgs(webPart);
			this.OnSelectedWebPartChanging(e);
			if (e.Cancel)
			{
				return;
			}
			base.SetSelectedWebPart(webPart);
			base.Internals.CallOnEditModeChanged(webPart);
			this.OnSelectedWebPartChanged(new WebPartEventArgs(webPart));
		}

		// Token: 0x0601D379 RID: 119673 RVA: 0x009FDE44 File Offset: 0x009FC044
		private void LoadWebParts()
		{
			using (new SPMonitoredScope(SPResource.GetString("SPAddWebPartScopeName", new object[0])))
			{
				if (this.m_partsCreated)
				{
					this.LoadWebPartsIntoManager();
				}
				else
				{
					this.CreateWebPartsFromRowSetData(false);
				}
				if (this.m_spWebParts != null)
				{
					this.m_spWebParts.LoadWebParts(this.m_initialState.IncludeHidden, this.m_initialState.IncludeHidden, false);
				}
				if (this.m_initialState.Context == null)
				{
					this.AuthorizationFilterRun = true;
				}
				else
				{
					if (SPWebPartManager.RuntimeFilter != null)
					{
						if (!this.PersonalizationMode && !this.ViewMode)
						{
							if (!(SPWebPartManager.RuntimeFilter is IRuntimeFilter2) || this.InDesignMode)
							{
								goto IL_0147;
							}
						}
						try
						{
							if (SPWebPartManager.RuntimeFilter.IsFilterActive())
							{
								ArrayList arrayList = null;
								for (int i = 0; i < base.WebParts.Count; i++)
								{
									WebPart webPart = base.WebParts[i];
									if (webPart.AuthorizationFilter.Length > 0 && webPart.IsShared)
									{
										try
										{
											if (!SPWebPartManager.RuntimeFilter.CheckRuntimeRender(webPart.AuthorizationFilter))
											{
												if (arrayList == null)
												{
													arrayList = new ArrayList(base.WebParts.Count / 2 + 1);
													this.UnauthorizedWebPartsInternal = arrayList;
												}
												arrayList.Add(webPart);
												if (!webPart.IsClosed)
												{
													this.SetIsClosed(webPart, true, false);
												}
												continue;
											}
										}
										catch
										{
										}
									}
								}
							}
						}
						catch
						{
						}
					}
					IL_0147:
					this.AuthorizationFilterRun = true;
				}
			}
		}

		// Token: 0x0601D37A RID: 119674 RVA: 0x009FDFF8 File Offset: 0x009FC1F8
		internal void LoadWebPart(WebPart aspWebPart, string zoneId, int zoneIndex, bool isClosed)
		{
			this.SetZoneID(aspWebPart, zoneId, false);
			this.SetZoneIndex(aspWebPart, zoneIndex);
			this.SetIsClosed(aspWebPart, isClosed, false);
			this.AddDynamicWebPart(aspWebPart);
		}

		// Token: 0x170096F4 RID: 38644
		// (get) Token: 0x0601D37B RID: 119675 RVA: 0x009FE01C File Offset: 0x009FC21C
		public bool AuthorizationFilterEnabled
		{
			get
			{
				return null != SPWebPartManager.RuntimeFilter;
			}
		}

		// Token: 0x170096F5 RID: 38645
		// (get) Token: 0x0601D37C RID: 119676 RVA: 0x009FE029 File Offset: 0x009FC229
		public ICollection UnauthorizedWebParts
		{
			get
			{
				if (!this.AuthorizationFilterRun)
				{
					throw new InvalidOperationException(SPResource.GetString("UnauthorizedWebPartsUninitialized", new object[0]));
				}
				return this.UnauthorizedWebPartsInternal;
			}
		}

		// Token: 0x170096F6 RID: 38646
		// (get) Token: 0x0601D37D RID: 119677 RVA: 0x009FE04F File Offset: 0x009FC24F
		// (set) Token: 0x0601D37E RID: 119678 RVA: 0x009FE06A File Offset: 0x009FC26A
		internal IList UnauthorizedWebPartsInternal
		{
			get
			{
				if (this.m_unauthorizedWebParts == null)
				{
					this.m_unauthorizedWebParts = new ArrayList();
				}
				return this.m_unauthorizedWebParts;
			}
			set
			{
				this.m_unauthorizedWebParts = value;
			}
		}

		// Token: 0x170096F7 RID: 38647
		// (get) Token: 0x0601D37F RID: 119679 RVA: 0x009FE073 File Offset: 0x009FC273
		// (set) Token: 0x0601D380 RID: 119680 RVA: 0x009FE07B File Offset: 0x009FC27B
		internal bool AuthorizationFilterRun
		{
			get
			{
				return this.m_authorizationFilterRun;
			}
			set
			{
				this.m_authorizationFilterRun = value;
			}
		}

		// Token: 0x170096F8 RID: 38648
		// (get) Token: 0x0601D381 RID: 119681 RVA: 0x009FE084 File Offset: 0x009FC284
		internal IEnumerable ClosedWebParts
		{
			get
			{
				if (this.m_closedWebParts == null && this.m_uninitalizedClosedWebParts)
				{
					this.CreateWebPartsFromRowSetData(true);
				}
				IEnumerable enumerable;
				if (this.m_closedWebParts != null)
				{
					enumerable = this.m_closedWebParts;
				}
				else
				{
					enumerable = new SPWebPartManager.ClosedWebPartsEnumerator(this);
				}
				return enumerable;
			}
		}

		// Token: 0x170096F9 RID: 38649
		// (get) Token: 0x0601D382 RID: 119682 RVA: 0x009FE0C4 File Offset: 0x009FC2C4
		internal IEnumerable SupersetWebParts
		{
			get
			{
				if (!this.m_onPage)
				{
					return this.LimitedWebPartManager.WebParts;
				}
				return base.WebParts;
			}
		}

		// Token: 0x170096FA RID: 38650
		private WebPart this[Guid storageKey]
		{
			get
			{
				foreach (object obj in base.WebParts)
				{
					WebPart webPart = (WebPart)obj;
					if (WSSProps.GetStorageKey(webPart, this.AttachedProperties).Equals(storageKey))
					{
						return webPart;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x170096FB RID: 38651
		// (get) Token: 0x0601D384 RID: 119684 RVA: 0x009FE168 File Offset: 0x009FC368
		internal SPAttachedProperties AttachedProperties
		{
			get
			{
				if (this.m_attachedProperties == null)
				{
					this.m_attachedProperties = new SPAttachedProperties();
				}
				return this.m_attachedProperties;
			}
		}

		// Token: 0x170096FC RID: 38652
		// (get) Token: 0x0601D385 RID: 119685 RVA: 0x009FE183 File Offset: 0x009FC383
		internal Uri FullUrl
		{
			get
			{
				if (null == this.m_fullUrl)
				{
					this.m_fullUrl = this.Web.GetFullUrlFromUrl(this.m_initialState.ServerRelativeUrl, true, false);
				}
				return this.m_fullUrl;
			}
		}

		// Token: 0x170096FD RID: 38653
		// (get) Token: 0x0601D386 RID: 119686 RVA: 0x009FE1B7 File Offset: 0x009FC3B7
		public string ServerRelativeUrl
		{
			get
			{
				if (this.m_initialState != null)
				{
					return this.m_initialState.ServerRelativeUrl;
				}
				return null;
			}
		}

		// Token: 0x170096FE RID: 38654
		// (get) Token: 0x0601D387 RID: 119687 RVA: 0x009FE1CE File Offset: 0x009FC3CE
		internal PersonalizationScope Scope
		{
			get
			{
				return this.m_personalizationScope;
			}
		}

		// Token: 0x170096FF RID: 38655
		// (get) Token: 0x0601D388 RID: 119688 RVA: 0x009FE1D6 File Offset: 0x009FC3D6
		internal bool CustomizationMode
		{
			get
			{
				return this.m_userMode == UserMode.Customization;
			}
		}

		// Token: 0x17009700 RID: 38656
		// (get) Token: 0x0601D389 RID: 119689 RVA: 0x009FE1E1 File Offset: 0x009FC3E1
		internal bool PersonalizationMode
		{
			get
			{
				return this.m_userMode == UserMode.Personalization;
			}
		}

		// Token: 0x17009701 RID: 38657
		// (get) Token: 0x0601D38A RID: 119690 RVA: 0x009FE1EC File Offset: 0x009FC3EC
		internal bool ViewMode
		{
			get
			{
				return (this.CustomizationMode && !this.CanCustomizePages) || (this.PersonalizationMode && !this.CanPersonalizeWebParts);
			}
		}

		// Token: 0x17009702 RID: 38658
		// (get) Token: 0x0601D38B RID: 119691 RVA: 0x009FE220 File Offset: 0x009FC420
		internal bool CanCustomizePages
		{
			get
			{
				return this.m_initialState != null && this.m_initialState.CanCustomizePages;
			}
		}

		// Token: 0x17009703 RID: 38659
		// (get) Token: 0x0601D38C RID: 119692 RVA: 0x009FE237 File Offset: 0x009FC437
		internal bool CanPersonalizeWebParts
		{
			get
			{
				return this.m_initialState != null && this.m_initialState.CanPersonalizeWebParts;
			}
		}

		// Token: 0x17009704 RID: 38660
		// (get) Token: 0x0601D38D RID: 119693 RVA: 0x009FE24E File Offset: 0x009FC44E
		internal bool CanAddDeleteWebParts
		{
			get
			{
				return this.m_initialState != null && this.m_initialState.CanAddDeleteWebParts;
			}
		}

		// Token: 0x17009705 RID: 38661
		// (get) Token: 0x0601D38E RID: 119694 RVA: 0x009FE265 File Offset: 0x009FC465
		internal List<SPWebPartManager.CompressedWebPart> CompressedWebPartsToSave
		{
			get
			{
				if (this.m_compressedWebPartsToSave == null)
				{
					this.m_compressedWebPartsToSave = new List<SPWebPartManager.CompressedWebPart>(this.m_webPartDataSet.Count);
				}
				return this.m_compressedWebPartsToSave;
			}
		}

		// Token: 0x17009706 RID: 38662
		// (get) Token: 0x0601D38F RID: 119695 RVA: 0x009FE28B File Offset: 0x009FC48B
		internal WebPart.SaveWebPartCallback SaveWebPartCallback
		{
			get
			{
				if (this.m_saveWebPartCallback == null)
				{
					this.m_saveWebPartCallback = new WebPart.SaveWebPartCallback(this.SaveChanges);
				}
				return this.m_saveWebPartCallback;
			}
		}

		// Token: 0x17009707 RID: 38663
		// (get) Token: 0x0601D390 RID: 119696 RVA: 0x009FE2B0 File Offset: 0x009FC4B0
		internal SPLimitedWebPartManager LimitedWebPartManager
		{
			get
			{
				this.ThrowIfManagerIsInvalid();
				if (this.m_limitedWebPartManager == null)
				{
					this.m_limitedWebPartManager = new SPLimitedWebPartManager(this);
					if (this.m_partsCreated)
					{
						using (IEnumerator enumerator = base.WebParts.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								WebPart webPart = (WebPart)obj;
								this.m_limitedWebPartManager.WebParts.Add(webPart);
							}
							goto IL_0070;
						}
					}
					this.CreateWebPartsFromRowSetData(false);
				}
				IL_0070:
				return this.m_limitedWebPartManager;
			}
		}

		// Token: 0x17009708 RID: 38664
		// (get) Token: 0x0601D391 RID: 119697 RVA: 0x009FE344 File Offset: 0x009FC544
		// (set) Token: 0x0601D392 RID: 119698 RVA: 0x009FE34C File Offset: 0x009FC54C
		internal string ConnectionError
		{
			get
			{
				return this._connectionError;
			}
			set
			{
				this._connectionError = value;
			}
		}

		// Token: 0x17009709 RID: 38665
		// (get) Token: 0x0601D393 RID: 119699 RVA: 0x009FE355 File Offset: 0x009FC555
		internal bool HasInZoneConnectibleParts
		{
			get
			{
				return this._hasInZoneConnectibleParts;
			}
		}

		// Token: 0x1700970A RID: 38666
		// (get) Token: 0x0601D394 RID: 119700 RVA: 0x009FE35D File Offset: 0x009FC55D
		public bool HasPersonalizedParts
		{
			get
			{
				return this.m_personalizationCount > 0;
			}
		}

		// Token: 0x1700970B RID: 38667
		// (get) Token: 0x0601D395 RID: 119701 RVA: 0x009FE368 File Offset: 0x009FC568
		internal int NextWebPartId
		{
			get
			{
				return ++this._wpid;
			}
		}

		// Token: 0x1700970C RID: 38668
		// (get) Token: 0x0601D396 RID: 119702 RVA: 0x009FE386 File Offset: 0x009FC586
		internal bool ValidZonesForSettings
		{
			get
			{
				if (!this._zonePropertiesChecked)
				{
					this.CheckValidZones();
				}
				return this._validZonesForSettings;
			}
		}

		// Token: 0x1700970D RID: 38669
		// (get) Token: 0x0601D397 RID: 119703 RVA: 0x009FE39C File Offset: 0x009FC59C
		internal bool ValidZonesAvailableAdd
		{
			get
			{
				if (!this._zonePropertiesChecked)
				{
					this.CheckValidZones();
				}
				return this._validZonesAvailableAdd;
			}
		}

		// Token: 0x1700970E RID: 38670
		// (get) Token: 0x0601D398 RID: 119704 RVA: 0x009FE3B2 File Offset: 0x009FC5B2
		internal bool ValidZonesAvailableLayout
		{
			get
			{
				if (!this._zonePropertiesChecked)
				{
					this.CheckValidZones();
				}
				return this._validZonesAvailableLayout;
			}
		}

		// Token: 0x1700970F RID: 38671
		// (get) Token: 0x0601D399 RID: 119705 RVA: 0x009FE3C8 File Offset: 0x009FC5C8
		internal bool ValidZonesAvailableEdit
		{
			get
			{
				if (!this._zonePropertiesChecked)
				{
					this.CheckValidZones();
				}
				return this._validZonesAvailableEdit;
			}
		}

		// Token: 0x17009710 RID: 38672
		// (get) Token: 0x0601D39A RID: 119706 RVA: 0x009FE3DE File Offset: 0x009FC5DE
		internal bool ValidSwitchModes
		{
			get
			{
				if (!this._zonePropertiesChecked)
				{
					this.CheckValidZones();
				}
				return this._validSwitchModes;
			}
		}

		// Token: 0x17009711 RID: 38673
		// (get) Token: 0x0601D39B RID: 119707 RVA: 0x009FE3F4 File Offset: 0x009FC5F4
		internal bool ShowLayoutCanvas
		{
			get
			{
				return this.InDesignMode && !this.DownLevelRender;
			}
		}

		// Token: 0x17009712 RID: 38674
		// (get) Token: 0x0601D39C RID: 119708 RVA: 0x009FE409 File Offset: 0x009FC609
		internal Microsoft.SharePoint.WebPartPages.Menu DefaultWebPartMenu
		{
			get
			{
				if (this._defaultWebPartMenu == null)
				{
					this._defaultWebPartMenu = this.GetDefaultWebPartMenu(null);
					this._defaultWebPartMenu.IsWebPartPageDefaultMenu = true;
				}
				return this._defaultWebPartMenu;
			}
		}

		// Token: 0x17009713 RID: 38675
		// (get) Token: 0x0601D39D RID: 119709 RVA: 0x009FE432 File Offset: 0x009FC632
		internal SPWebPartCollection SPWebParts
		{
			get
			{
				this.ThrowIfManagerIsInvalid();
				if (this.m_spWebParts == null)
				{
					this.m_initialState.WebPartManager = this;
					this.m_spWebParts = new SPWebPartCollection(this.m_initialState);
				}
				return this.m_spWebParts;
			}
		}

		// Token: 0x17009714 RID: 38676
		// (get) Token: 0x0601D39E RID: 119710 RVA: 0x009FE465 File Offset: 0x009FC665
		internal ArrayList WebPartZones
		{
			get
			{
				return this._webPartZones;
			}
		}

		// Token: 0x17009715 RID: 38677
		// (get) Token: 0x0601D39F RID: 119711 RVA: 0x009FE470 File Offset: 0x009FC670
		internal string[] WebPartZoneIds
		{
			get
			{
				if (this.m_webPartZoneIds == null)
				{
					object obj = null;
					if (this.Web != null && this.Web.Request != null && this.ServerRelativeUrl != null)
					{
						try
						{
							this.Web.Request.GetZoneIds(this.Web.Url, this.Web.GetWebRelativeUrlFromUrl(this.ServerRelativeUrl), out obj);
						}
						catch (SPException)
						{
							ULS.SendTraceTag(926430817U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Could not retrieve webpart zone IDs.");
							throw;
						}
					}
					this.m_webPartZoneIds = obj as string[];
				}
				return this.m_webPartZoneIds;
			}
		}

		// Token: 0x17009716 RID: 38678
		// (get) Token: 0x0601D3A0 RID: 119712 RVA: 0x009FE510 File Offset: 0x009FC710
		internal string RequestedFileHash
		{
			get
			{
				return this.m_requestedFileHash;
			}
		}

		// Token: 0x17009717 RID: 38679
		// (get) Token: 0x0601D3A1 RID: 119713 RVA: 0x009FE518 File Offset: 0x009FC718
		internal SPFileLevel FileLevel
		{
			get
			{
				return this.m_fileLevel;
			}
		}

		// Token: 0x17009718 RID: 38680
		// (get) Token: 0x0601D3A2 RID: 119714 RVA: 0x009FE520 File Offset: 0x009FC720
		internal Guid DocId
		{
			get
			{
				return this.m_docId;
			}
		}

		// Token: 0x17009719 RID: 38681
		// (get) Token: 0x0601D3A3 RID: 119715 RVA: 0x009FE528 File Offset: 0x009FC728
		internal SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					if (!this.IsContextCurrentValid)
					{
						throw new InvalidOperationException();
					}
					if (this.Context != null)
					{
						this.m_web = SPControl.GetContextWeb(this.Context);
					}
				}
				if (this.m_web == null || this.m_web.IsClosed)
				{
					throw new SPException(SPResource.GetString("SPWebIsClosed", new object[0]));
				}
				return this.m_web;
			}
		}

		// Token: 0x1700971A RID: 38682
		// (get) Token: 0x0601D3A4 RID: 119716 RVA: 0x009FE598 File Offset: 0x009FC798
		internal SPWeb RootWeb
		{
			get
			{
				if (this._rootWeb == null && !this._rootWebAccessDenied)
				{
					if (this.Web.IsRootWeb)
					{
						this._rootWeb = this.Web;
					}
					else
					{
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							try
							{
								this._rootWeb = this.Web.Site.OpenWeb("");
							}
							catch (UnauthorizedAccessException)
							{
								this._rootWebAccessDenied = true;
								this._rootWeb = null;
							}
						}
					}
				}
				return this._rootWeb;
			}
		}

		// Token: 0x1700971B RID: 38683
		// (get) Token: 0x0601D3A5 RID: 119717 RVA: 0x009FE634 File Offset: 0x009FC834
		internal int ClosedWebPartCount
		{
			get
			{
				return this.m_closedWebPartCount;
			}
		}

		// Token: 0x1700971C RID: 38684
		// (get) Token: 0x0601D3A6 RID: 119718 RVA: 0x009FE63C File Offset: 0x009FC83C
		// (set) Token: 0x0601D3A7 RID: 119719 RVA: 0x009FE644 File Offset: 0x009FC844
		internal bool DisableSafeControlsCheck
		{
			get
			{
				return this.m_disableSafeControlsCheck;
			}
			set
			{
				this.m_disableSafeControlsCheck = value;
			}
		}

		// Token: 0x0601D3A8 RID: 119720 RVA: 0x009FE650 File Offset: 0x009FC850
		internal void ThrowIfManagerIsInvalid()
		{
			if (this.m_web == null || this.m_web.IsClosed)
			{
				throw new SPException(SPResource.GetString("SPWebIsClosed", new object[0]));
			}
			if (!this.m_isValid)
			{
				throw new SPException(SPResource.GetString("InvalidWebPartManager", new object[0]));
			}
		}

		// Token: 0x0601D3A9 RID: 119721 RVA: 0x009FE6A6 File Offset: 0x009FC8A6
		internal void AddToClosedWebParts(WebPart aspWebPart)
		{
			if (this.m_closedWebParts == null)
			{
				this.m_closedWebParts = new ArrayList(5);
			}
			this.m_closedWebParts.Add(aspWebPart);
			this.m_closedWebPartCount++;
		}

		// Token: 0x0601D3AA RID: 119722 RVA: 0x009FE6D7 File Offset: 0x009FC8D7
		internal void RemoveFromClosedWebParts(WebPart aspWebPart)
		{
			if (this.m_closedWebParts == null)
			{
				return;
			}
			this.m_closedWebParts.Remove(aspWebPart);
			this.m_closedWebPartCount--;
		}

		// Token: 0x0601D3AB RID: 119723 RVA: 0x009FE6FC File Offset: 0x009FC8FC
		private void AddDynamicWebPart(WebPart webPart)
		{
			if (webPart != null && DeveloperDashboard.IsEnabled)
			{
				webPart.Load += this.webPart_Load;
				webPart.PreRender += this.webPart_PreRender;
			}
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				webPart2.PromoteStateIntoAspWebPart(this, null);
			}
			this.AddWebPartWithRetry(webPart);
		}

		// Token: 0x1700971D RID: 38685
		// (get) Token: 0x0601D3AC RID: 119724 RVA: 0x009FE750 File Offset: 0x009FC950
		internal WebPartManagerInternals ManagerInternals
		{
			get
			{
				return base.Internals;
			}
		}

		// Token: 0x0601D3AD RID: 119725 RVA: 0x009FE758 File Offset: 0x009FC958
		private void AddWebPartWithRetry(WebPart webPart)
		{
			try
			{
				base.Internals.AddWebPart(webPart);
			}
			catch
			{
				this.RemoveWebPartFromControlCollection(webPart);
				if (this.Controls != null)
				{
					foreach (object obj in this.Controls)
					{
						Control control = (Control)obj;
						if (control.ID == webPart.ID)
						{
							ULS.SendTraceTag(7369095U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Duplicate webPart ID of '{0}' adding Web Part to control tree.", new object[] { webPart.ID });
							EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Store);
							if (EffectiveWebPartType.AspNet == effectiveWebPartType)
							{
								ULS.SendTraceTag(7903361U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Duplicate asp.net webPart ID of '{0}' has already been added to the page.", new object[] { webPart.ID });
								throw new WebPartPageUserException(WebPartPageResource.GetString("DuplicateWebPartId"));
							}
							webPart.ID = Utility.StorageKeyToID(Guid.NewGuid());
							try
							{
								base.Internals.AddWebPart(webPart);
							}
							catch
							{
								this.RemoveWebPartFromControlCollection(webPart);
								throw;
							}
							return;
						}
					}
				}
				throw;
			}
		}

		// Token: 0x0601D3AE RID: 119726 RVA: 0x009FE8C8 File Offset: 0x009FCAC8
		internal void SetZoneIndex(WebPart aspWebPart, int zoneIndex)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException();
			}
			if (zoneIndex < 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ZoneIndexError"));
			}
			base.Internals.SetZoneIndex(aspWebPart, zoneIndex);
			WebPart webPart = aspWebPart as WebPart;
			if (webPart != null)
			{
				webPart.PartOrder_NoValidation = zoneIndex;
			}
		}

		// Token: 0x0601D3AF RID: 119727 RVA: 0x009FE910 File Offset: 0x009FCB10
		internal void SetIsStandaloneInternal(WebPart aspWebPart, bool value)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException();
			}
			base.Internals.SetIsStandalone(aspWebPart, value);
		}

		// Token: 0x0601D3B0 RID: 119728 RVA: 0x009FE928 File Offset: 0x009FCB28
		internal void SetIsClosed(WebPart aspWebPart, bool isClosed, bool validate)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = aspWebPart as WebPart;
			if (webPart != null)
			{
				if (validate)
				{
					webPart.ValidateIsIncludedStateChange(!isClosed);
				}
				webPart.IsIncluded_NoValidation = !isClosed;
			}
			base.Internals.SetIsClosed(aspWebPart, isClosed);
			if (isClosed)
			{
				this.AddToClosedWebParts(aspWebPart);
				SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(aspWebPart, "IsOrphaned");
				if ((spattachedProperty == null || !(bool)spattachedProperty.Value) && !Utility.CheckForCustomToolpane(this.Page))
				{
					this.RemoveWebPartFromControlCollection(aspWebPart);
				}
			}
		}

		// Token: 0x0601D3B1 RID: 119729 RVA: 0x009FE9AC File Offset: 0x009FCBAC
		internal void SetZoneID(WebPart aspWebPart, string zoneID, bool validate)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = aspWebPart as WebPart;
			if (webPart != null)
			{
				if (validate)
				{
					webPart.ValidateZoneIDStateChange(zoneID);
				}
				webPart.ZoneID_NoValidation = zoneID;
			}
			base.Internals.SetZoneID(aspWebPart, zoneID);
			SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(aspWebPart, "ZoneID");
			if (spattachedProperty == null)
			{
				spattachedProperty = new SPAttachedProperty(zoneID, false, PersonalizationScope.Shared);
				this.AttachedProperties.Set(aspWebPart, "ZoneID", spattachedProperty);
			}
			spattachedProperty.Value = zoneID;
		}

		// Token: 0x0601D3B2 RID: 119730 RVA: 0x009FEA24 File Offset: 0x009FCC24
		internal string GetZoneID(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			string text = base.Internals.GetZoneID(webPart);
			if (string.IsNullOrEmpty(text))
			{
				SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(webPart, "ZoneID");
				if (spattachedProperty == null)
				{
					WebPart webPart2 = webPart as WebPart;
					if (webPart2 != null)
					{
						text = webPart2.ZoneID_NoValidation;
					}
				}
				else
				{
					text = (string)spattachedProperty.Value;
				}
			}
			return text;
		}

		// Token: 0x0601D3B3 RID: 119731 RVA: 0x009FEA8C File Offset: 0x009FCC8C
		internal bool GetEffectiveAllowZoneChange(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (webPart.AllowZoneChange)
			{
				return true;
			}
			string zoneID = this.GetZoneID(webPart);
			return string.IsNullOrEmpty(zoneID) || base.Zones[zoneID] == null;
		}

		// Token: 0x0601D3B4 RID: 119732 RVA: 0x009FEAD2 File Offset: 0x009FCCD2
		public Guid GetStorageKey(WebPart webPart)
		{
			this.ThrowIfNotOnPage(webPart);
			return WSSProps.GetStorageKey(webPart, this.AttachedProperties);
		}

		// Token: 0x0601D3B5 RID: 119733 RVA: 0x009FEAE7 File Offset: 0x009FCCE7
		public override bool IsAuthorized(Type type, string path, string authorizationFilter, bool isShared)
		{
			if (null == type)
			{
				throw new ArgumentNullException("type");
			}
			return true;
		}

		// Token: 0x1700971E RID: 38686
		// (get) Token: 0x0601D3B6 RID: 119734 RVA: 0x009FEB00 File Offset: 0x009FCD00
		internal string CrossPageQueryString
		{
			get
			{
				try
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "XPage");
					if (value != null)
					{
						return value;
					}
				}
				catch
				{
				}
				return string.Empty;
			}
		}

		// Token: 0x1700971F RID: 38687
		// (get) Token: 0x0601D3B7 RID: 119735 RVA: 0x009FEB48 File Offset: 0x009FCD48
		internal string AspCrossPageQueryString
		{
			get
			{
				try
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "AspXPage");
					if (value != null)
					{
						return value;
					}
				}
				catch
				{
				}
				return string.Empty;
			}
		}

		// Token: 0x17009720 RID: 38688
		// (get) Token: 0x0601D3B8 RID: 119736 RVA: 0x009FEB90 File Offset: 0x009FCD90
		// (set) Token: 0x0601D3B9 RID: 119737 RVA: 0x009FEB98 File Offset: 0x009FCD98
		internal bool DisableConnectionsMenus
		{
			get
			{
				return this._disableMenus;
			}
			set
			{
				this._disableMenus = value;
			}
		}

		// Token: 0x17009721 RID: 38689
		// (get) Token: 0x0601D3BA RID: 119738 RVA: 0x009FEBA4 File Offset: 0x009FCDA4
		internal bool AllowGlobalCatalog
		{
			get
			{
				if (!this._allowGlobalCatalogSet)
				{
					try
					{
						if (SearchAWS.LibraryUrl != null)
						{
							if (this.toolPane == null || !this.toolPane.InCustomToolPane)
							{
								this._allowGlobalCatalog = this.Web.AllowGlobalCatalog;
							}
							else
							{
								this._allowGlobalCatalog = this.Web.Site.WebApplication.AllowAccessToWebPartCatalog;
							}
						}
						else
						{
							this._allowGlobalCatalog = false;
						}
					}
					catch
					{
						this._allowGlobalCatalog = false;
					}
					finally
					{
						this._allowGlobalCatalogSet = true;
					}
				}
				return this._allowGlobalCatalog;
			}
		}

		// Token: 0x0601D3BB RID: 119739 RVA: 0x009FEC44 File Offset: 0x009FCE44
		internal static string CreateDisplayTitle(string title, WebPart webPart, int count, bool bForToolTip)
		{
			string text = title;
			string text2 = new string('\u202d', 1);
			string text3 = new string('\u202c', 1);
			bool flag = !bForToolTip && !Utility.IsBidiWeb();
			bool flag2;
			if (webPart.IsStandalone && webPart is WebPart)
			{
				flag2 = ((WebPart)webPart).IsVisible;
			}
			else
			{
				flag2 = !webPart.Hidden;
			}
			if (!flag2)
			{
				text = WebPartPageResource.GetString("HiddenFormatString", new object[]
				{
					flag ? text2 : "",
					flag ? text3 : "",
					text
				});
			}
			if (webPart is ErrorWebPart)
			{
				text = WebPartPageResource.GetString("ErrorFormatString", new object[] { text });
			}
			if (count != 0)
			{
				string text4 = text;
				text = string.Concat(new string[]
				{
					text4,
					" ",
					flag ? text2 : "",
					"[",
					count.ToString(CultureInfo.CurrentCulture),
					"]",
					flag ? text3 : ""
				});
			}
			return text;
		}

		// Token: 0x0601D3BC RID: 119740 RVA: 0x009FED6C File Offset: 0x009FCF6C
		private static IDictionary CreateDisplayTitles(IEnumerable controls, bool bForToolTip)
		{
			if (controls == null)
			{
				throw new ArgumentNullException("controls");
			}
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			foreach (object obj in controls)
			{
				WebPart webPart = (WebPart)obj;
				string text = webPart.Title;
				if (string.IsNullOrEmpty(text))
				{
					text = WebPartPageResource.GetString("Untitled");
				}
				if (webPart is UnauthorizedWebPart)
				{
					hashtable[webPart] = text;
				}
				else
				{
					ArrayList arrayList = (ArrayList)hashtable2[text];
					if (arrayList == null)
					{
						arrayList = new ArrayList();
						hashtable2[text] = arrayList;
						hashtable[webPart] = SPWebPartManager.CreateDisplayTitle(text, webPart, 0, bForToolTip);
					}
					else
					{
						int count = arrayList.Count;
						if (count == 1)
						{
							WebPart webPart2 = (WebPart)arrayList[0];
							hashtable[webPart2] = SPWebPartManager.CreateDisplayTitle(text, webPart2, 1, bForToolTip);
						}
						hashtable[webPart] = SPWebPartManager.CreateDisplayTitle(text, webPart, count + 1, bForToolTip);
					}
					arrayList.Add(webPart);
				}
			}
			return hashtable;
		}

		// Token: 0x0601D3BD RID: 119741 RVA: 0x009FEE8C File Offset: 0x009FD08C
		private IDictionary CreateDisplayTitles(bool bForToolTip)
		{
			return SPWebPartManager.CreateDisplayTitles(this.Controls, bForToolTip);
		}

		// Token: 0x0601D3BE RID: 119742 RVA: 0x009FEE9C File Offset: 0x009FD09C
		private string GetDisplayTitle(WebPart webPart, bool bForToolTip)
		{
			string text = string.Empty;
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (!this._allowCreateDisplayTitles)
			{
				return text;
			}
			if (!bForToolTip)
			{
				if (this._displayTitles == null)
				{
					this._displayTitles = this.CreateDisplayTitles(bForToolTip);
				}
				text = (string)this._displayTitles[webPart];
			}
			else
			{
				if (this._displayTitlesForToolTip == null)
				{
					this._displayTitlesForToolTip = this.CreateDisplayTitles(bForToolTip);
				}
				text = (string)this._displayTitlesForToolTip[webPart];
			}
			return text;
		}

		// Token: 0x0601D3BF RID: 119743 RVA: 0x009FEF1C File Offset: 0x009FD11C
		protected override string GetDisplayTitle(WebPart webPart)
		{
			string text = string.Empty;
			text = this.GetDisplayTitle(webPart, false);
			if (string.IsNullOrEmpty(text) && webPart.Title != null)
			{
				text = webPart.Title;
			}
			return text;
		}

		// Token: 0x0601D3C0 RID: 119744 RVA: 0x009FEF50 File Offset: 0x009FD150
		internal string GetDisplayTitleForToolTip(WebPart webPart)
		{
			string text = string.Empty;
			text = this.GetDisplayTitle(webPart, true);
			if (string.IsNullOrEmpty(text) && webPart.Title != null)
			{
				text = webPart.Title;
			}
			return text;
		}

		// Token: 0x0601D3C1 RID: 119745 RVA: 0x009FEF84 File Offset: 0x009FD184
		internal WebPartZone FindZoneByID(string zoneID)
		{
			if (this.WebPartZones != null)
			{
				foreach (object obj in this.WebPartZones)
				{
					WebPartZone webPartZone = (WebPartZone)obj;
					if (WebPartZone.CompareZoneIDs(webPartZone.ID, zoneID) == 0)
					{
						return webPartZone;
					}
				}
			}
			return null;
		}

		// Token: 0x17009722 RID: 38690
		// (get) Token: 0x0601D3C2 RID: 119746 RVA: 0x009FEFF4 File Offset: 0x009FD1F4
		internal bool IsContextCurrentValid
		{
			get
			{
				if (this._isContextCurrentValid == BoolTriState.Null)
				{
					this._isContextCurrentValid = ((HttpContext.Current != null) ? BoolTriState.True : BoolTriState.False);
				}
				return this._isContextCurrentValid == BoolTriState.True;
			}
		}

		// Token: 0x17009723 RID: 38691
		// (get) Token: 0x0601D3C3 RID: 119747 RVA: 0x009FF018 File Offset: 0x009FD218
		internal bool InDesignMode
		{
			get
			{
				if (this._inDesignModeFormField == BoolTriState.Null)
				{
					this._inDesignModeFormField = ((this.IsContextCurrentValid && (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form) == "1" || this.DisplayMode == WebPartManager.DesignDisplayMode)) ? BoolTriState.True : BoolTriState.False);
				}
				return (this._inDesignModeFormField == BoolTriState.True && this.DisplayMode != WebPartManager.BrowseDisplayMode) || (this.toolPane != null && this.toolPane.NeedLayoutCanvas);
			}
		}

		// Token: 0x17009724 RID: 38692
		// (get) Token: 0x0601D3C4 RID: 119748 RVA: 0x009FF09A File Offset: 0x009FD29A
		private string LayoutChanges
		{
			get
			{
				if (!this.IsContextCurrentValid)
				{
					return string.Empty;
				}
				return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_LayoutChanges", SPRequestParameterSource.Form);
			}
		}

		// Token: 0x17009725 RID: 38693
		// (get) Token: 0x0601D3C5 RID: 119749 RVA: 0x009FF0BF File Offset: 0x009FD2BF
		internal bool RestorePageDefaults
		{
			get
			{
				return this.IsContextCurrentValid && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOWebPartPage_RestorePageDefault", SPRequestParameterSource.Form) == "true";
			}
		}

		// Token: 0x17009726 RID: 38694
		// (get) Token: 0x0601D3C6 RID: 119750 RVA: 0x009FF0EC File Offset: 0x009FD2EC
		internal bool RestorePartDefaults
		{
			get
			{
				return this.IsContextCurrentValid && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSO_RestoreSettings", SPRequestParameterSource.Form) != null && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSO_RestoreSettings", SPRequestParameterSource.Form) != "0";
			}
		}

		// Token: 0x17009727 RID: 38695
		// (get) Token: 0x0601D3C7 RID: 119751 RVA: 0x009FF13C File Offset: 0x009FD33C
		internal string RestorePartDefaultsPartID
		{
			get
			{
				return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSO_RestoreSettings", SPRequestParameterSource.Form);
			}
		}

		// Token: 0x17009728 RID: 38696
		// (get) Token: 0x0601D3C8 RID: 119752 RVA: 0x009FF153 File Offset: 0x009FD353
		internal Guid ExplicitStorageKey
		{
			get
			{
				return this._explicitStorageKey;
			}
		}

		// Token: 0x0601D3C9 RID: 119753 RVA: 0x009FF15C File Offset: 0x009FD35C
		private void SetupExplicitStorageKey()
		{
			try
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(HttpContext.Current.Request, "ShowWebPart");
				string text;
				if (value == null)
				{
					text = (string)this.ViewState["ShowWebPartValue"];
				}
				else
				{
					text = value.Value.ToString();
				}
				if (text != null)
				{
					this._explicitStorageKey = new Guid(text);
					this.ViewState["ShowWebPartValue"] = text;
				}
			}
			catch (InvalidCastException)
			{
			}
		}

		// Token: 0x0601D3CA RID: 119754 RVA: 0x009FF1EC File Offset: 0x009FD3EC
		private static void InitializeRuntimeFilter()
		{
			if (HttpContext.Current == null)
			{
				return;
			}
			string text = null;
			string text2 = null;
			string text3 = string.Empty;
			IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/RuntimeFilter");
			if (dictionary == null)
			{
				return;
			}
			Utility.InitializeFromDictionary(dictionary, "Assembly", ref text);
			Utility.InitializeFromDictionary(dictionary, "Class", ref text2);
			Utility.InitializeFromDictionary(dictionary, "BuilderURL", ref WebPart.__isIncludedFilterBuilderUrl);
			if (text != null && text2 != null)
			{
				try
				{
					Assembly assembly = SPAssemblyLoader.LoadStrongNamedAssembly(text);
					if (assembly != null)
					{
						Type type = assembly.GetType(text2, true, true);
						if (type != null)
						{
							bool flag = false;
							if (!typeof(IRuntimeFilter2).IsAssignableFrom(type))
							{
								if (!typeof(IRuntimeFilter).IsAssignableFrom(type))
								{
									throw new Exception(WebPartPageResource.GetString("RuntimeFilterNotSupported"));
								}
								if (WebPart.__isIncludedFilterBuilderUrl == null)
								{
									throw new Exception(WebPartPageResource.GetString("BuilderUrlNotSpecified"));
								}
								WebPart.__isIncludedFilterBuilderUrl = HttpUtility.UrlDecode(WebPart.__isIncludedFilterBuilderUrl);
							}
							if (!flag)
							{
								SPWebPartManager.RuntimeFilter = (IRuntimeFilter)Activator.CreateInstance(type, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture);
								SPWebPartManager.__runtimeFilterStringsHashtable = new Hashtable();
							}
						}
					}
				}
				catch (Exception ex)
				{
					text3 = ex.Message;
				}
			}
			if (SPWebPartManager.RuntimeFilter == null)
			{
				SPWebPartManager.s_runtimeFilterInitErrorString = text3;
			}
		}

		// Token: 0x0601D3CB RID: 119755 RVA: 0x009FF338 File Offset: 0x009FD538
		internal static bool IsDownLevelRender(HttpContext httpContext)
		{
			return httpContext == null || (Utility.GetBrowserType(httpContext) != BrowserType.Type1 && Utility.GetBrowserTier(httpContext) > 2);
		}

		// Token: 0x0601D3CC RID: 119756 RVA: 0x009FF352 File Offset: 0x009FD552
		internal static bool IsIE50UpRender(HttpContext httpContext)
		{
			return httpContext != null && ((Utility.BrowserIsIE(httpContext.Request.Browser) && Utility.GetBrowserType(httpContext) != BrowserType.Type3) || Utility.IsWebServiceRequest());
		}

		// Token: 0x0601D3CD RID: 119757 RVA: 0x009FF37B File Offset: 0x009FD57B
		internal static bool IsFF30UpRender(HttpContext httpContext)
		{
			return httpContext != null && ((Utility.BrowserIsFF20OrAbove(httpContext.Request.Browser) && Utility.GetBrowserType(httpContext) != BrowserType.Type3) || Utility.IsWebServiceRequest());
		}

		// Token: 0x17009729 RID: 38697
		// (get) Token: 0x0601D3CE RID: 119758 RVA: 0x009FF3A4 File Offset: 0x009FD5A4
		internal SharePointDataProvider SharePointDataProvider
		{
			get
			{
				if (this._dataProvider == null)
				{
					this._dataProvider = new SharePointDataProvider();
				}
				return this._dataProvider;
			}
		}

		// Token: 0x1700972A RID: 38698
		// (get) Token: 0x0601D3CF RID: 119759 RVA: 0x009FF3BF File Offset: 0x009FD5BF
		internal bool DownLevelRender
		{
			get
			{
				return this._downLevelRender;
			}
		}

		// Token: 0x1700972B RID: 38699
		// (get) Token: 0x0601D3D0 RID: 119760 RVA: 0x009FF3C7 File Offset: 0x009FD5C7
		internal BrowserType BrowserType
		{
			get
			{
				return this._currentBrowser;
			}
		}

		// Token: 0x1700972C RID: 38700
		// (get) Token: 0x0601D3D1 RID: 119761 RVA: 0x009FF3CF File Offset: 0x009FD5CF
		internal bool IE50UpRender
		{
			get
			{
				return this._isIEBrowser && this._currentBrowser != BrowserType.Type3;
			}
		}

		// Token: 0x0601D3D2 RID: 119762 RVA: 0x009FF3E8 File Offset: 0x009FD5E8
		private bool BeginWebPartDataFetch()
		{
			bool flag = false;
			foreach (object obj in this.InsideAndOutsideZoneWebParts)
			{
				WebPart webPart = (WebPart)obj;
				IConnectionData connectionData = webPart as IConnectionData;
				if (connectionData != null && !webPart.IsClosed && connectionData.GetRequiresData())
				{
					flag = true;
					connectionData.GetData();
				}
			}
			return flag;
		}

		// Token: 0x0601D3D3 RID: 119763 RVA: 0x009FF464 File Offset: 0x009FD664
		protected override void OnPreRender(EventArgs e)
		{
			SPWebPartEventTimeCounter spwebPartEventTimeCounter = SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter();
			if (spwebPartEventTimeCounter != null)
			{
				spwebPartEventTimeCounter.Reset();
				spwebPartEventTimeCounter.RecordEvent("SPWebPartManager OnPreRender");
			}
			SPPageContentManager.RegisterHiddenField(this.Page, SPWebPartManager.PostbackSourceFieldName, "");
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOSPWebPartManager_DisplayModeName", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(this.DisplayMode.Name));
			if (SPContext.Current.List != null && SPContext.Current.FormContext != null && SPContext.Current.FormContext.FormMode != SPControlMode.New && SPContext.Current.FormContext.FormMode != SPControlMode.Invalid && SPContext.Current.ShouldRegisterRelationshipsPageComponentOnPage(this.Page))
			{
				SPPageContentManager.RegisterHiddenField(this.Page, "currentListForRelationshipsRibbon", SPContext.Current.List.ID.ToString("B").ToUpperInvariant());
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOSPWebPartManager_ExitingDesignMode", "false");
			SPWebPartManager.RegisterOWSScript(this, this.Page, this.Web);
			string text = "var _fV4UI = true;";
			if (this.Web.UIVersion > 3 && this.Page != null)
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPWebPartManager), "v4flag", text);
			}
			string text2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, SPWebPartManager._sharedFieldName, SPRequestParameterSource.Form) ?? string.Empty;
			SPPageContentManager.RegisterHiddenField(this.Page, SPWebPartManager._sharedFieldName, text2);
			if (!Utility.CheckForCustomToolpane(this.Page))
			{
				this.RegisterSPWebPartManagerScript();
				if (!SPKillSwitch.IsActivated(SPWebPartManager.refactorRegisterRibbonTabsKillSwitch, "02/09/2017", "add null ref check in RegisterRibbonTabs and break into smaller functions"))
				{
					this.RegisterRibbonTabs();
				}
				else
				{
					this.RegisterRibbonTabsOld();
				}
			}
			if (!this.DownLevelRender)
			{
				this.RegisterPopupMenuScript();
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOSPWebPartManager_OldDisplayModeName", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(this.DisplayMode.Name));
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOSPWebPartManager_StartWebPartEditingName", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode("false"));
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOSPWebPartManager_EndWebPartEditing", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode("false"));
			base.OnPreRender(e);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UserEngagementLogging))
			{
				using (new SPMonitoredScope("UserEngagementLogging:ViewedWebPartPage", 5U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(0)
				}))
				{
					this.WriteWebPartManagerEngagementEvent("ViewedWebPartPage");
				}
			}
		}

		// Token: 0x0601D3D4 RID: 119764 RVA: 0x009FF6C4 File Offset: 0x009FD8C4
		protected override void Render(HtmlTextWriter writer)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
			{
				this.RenderClientSideWebPartScript(writer);
			}
			base.Render(writer);
			if (this.m_textBlocks != null)
			{
				writer.Write(this.m_textBlocks.ToString());
			}
		}

		// Token: 0x1700972D RID: 38701
		// (get) Token: 0x0601D3D5 RID: 119765 RVA: 0x009FF6F9 File Offset: 0x009FD8F9
		internal Dictionary<WebPart, SPWebPartManager.WebPartContextualInfoEx> WebPartContextualInfos
		{
			get
			{
				if (this.m_contextualInfos == null)
				{
					this.m_contextualInfos = new Dictionary<WebPart, SPWebPartManager.WebPartContextualInfoEx>();
				}
				return this.m_contextualInfos;
			}
		}

		// Token: 0x0601D3D6 RID: 119766 RVA: 0x009FF714 File Offset: 0x009FD914
		private void RegisterRibbonTabsOld()
		{
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current == null)
			{
				return;
			}
			if (base.Zones.Count == 0)
			{
				return;
			}
			bool isListViewOrListFormPageApproximately = SPContext.IsListViewOrListFormPageApproximately;
			if (this.InDesignMode || !isListViewOrListFormPageApproximately)
			{
				current.MakeTabAvailable("Ribbon.WebPartPage");
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append("\r\nfunction _RegisterWebPartPageCUI()\r\n{\r\n    var initInfo = {");
			bool flag = SiteActions.ShouldShowEditPageMenuItem(this.Page);
			stringBuilder.Append("editable: ");
			stringBuilder.Append(flag ? "true" : "false");
			stringBuilder.Append(",isEditMode: ");
			stringBuilder.Append(this.InDesignMode ? "true" : "false");
			bool flag2 = this.InDesignMode;
			if (this.PersonalizationMode && !this.Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts))
			{
				flag2 = false;
			}
			stringBuilder.Append(",allowWebPartAdder: ");
			stringBuilder.Append(flag2 ? "true" : "false");
			if (SPContext.IsPageDoclibItem)
			{
				SPContext spcontext = SPContext.Current;
				stringBuilder.Append(",listId: \"");
				stringBuilder.Append(spcontext.ListId.ToString("B"));
				stringBuilder.Append("\",itemId: ");
				stringBuilder.Append(spcontext.PageItemId);
				stringBuilder.Append(",recycleBinEnabled: ");
				stringBuilder.Append(spcontext.Site.WebApplication.RecycleBinEnabled ? "true" : "false");
				stringBuilder.Append(",enableMinorVersioning: ");
				stringBuilder.Append(spcontext.List.EnableMinorVersions ? "true" : "false");
				stringBuilder.Append(",enableModeration: ");
				stringBuilder.Append(spcontext.List.EnableModeration ? "true" : "false");
				stringBuilder.Append(",forceCheckout: ");
				stringBuilder.Append(spcontext.List.ForceCheckout ? "true" : "false");
				stringBuilder.Append(",rootFolderUrl: \"");
				stringBuilder.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(spcontext.List.RootFolderUrl));
				SPBasePermissions value = spcontext.ContextPageInfo.BasePermissions.Value;
				stringBuilder.Append("\",itemPermissions:");
				stringBuilder.Append(SPUtility.BasePermissionsToJson(value));
			}
			stringBuilder.Append("};\r\n    SP.Ribbon.WebPartComponent.registerWithPageManager(initInfo);\r\n    var wpcomp = SP.Ribbon.WebPartComponent.get_instance();\r\n    var hid;\r\n    hid = document.getElementById(\"_wpSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wpid = hid.value;\r\n        if (wpid.length > 0)\r\n        {\r\n            var zc = document.getElementById(wpid);\r\n            if (zc != null)\r\n                wpcomp.selectWebPart(zc, false);\r\n        }\r\n    }\r\n    hid = document.getElementById(\"_wzSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wzid = hid.value;\r\n        if (wzid.length > 0)\r\n        {\r\n            wpcomp.selectWebPartZone(null, wzid);\r\n        }\r\n    }\r\n};\r\nfunction __RegisterWebPartPageCUI() {\r\nExecuteOrDelayUntilScriptLoaded(_RegisterWebPartPageCUI, \"sp.ribbon.js\");}\r\n_spBodyOnLoadFunctionNames.push(\"__RegisterWebPartPageCUI\");");
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(WebPartPage), "wpcompInit", stringBuilder.ToString());
			this.AddPageModeIndicatorStatusIfNecessary();
			string text = string.Empty;
			string text2 = string.Empty;
			WebPartCollection webParts = base.WebParts;
			if (this.Page.IsPostBack)
			{
				if (this.InDesignMode && this.toolPane != null)
				{
					WebPart selectedAspWebPart = this.toolPane.SelectedAspWebPart;
					if (selectedAspWebPart != null)
					{
						text = "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(selectedAspWebPart);
					}
				}
				else
				{
					text = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "_wpSelected", SPRequestParameterSource.Form);
					text2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "_wzSelected", SPRequestParameterSource.Form);
				}
			}
			else if (webParts.Count == 1 && isListViewOrListFormPageApproximately)
			{
				text = "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(webParts[0]);
			}
			if (this.InDesignMode)
			{
				if (string.IsNullOrEmpty(current.ActiveTabId) && !isListViewOrListFormPageApproximately)
				{
					current.SetInitialTabId("Ribbon.WebPartPage", "WSSWebPartPage");
				}
				current.MakeTabAvailable("Ribbon.WebPartInsert.Tab", "WSSWebPartPage");
				current.MakeTabAvailable("Ribbon.WebPartOption", "WSSWebPartPage");
			}
			if (SPUtility.IsBlogSitePage(this.Page))
			{
				current.DisableVisibilityContext("WSSFullPage");
				if (!this.InDesignMode)
				{
					current.DisableVisibilityContext("WSSWebPartPage");
				}
			}
			ScriptLink.RegisterOnDemand(this.Page, "inplview.js", false);
			bool flag3 = false;
			if (webParts.Count > 0 && current != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder(webParts.Count * 512);
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "var {0} = new Object();", new object[] { "_spWebPartComponents" });
				int num = 0;
				WebPartContextualInfo webPartContextualInfo = null;
				bool flag4 = false;
				foreach (object obj in webParts)
				{
					WebPart webPart = (WebPart)obj;
					WebPartContextualInfo webPartContextualInfo2 = null;
					IWebPartPageComponentProvider webPartPageComponentProvider = webPart as IWebPartPageComponentProvider;
					if (webPartPageComponentProvider != null)
					{
						webPartContextualInfo2 = webPartPageComponentProvider.WebPartContextualInfo;
						if (webPartContextualInfo2 != null)
						{
							num++;
							webPartContextualInfo = webPartContextualInfo2;
						}
					}
					this.WebPartContextualInfos[webPart] = new SPWebPartManager.WebPartContextualInfoEx
					{
						WebPartContextualInfo = webPartContextualInfo2
					};
					XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
					SPList splist = ((xsltListViewWebPart != null) ? xsltListViewWebPart.SPList : null);
					if (this.Web.WebTemplateId == 9 && xsltListViewWebPart != null)
					{
						SPView view = xsltListViewWebPart.view;
						if (splist != null && view != null && SPUtility.IsBlogFreeFormListViews(splist, view))
						{
							if (splist.BaseTemplate == SPListTemplateType.Posts)
							{
								WebPartContextualInfo webPartContextualInfo3 = this.WebPartContextualInfos[webPart].WebPartContextualInfo;
								if (webPartContextualInfo3 != null)
								{
									webPartContextualInfo3.ConvertableToNormalTab = true;
									flag4 = true;
									webPartContextualInfo3.InitPageComponentScript = null;
								}
							}
							else
							{
								this.WebPartContextualInfos[webPart] = new SPWebPartManager.WebPartContextualInfoEx
								{
									WebPartContextualInfo = null
								};
							}
						}
					}
					else if (this.Web.WebTemplateId == 21 && splist != null && splist.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
					{
						flag3 = true;
					}
				}
				bool flag5 = flag4 || (num == 1 && webPartContextualInfo.ConvertableToNormalTab);
				bool flag6 = (webParts.Count == 1 && isListViewOrListFormPageApproximately) || flag3 || flag5;
				foreach (SPWebPartManager.WebPartContextualInfoEx webPartContextualInfoEx in this.WebPartContextualInfos.Values)
				{
					if (webPartContextualInfoEx.WebPartContextualInfo != null)
					{
						webPartContextualInfoEx.InitiallyVisible = flag6;
					}
				}
				foreach (object obj2 in webParts)
				{
					WebPart webPart2 = (WebPart)obj2;
					WebPartContextualInfo webPartContextualInfo4 = this.WebPartContextualInfos[webPart2].WebPartContextualInfo;
					if (webPartContextualInfo4 != null)
					{
						flag6 = this.WebPartContextualInfos[webPart2].InitiallyVisible;
						foreach (WebPartRibbonContextualGroup webPartRibbonContextualGroup in webPartContextualInfo4.ContextualGroups)
						{
							if (flag6)
							{
								current.MakeContextualGroupInitiallyVisible(webPartRibbonContextualGroup.Id, webPartRibbonContextualGroup.VisibilityContext);
							}
						}
						string text3 = null;
						foreach (WebPartRibbonTab webPartRibbonTab in webPartContextualInfo4.Tabs)
						{
							if (text3 == null)
							{
								text3 = webPartRibbonTab.Id;
							}
							current.MakeTabAvailable(webPartRibbonTab.Id, webPartRibbonTab.VisibilityContext);
						}
						string text4 = string.Format(CultureInfo.InvariantCulture, "{0}[\"{1}\"]", new object[]
						{
							"_spWebPartComponents",
							SPWebPartManager.GetDomObjectID(webPart2)
						});
						stringBuilder2.Append(text4);
						stringBuilder2.Append(" = new Object();");
						if (this.m_web.UIVersion >= 15 && !SPContext.Current.IsPopUI && !webPartContextualInfo4.AllowFirstTabOverride)
						{
							current.MakeTabAvailable("Ribbon.Read");
							stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"Ribbon.Read\";", new object[]
							{
								"_spWebPartComponents",
								SPWebPartManager.GetDomObjectID(webPart2)
							});
						}
						else if (text3 != null)
						{
							stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"{2}\";", new object[]
							{
								"_spWebPartComponents",
								SPWebPartManager.GetDomObjectID(webPart2),
								Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(text3)
							});
						}
						if (!string.IsNullOrEmpty(webPartContextualInfo4.InitPageComponentScript))
						{
							stringBuilder2.Append(text4);
							stringBuilder2.Append(".initPageComponentScript = \"");
							stringBuilder2.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.InitPageComponentScript));
							stringBuilder2.Append("\";");
						}
						StringBuilder stringBuilder3 = new StringBuilder();
						stringBuilder3.Append("[");
						for (int i = 0; i < webPartContextualInfo4.ContextualGroups.Count; i++)
						{
							if (i != 0)
							{
								stringBuilder3.Append(", ");
							}
							stringBuilder3.Append("\"");
							stringBuilder3.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.ContextualGroups[i].Command));
							stringBuilder3.Append("\"");
						}
						stringBuilder3.Append("]");
						stringBuilder2.Append(text4);
						stringBuilder2.Append(".contextualGroupCommands = ");
						stringBuilder2.Append(stringBuilder3.ToString());
						stringBuilder2.Append(";");
						bool flag7 = webPartContextualInfo4.ContextualGroups.Count > 0 && !flag6;
						stringBuilder2.Append(text4);
						stringBuilder2.Append(".hasNonPromotedContextualGroups = ");
						stringBuilder2.Append(flag7 ? "true" : "false");
						stringBuilder2.Append(";");
						stringBuilder2.Append(text4);
						stringBuilder2.Append(".isDefaultWebPart = ");
						stringBuilder2.Append(flag6 ? "true" : "false");
						stringBuilder2.Append(";");
						if (!string.IsNullOrEmpty(webPartContextualInfo4.PageComponentId))
						{
							stringBuilder2.Append(text4);
							stringBuilder2.Append(".pageComponentId = \"");
							stringBuilder2.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.PageComponentId));
							stringBuilder2.Append("\";");
						}
						if (!string.IsNullOrEmpty(webPartContextualInfo4.StorageId))
						{
							stringBuilder2.Append(text4);
							stringBuilder2.Append(".storageId=\"");
							stringBuilder2.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo4.StorageId));
							stringBuilder2.Append("\";");
						}
						if (flag6 && string.IsNullOrEmpty(text))
						{
							text = "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(webPart2);
						}
					}
				}
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPWebPartManager), "_spWebPartComponents", stringBuilder2.ToString());
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "_wpSelected", Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text));
			SPPageContentManager.RegisterHiddenField(this.Page, "_wzSelected", Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text2));
		}

		// Token: 0x0601D3D7 RID: 119767 RVA: 0x00A001F8 File Offset: 0x009FE3F8
		private void RegisterRibbonTabs()
		{
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current == null)
			{
				return;
			}
			if (base.Zones == null || base.Zones.Count == 0)
			{
				return;
			}
			bool isListViewOrListFormPageApproximately = SPContext.IsListViewOrListFormPageApproximately;
			if (this.InDesignMode || !isListViewOrListFormPageApproximately)
			{
				current.MakeTabAvailable("Ribbon.WebPartPage");
			}
			this.RegisterRibbonTabs_RegisterStartUpScript();
			this.AddPageModeIndicatorStatusIfNecessary();
			string text = string.Empty;
			string text2 = string.Empty;
			WebPartCollection webParts = base.WebParts;
			if (this.Page != null && this.Page.IsPostBack)
			{
				if (this.InDesignMode && this.toolPane != null)
				{
					WebPart selectedAspWebPart = this.toolPane.SelectedAspWebPart;
					if (selectedAspWebPart != null)
					{
						text = "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(selectedAspWebPart);
					}
				}
				else
				{
					text = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "_wpSelected", SPRequestParameterSource.Form);
					text2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "_wzSelected", SPRequestParameterSource.Form);
				}
			}
			else if (webParts != null && webParts.Count == 1 && isListViewOrListFormPageApproximately)
			{
				text = "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(webParts[0]);
			}
			if (this.InDesignMode)
			{
				if (string.IsNullOrEmpty(current.ActiveTabId) && !isListViewOrListFormPageApproximately)
				{
					current.SetInitialTabId("Ribbon.WebPartPage", "WSSWebPartPage");
				}
				current.MakeTabAvailable("Ribbon.WebPartInsert.Tab", "WSSWebPartPage");
				current.MakeTabAvailable("Ribbon.WebPartOption", "WSSWebPartPage");
			}
			if (SPUtility.IsBlogSitePage(this.Page))
			{
				current.DisableVisibilityContext("WSSFullPage");
				if (!this.InDesignMode)
				{
					current.DisableVisibilityContext("WSSWebPartPage");
				}
			}
			ScriptLink.RegisterOnDemand(this.Page, "inplview.js", false);
			if (webParts.Count > 0)
			{
				string text3 = this.RegisterRibbonTabs_RegisterClientScript(webParts, current);
				text = (string.IsNullOrEmpty(text) ? text3 : text);
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "_wpSelected", Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text));
			SPPageContentManager.RegisterHiddenField(this.Page, "_wzSelected", Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text2));
		}

		// Token: 0x0601D3D8 RID: 119768 RVA: 0x00A003E0 File Offset: 0x009FE5E0
		private void RegisterRibbonTabs_RegisterStartUpScript()
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append("\r\nfunction _RegisterWebPartPageCUI()\r\n{\r\n    var initInfo = {");
			bool flag = SiteActions.ShouldShowEditPageMenuItem(this.Page);
			stringBuilder.Append("editable: ");
			stringBuilder.Append(flag ? "true" : "false");
			stringBuilder.Append(",isEditMode: ");
			stringBuilder.Append(this.InDesignMode ? "true" : "false");
			bool flag2 = this.InDesignMode;
			if (this.PersonalizationMode && this.Web != null && !this.Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts))
			{
				flag2 = false;
			}
			stringBuilder.Append(",allowWebPartAdder: ");
			stringBuilder.Append(flag2 ? "true" : "false");
			if (SPContext.IsPageDoclibItem)
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext != null && spcontext.Site != null && spcontext.Site.WebApplication != null && spcontext.List != null)
				{
					Guid listId = spcontext.ListId;
					if (spcontext.ContextPageInfo != null && spcontext.ContextPageInfo.BasePermissions != null)
					{
						stringBuilder.Append(",listId: \"");
						stringBuilder.Append(spcontext.ListId.ToString("B"));
						stringBuilder.Append("\",itemId: ");
						stringBuilder.Append(spcontext.PageItemId);
						stringBuilder.Append(",recycleBinEnabled: ");
						stringBuilder.Append(spcontext.Site.WebApplication.RecycleBinEnabled ? "true" : "false");
						stringBuilder.Append(",enableMinorVersioning: ");
						stringBuilder.Append(spcontext.List.EnableMinorVersions ? "true" : "false");
						stringBuilder.Append(",enableModeration: ");
						stringBuilder.Append(spcontext.List.EnableModeration ? "true" : "false");
						stringBuilder.Append(",forceCheckout: ");
						stringBuilder.Append(spcontext.List.ForceCheckout ? "true" : "false");
						stringBuilder.Append(",rootFolderUrl: \"");
						stringBuilder.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(spcontext.List.RootFolderUrl));
						SPBasePermissions value = spcontext.ContextPageInfo.BasePermissions.Value;
						stringBuilder.Append("\",itemPermissions:");
						stringBuilder.Append(SPUtility.BasePermissionsToJson(value));
					}
				}
			}
			stringBuilder.Append("};\r\n    SP.Ribbon.WebPartComponent.registerWithPageManager(initInfo);\r\n    var wpcomp = SP.Ribbon.WebPartComponent.get_instance();\r\n    var hid;\r\n    hid = document.getElementById(\"_wpSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wpid = hid.value;\r\n        if (wpid.length > 0)\r\n        {\r\n            var zc = document.getElementById(wpid);\r\n            if (zc != null)\r\n                wpcomp.selectWebPart(zc, false);\r\n        }\r\n    }\r\n    hid = document.getElementById(\"_wzSelected\");\r\n    if (hid != null)\r\n    {\r\n        var wzid = hid.value;\r\n        if (wzid.length > 0)\r\n        {\r\n            wpcomp.selectWebPartZone(null, wzid);\r\n        }\r\n    }\r\n};\r\nfunction __RegisterWebPartPageCUI() {\r\nExecuteOrDelayUntilScriptLoaded(_RegisterWebPartPageCUI, \"sp.ribbon.js\");}\r\n_spBodyOnLoadFunctionNames.push(\"__RegisterWebPartPageCUI\");");
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(WebPartPage), "wpcompInit", stringBuilder.ToString());
		}

		// Token: 0x0601D3D9 RID: 119769 RVA: 0x00A00688 File Offset: 0x009FE888
		private bool RegisterRibbonTabs_SetWebPartContextualInfo(WebPartCollection pageWebParts)
		{
			if (pageWebParts == null)
			{
				return false;
			}
			bool flag = false;
			int num = 0;
			WebPartContextualInfo webPartContextualInfo = null;
			bool flag2 = false;
			foreach (object obj in pageWebParts)
			{
				WebPart webPart = (WebPart)obj;
				if (webPart != null)
				{
					WebPartContextualInfo webPartContextualInfo2 = null;
					IWebPartPageComponentProvider webPartPageComponentProvider = webPart as IWebPartPageComponentProvider;
					if (webPartPageComponentProvider != null)
					{
						webPartContextualInfo2 = webPartPageComponentProvider.WebPartContextualInfo;
						if (webPartContextualInfo2 != null)
						{
							num++;
							webPartContextualInfo = webPartContextualInfo2;
						}
					}
					this.WebPartContextualInfos[webPart] = new SPWebPartManager.WebPartContextualInfoEx
					{
						WebPartContextualInfo = webPartContextualInfo2
					};
					XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
					SPList splist = ((xsltListViewWebPart != null) ? xsltListViewWebPart.SPList : null);
					if (this.Web.WebTemplateId == 9 && xsltListViewWebPart != null)
					{
						SPView view = xsltListViewWebPart.view;
						if (splist != null && view != null && SPUtility.IsBlogFreeFormListViews(splist, view))
						{
							if (splist.BaseTemplate == SPListTemplateType.Posts)
							{
								WebPartContextualInfo webPartContextualInfo3 = this.WebPartContextualInfos[webPart].WebPartContextualInfo;
								if (webPartContextualInfo3 != null)
								{
									webPartContextualInfo3.ConvertableToNormalTab = true;
									flag2 = true;
									webPartContextualInfo3.InitPageComponentScript = null;
								}
							}
							else
							{
								this.WebPartContextualInfos[webPart] = new SPWebPartManager.WebPartContextualInfoEx
								{
									WebPartContextualInfo = null
								};
							}
						}
					}
					else if (this.Web.WebTemplateId == 21 && splist != null && splist.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
					{
						flag = true;
					}
				}
			}
			bool flag3 = flag2 || (num == 1 && webPartContextualInfo.ConvertableToNormalTab);
			return (pageWebParts.Count == 1 && SPContext.IsListViewOrListFormPageApproximately) || flag || flag3;
		}

		// Token: 0x0601D3DA RID: 119770 RVA: 0x00A00848 File Offset: 0x009FEA48
		private string RegisterRibbonTabs_RegisterClientScript(WebPartCollection pageWebParts, SPRibbon ribbon)
		{
			if (pageWebParts == null || ribbon == null)
			{
				return string.Empty;
			}
			string text = string.Empty;
			StringBuilder stringBuilder = new StringBuilder(pageWebParts.Count * 512);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "var {0} = new Object();", new object[] { "_spWebPartComponents" });
			bool flag = this.RegisterRibbonTabs_SetWebPartContextualInfo(pageWebParts);
			foreach (SPWebPartManager.WebPartContextualInfoEx webPartContextualInfoEx in this.WebPartContextualInfos.Values)
			{
				if (webPartContextualInfoEx != null && webPartContextualInfoEx.WebPartContextualInfo != null)
				{
					webPartContextualInfoEx.InitiallyVisible = flag;
				}
			}
			foreach (object obj in pageWebParts)
			{
				WebPart webPart = (WebPart)obj;
				if (webPart != null)
				{
					WebPartContextualInfo webPartContextualInfo = this.WebPartContextualInfos[webPart].WebPartContextualInfo;
					if (webPartContextualInfo != null)
					{
						flag = this.WebPartContextualInfos[webPart].InitiallyVisible;
						foreach (WebPartRibbonContextualGroup webPartRibbonContextualGroup in webPartContextualInfo.ContextualGroups)
						{
							if (flag && webPartRibbonContextualGroup != null)
							{
								ribbon.MakeContextualGroupInitiallyVisible(webPartRibbonContextualGroup.Id, webPartRibbonContextualGroup.VisibilityContext);
							}
						}
						string text2 = null;
						foreach (WebPartRibbonTab webPartRibbonTab in webPartContextualInfo.Tabs)
						{
							if (text2 == null)
							{
								text2 = webPartRibbonTab.Id;
							}
							ribbon.MakeTabAvailable(webPartRibbonTab.Id, webPartRibbonTab.VisibilityContext);
						}
						string text3 = string.Format(CultureInfo.InvariantCulture, "{0}[\"{1}\"]", new object[]
						{
							"_spWebPartComponents",
							SPWebPartManager.GetDomObjectID(webPart)
						});
						stringBuilder.Append(text3);
						stringBuilder.Append(" = new Object();");
						if (this.m_web.UIVersion >= 15 && SPContext.Current != null && !SPContext.Current.IsPopUI && !webPartContextualInfo.AllowFirstTabOverride)
						{
							ribbon.MakeTabAvailable("Ribbon.Read");
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"Ribbon.Read\";", new object[]
							{
								"_spWebPartComponents",
								SPWebPartManager.GetDomObjectID(webPart)
							});
						}
						else if (text2 != null)
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}[\"{1}\"].firstTabId = \"{2}\";", new object[]
							{
								"_spWebPartComponents",
								SPWebPartManager.GetDomObjectID(webPart),
								Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(text2)
							});
						}
						if (!string.IsNullOrEmpty(webPartContextualInfo.InitPageComponentScript))
						{
							stringBuilder.Append(text3);
							stringBuilder.Append(".initPageComponentScript = \"");
							stringBuilder.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.InitPageComponentScript));
							stringBuilder.Append("\";");
						}
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append("[");
						for (int i = 0; i < webPartContextualInfo.ContextualGroups.Count; i++)
						{
							if (i != 0)
							{
								stringBuilder2.Append(", ");
							}
							stringBuilder2.Append("\"");
							stringBuilder2.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.ContextualGroups[i].Command));
							stringBuilder2.Append("\"");
						}
						stringBuilder2.Append("]");
						stringBuilder.Append(text3);
						stringBuilder.Append(".contextualGroupCommands = ");
						stringBuilder.Append(stringBuilder2.ToString());
						stringBuilder.Append(";");
						bool flag2 = webPartContextualInfo.ContextualGroups.Count > 0 && !flag;
						stringBuilder.Append(text3);
						stringBuilder.Append(".hasNonPromotedContextualGroups = ");
						stringBuilder.Append(flag2 ? "true" : "false");
						stringBuilder.Append(";");
						stringBuilder.Append(text3);
						stringBuilder.Append(".isDefaultWebPart = ");
						stringBuilder.Append(flag ? "true" : "false");
						stringBuilder.Append(";");
						if (!string.IsNullOrEmpty(webPartContextualInfo.PageComponentId))
						{
							stringBuilder.Append(text3);
							stringBuilder.Append(".pageComponentId = \"");
							stringBuilder.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.PageComponentId));
							stringBuilder.Append("\";");
						}
						if (!string.IsNullOrEmpty(webPartContextualInfo.StorageId))
						{
							stringBuilder.Append(text3);
							stringBuilder.Append(".storageId=\"");
							stringBuilder.Append(Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(webPartContextualInfo.StorageId));
							stringBuilder.Append("\";");
						}
						if (flag && string.IsNullOrEmpty(text))
						{
							text = "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(webPart);
						}
					}
				}
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPWebPartManager), "_spWebPartComponents", stringBuilder.ToString());
			return text;
		}

		// Token: 0x0601D3DB RID: 119771 RVA: 0x00A00D8C File Offset: 0x009FEF8C
		private void AddPageModeIndicatorStatusIfNecessary()
		{
			if (this.InDesignMode && SPPageStateControl.GetCurrent(this.Page) == null && base.Personalization.Scope == PersonalizationScope.User)
			{
				string @string = SPResource.GetString("PageInPersonalMode", new object[0]);
				string text = "var statusId = addStatus('', '" + Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(@string) + "', false); setStatusPriColor(statusId, 'yellow');";
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(WebPartPage), "PageModeIndicator", text);
			}
		}

		// Token: 0x0601D3DC RID: 119772 RVA: 0x00A00DFD File Offset: 0x009FEFFD
		internal WebPartZone FindWikiWebPartZone()
		{
			return base.Zones["wpz"] as WebPartZone;
		}

		// Token: 0x0601D3DD RID: 119773 RVA: 0x00A00E14 File Offset: 0x009FF014
		internal bool IsWikiWebpartZone(WebPartZoneBase zone)
		{
			bool flag = false;
			if (zone != null && "wpz" == zone.ID)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601D3DE RID: 119774 RVA: 0x00A00E3C File Offset: 0x009FF03C
		private void ExecuteAsyncWebPartTasks()
		{
			if (this.Page != null)
			{
				foreach (object obj in this.SupersetWebParts)
				{
					WebPart webPart = obj as WebPart;
					if (webPart != null)
					{
						webPart.WaitForWebPartLoad();
					}
				}
			}
		}

		// Token: 0x0601D3DF RID: 119775 RVA: 0x00A00EA4 File Offset: 0x009FF0A4
		internal void ActivateV2ConnectionsAndSharePointDataFetch()
		{
			if (!Utility.CheckForCustomToolpane(this.Page) && !this.ActivateV2Connections() && this.BeginWebPartDataFetch())
			{
				if (this._dataProvider != null)
				{
					this._dataProvider.Execute();
				}
				this.ExecuteAsyncWebPartTasks();
			}
		}

		// Token: 0x0601D3E0 RID: 119776 RVA: 0x00A00EDC File Offset: 0x009FF0DC
		private SPWebPartCollectionInitialState CheckForResetPersonalization(SPRequestModuleData moduleData, SPWebPartCollectionInitialState initialState)
		{
			if ((this.RestorePageDefaults || this.RestorePartDefaults) && this.IsContextCurrentValid && SPUtility.StsCompareStrings(HttpContext.Current.Request.RequestType, "POST"))
			{
				bool flag = false;
				SPWeb web = initialState.Web;
				WebPartResultSet webPartResultSet = null;
				if (initialState.DataOrigin == WebPartDataOrigin.FromDataBase)
				{
					webPartResultSet = new WebPartResultSet(initialState.ResultSet, initialState.Count);
				}
				if (web != null && webPartResultSet != null)
				{
					if (this.RestorePageDefaults)
					{
						bool flag2 = false;
						webPartResultSet.Index = 0;
						while (webPartResultSet.Index < webPartResultSet.Count)
						{
							if (WebPartType.Shared != webPartResultSet.WebPartType)
							{
								flag2 = true;
								break;
							}
							webPartResultSet.Index++;
						}
						if (flag2)
						{
							web.Request.DeleteWebPartPagePersonalization(web.Url, false);
							flag = true;
						}
					}
					else if (this.RestorePartDefaults)
					{
						string restorePartDefaultsPartID = this.RestorePartDefaultsPartID;
						Guid guid = new Guid(restorePartDefaultsPartID);
						webPartResultSet.Index = 0;
						while (webPartResultSet.Index < webPartResultSet.Count)
						{
							if (WebPartType.Shared != webPartResultSet.WebPartType && webPartResultSet.StorageKey == guid)
							{
								web.Request.DeleteWebPartPersonalization(web.Url, false, webPartResultSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture));
								flag = true;
								break;
							}
							webPartResultSet.Index++;
						}
					}
				}
				if (flag)
				{
					SPWeb spweb = web.Site.OpenWeb();
					PageView pageView = SPWeb.PageViewFromUri(moduleData.SiteUrl, HttpContext.Current);
					long num;
					initialState = spweb.GetWebPartManagerInternalInitialState(SPAlternateUrl.ContextUri, 0, pageView, true, false, out num);
				}
			}
			return initialState;
		}

		// Token: 0x1700972E RID: 38702
		// (get) Token: 0x0601D3E1 RID: 119777 RVA: 0x00A01078 File Offset: 0x009FF278
		internal Guid OldSelectedStorageKey
		{
			get
			{
				if (this._oldSelectedStorageKey == null)
				{
					this._oldSelectedStorageKey = new Guid?(SPRequestParameterUtility.TryGetValue<Guid?>(HttpContext.Current.Request, "MSOSPWebPartManager_OldSelectedStorageKeyName", SPRequestParameterSource.Form) ?? Guid.Empty);
				}
				return this._oldSelectedStorageKey.Value;
			}
		}

		// Token: 0x1700972F RID: 38703
		// (get) Token: 0x0601D3E2 RID: 119778 RVA: 0x00A010D8 File Offset: 0x009FF2D8
		internal bool StartWebPartEditingHiddenFieldValue
		{
			get
			{
				if (this._startWebPartEditingHiddenFieldValue == null)
				{
					this._startWebPartEditingHiddenFieldValue = new bool?(SPRequestParameterUtility.TryGetValue<bool?>(HttpContext.Current.Request, "MSOSPWebPartManager_StartWebPartEditingName", SPRequestParameterSource.Form) ?? false);
				}
				return this._startWebPartEditingHiddenFieldValue.Value;
			}
		}

		// Token: 0x17009730 RID: 38704
		// (get) Token: 0x0601D3E3 RID: 119779 RVA: 0x00A01134 File Offset: 0x009FF334
		internal bool EndWebPartEditingHiddenFieldValue
		{
			get
			{
				if (this._endWebPartEditingHiddenFieldValue == null)
				{
					this._endWebPartEditingHiddenFieldValue = new bool?(SPRequestParameterUtility.TryGetValue<bool?>(HttpContext.Current.Request, "MSOSPWebPartManager_EndWebPartEditing", SPRequestParameterSource.Form) ?? false);
				}
				return this._endWebPartEditingHiddenFieldValue.Value;
			}
		}

		// Token: 0x17009731 RID: 38705
		// (get) Token: 0x0601D3E4 RID: 119780 RVA: 0x00A01190 File Offset: 0x009FF390
		internal bool ExitingDesignModeHiddenFieldValue
		{
			get
			{
				if (this._exitingDesignModeHiddenFieldValue == null)
				{
					this._exitingDesignModeHiddenFieldValue = new bool?(SPRequestParameterUtility.TryGetValue<bool?>(HttpContext.Current.Request, "MSOSPWebPartManager_ExitingDesignMode", SPRequestParameterSource.Form) ?? false);
				}
				return this._exitingDesignModeHiddenFieldValue.Value;
			}
		}

		// Token: 0x0601D3E5 RID: 119781 RVA: 0x00A011EC File Offset: 0x009FF3EC
		internal bool HasSelectedPartChanged()
		{
			bool flag = false;
			WebPart selectedAspWebPart = this.toolPane.SelectedAspWebPart;
			if (selectedAspWebPart != null)
			{
				if (this.toolPane.InCustomToolPane)
				{
					flag = !this.Page.IsPostBack;
				}
				else
				{
					flag = WSSProps.GetStorageKey(selectedAspWebPart, this.AttachedProperties) != this.OldSelectedStorageKey;
				}
			}
			return flag;
		}

		// Token: 0x0601D3E6 RID: 119782 RVA: 0x00A01247 File Offset: 0x009FF447
		internal void RegisterToolPane(ToolPane toolPane)
		{
			if (this.toolPane != null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ToolPaneAlreadyRegistered"));
			}
			this.toolPane = toolPane;
		}

		// Token: 0x0601D3E7 RID: 119783 RVA: 0x00A01268 File Offset: 0x009FF468
		private void SetDisplayMode()
		{
			if (this.m_pageDisplayMode != null)
			{
				this.DisplayMode = this.m_pageDisplayMode;
				return;
			}
			this.DisplayMode = this.GetDisplayMode();
		}

		// Token: 0x0601D3E8 RID: 119784 RVA: 0x00A0128C File Offset: 0x009FF48C
		internal void ShowToolPaneIfNecessary()
		{
			if (this.toolPane == null)
			{
				if ((this.OldDisplayMode == WebPartManager.EditDisplayMode || this.OldDisplayMode == SPWebPartManager.ExtensibleViewDisplayMode) && this.EndWebPartEditingHiddenFieldValue)
				{
					WebPart oldSelectedWebPart = this.OldSelectedWebPart;
					if (oldSelectedWebPart != null)
					{
						base.SetSelectedWebPart(oldSelectedWebPart);
						this.EndWebPartEditing();
						base.SetSelectedWebPart(null);
					}
				}
				if (this.Page.Form != null)
				{
					ToolPane.RegisterScriptAndFormFields(this, this.Page.Form);
				}
				return;
			}
			this.toolPane._safeToAddRemoveToolParts = false;
			if ((this.DisplayMode == WebPartManager.EditDisplayMode || this.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode) && (!this.ForWebPartRender || this.toolPane.SelectedAspWebPart != null))
			{
				WebPart selectedAspWebPart = this.toolPane.SelectedAspWebPart;
				if (selectedAspWebPart == null)
				{
					this.toolPane.SetErrorIfSelectedPartNull(selectedAspWebPart);
				}
				else if (this.StartWebPartEditingHiddenFieldValue || this.HasSelectedPartChanged())
				{
					this.BeginWebPartEditing(selectedAspWebPart);
				}
				else
				{
					base.SetSelectedWebPart(selectedAspWebPart);
					this.toolPane.CreateChildControlsInternal();
				}
			}
			else
			{
				this.toolPane.CreateChildControlsInternal();
			}
			this.toolPane.SetErrorDisplayModeIfRequired();
		}

		// Token: 0x17009732 RID: 38706
		// (get) Token: 0x0601D3E9 RID: 119785 RVA: 0x00A0139C File Offset: 0x009FF59C
		private WebPart OldSelectedWebPart
		{
			get
			{
				WebPart webPart = null;
				if (!Utility.CheckForCustomToolpane(this.Page))
				{
					if (this.ForWebPartRender)
					{
						if (base.WebParts.Count > 0)
						{
							webPart = base.WebParts[0];
						}
					}
					else
					{
						Guid oldSelectedStorageKey = this.OldSelectedStorageKey;
						webPart = this.FindWebPartByStorageKey(this.OldSelectedStorageKey.ToString("B"));
					}
				}
				return webPart;
			}
		}

		// Token: 0x0601D3EA RID: 119786 RVA: 0x00A013FF File Offset: 0x009FF5FF
		protected override void LoadControlState(object savedState)
		{
		}

		// Token: 0x0601D3EB RID: 119787 RVA: 0x00A01401 File Offset: 0x009FF601
		protected override object SaveControlState()
		{
			return null;
		}

		// Token: 0x0601D3EC RID: 119788 RVA: 0x00A01404 File Offset: 0x009FF604
		private void RegisterCore(ArrayList al, Control control)
		{
			if (al == null && !(control is ToolPane) && !base.WebParts.Contains((WebPart)control))
			{
				al = this.SPWebParts.AsArrayList;
			}
			if (al != null && !(control is ToolPane) && !al.Contains(control))
			{
				al.Add(control);
			}
		}

		// Token: 0x0601D3ED RID: 119789 RVA: 0x00A01458 File Offset: 0x009FF658
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		internal void Register(WebPart webPart)
		{
			this.RegisterCore(null, webPart);
			if (!string.IsNullOrEmpty(webPart.ID) && !this.IsWebPartOnPage(webPart))
			{
				if (this.m_outsideZoneWebPartsHash == null)
				{
					this.m_outsideZoneWebPartsHash = new HybridDictionary();
				}
				if (this.m_outsideZoneWebPartsHash[webPart.ID] == null)
				{
					this.m_outsideZoneWebPartsHash.Add(webPart.ID, webPart);
				}
			}
		}

		// Token: 0x0601D3EE RID: 119790 RVA: 0x00A014BB File Offset: 0x009FF6BB
		internal void Register(WebPartZone webPartZone)
		{
			if (HttpContext.Current != null && this._pageInitComplete)
			{
				throw new ApplicationException(WebPartPageResource.GetString("NoDynamicZones"));
			}
			this.RegisterCore(this.WebPartZones, webPartZone);
		}

		// Token: 0x0601D3EF RID: 119791 RVA: 0x00A014EC File Offset: 0x009FF6EC
		private void ApplyChangeList(string changeString)
		{
			bool flag = false;
			bool flag2 = false;
			string[] array = changeString.Split(new char[] { ',' });
			if (array.Length < 3)
			{
				return;
			}
			Guid guid = new Guid(array[0]);
			WebPart webPart;
			try
			{
				webPart = this[guid];
			}
			catch (ArgumentOutOfRangeException)
			{
				for (int i = 2; i < array.Length; i += 2)
				{
					if (array[i - 1] == "isIncluded" && array[i] == "False")
					{
						return;
					}
				}
				throw;
			}
			if (!this.RestorePartDefaults || !(WSSProps.GetStorageKeyAsString(webPart, this.AttachedProperties) == this.RestorePartDefaultsPartID))
			{
				bool flag3 = webPart is ErrorWebPart;
				SPLayoutProperties splayoutProperties = new SPLayoutProperties(this, webPart);
				int j = 1;
				while (j < array.Length - 1)
				{
					string text = array[j++];
					string text2 = array[j++];
					if (flag3)
					{
						if (!("isIncluded" == text))
						{
							continue;
						}
					}
					try
					{
						SPWebPartManager.UpdateLayoutProperty(splayoutProperties, text, text2);
						if (splayoutProperties.IsDirty)
						{
							flag2 = true;
						}
						else
						{
							flag = true;
						}
					}
					catch
					{
						this.ErrorMessage = WebPartPageResource.GetString("LayoutSaveFailed");
					}
				}
				if (!flag)
				{
					if (!flag2 || WebPartType.Shared != SPWebPartManager.GetSPWebPartType(webPart) || this.Scope != PersonalizationScope.User)
					{
						goto IL_016C;
					}
				}
				try
				{
					this.WPSavePropertiesInternal(splayoutProperties);
					return;
				}
				catch (PropertySizeLimitException ex)
				{
					this.ErrorMessage = WebPartPageResource.GetString("SaveChangesError", new object[] { ex.Message });
					return;
				}
				catch
				{
					this.ErrorMessage = WebPartPageResource.GetString("LayoutSaveFailed");
					return;
				}
				IL_016C:
				if (flag2)
				{
					this.WPSaveSomeChanges(splayoutProperties);
				}
				return;
			}
		}

		// Token: 0x0601D3F0 RID: 119792 RVA: 0x00A016A4 File Offset: 0x009FF8A4
		internal void WPSavePropertiesInternal(SPLayoutProperties layoutProperties)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = layoutProperties.WebPart as WebPart;
			if (webPart != null)
			{
				webPart.SavePropertiesInternal(layoutProperties);
				return;
			}
			this.SaveChanges(layoutProperties, false, false);
		}

		// Token: 0x0601D3F1 RID: 119793 RVA: 0x00A016DC File Offset: 0x009FF8DC
		internal void WPSaveSomeChanges(SPLayoutProperties layoutProperties)
		{
			WebPart webPart = layoutProperties.WebPart as WebPart;
			if (webPart != null)
			{
				webPart.SaveSomeChanges(layoutProperties);
				return;
			}
			this.SaveSomeChanges(layoutProperties);
		}

		// Token: 0x0601D3F2 RID: 119794 RVA: 0x00A01708 File Offset: 0x009FF908
		internal void WPSaveIsIncludedToStore(SPLayoutProperties layoutProperties)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = layoutProperties.WebPart as WebPart;
			if (webPart != null)
			{
				webPart.SaveIsIncludedToStore(layoutProperties);
				return;
			}
			this.SaveSomeChanges(layoutProperties);
		}

		// Token: 0x0601D3F3 RID: 119795 RVA: 0x00A0173C File Offset: 0x009FF93C
		internal static void UpdateLayoutProperty(SPLayoutProperties layoutProperties, string propertyName, string newValue)
		{
			if (propertyName != null)
			{
				if (propertyName == "isIncluded")
				{
					layoutProperties.SetIsClosed(!Convert.ToBoolean(newValue, CultureInfo.InvariantCulture), true);
					return;
				}
				if (propertyName == "Zone")
				{
					layoutProperties.SetZoneID(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlDecode(newValue), true);
					return;
				}
				if (propertyName == "ZoneIndex")
				{
					int num = Convert.ToInt32(newValue, CultureInfo.InvariantCulture);
					layoutProperties.ZoneIndex = ((num >= 0) ? num : 0);
					return;
				}
				if (!(propertyName == "chromeState"))
				{
					return;
				}
				layoutProperties.ChromeState = (PartChromeState)Convert.ToInt32(newValue, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x0601D3F4 RID: 119796 RVA: 0x00A017D8 File Offset: 0x009FF9D8
		protected override WebPartDisplayModeCollection CreateDisplayModes()
		{
			WebPartDisplayModeCollection webPartDisplayModeCollection = base.CreateDisplayModes();
			webPartDisplayModeCollection.Add(SPWebPartManager.GallerySearchDisplayMode);
			webPartDisplayModeCollection.Add(SPWebPartManager.ImportDisplayMode);
			webPartDisplayModeCollection.Add(SPWebPartManager.NavigationDisplayMode);
			webPartDisplayModeCollection.Add(SPWebPartManager.DownLevelWebPartMenuDisplayMode);
			webPartDisplayModeCollection.Add(SPWebPartManager.ToolPaneErrorDisplayMode);
			webPartDisplayModeCollection.Add(SPWebPartManager.ExtensibleViewDisplayMode);
			return webPartDisplayModeCollection;
		}

		// Token: 0x0601D3F5 RID: 119797 RVA: 0x00A01838 File Offset: 0x009FFA38
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public void SaveChanges(Guid storageKey)
		{
			WebPart webPart = this.ThrowIfInvalidStorageKey(storageKey);
			SPLayoutProperties splayoutProperties = new SPLayoutProperties(this, webPart);
			this.SaveChangesInternal(splayoutProperties, false, false);
		}

		// Token: 0x0601D3F6 RID: 119798 RVA: 0x00A01860 File Offset: 0x009FFA60
		internal void SaveChanges(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = layoutProperties.WebPart;
			WebPart webPart2 = this.ThrowIfInvalidStorageKey(WSSProps.GetStorageKey(webPart, this.AttachedProperties));
			if (this.m_spWebParts != null && webPart2 != webPart)
			{
				if (!webPart2.IsClosed)
				{
					this.SPWebParts.BasicRemove(webPart2);
				}
				else
				{
					this.SPWebParts.NotIncludedWebParts.Remove(webPart2);
				}
				if (layoutProperties.IsClosed)
				{
					this.SPWebParts.NotIncludedWebParts.Add(webPart);
				}
				else
				{
					this.SPWebParts.BasicAdd(webPart);
				}
			}
			this.SaveChangesInternal(layoutProperties, skipRightsCheck, skipSafeAgainstScriptCheck);
		}

		// Token: 0x0601D3F7 RID: 119799 RVA: 0x00A018F4 File Offset: 0x009FFAF4
		internal void SaveChangesInternal(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			this.ProcessZoneId(layoutProperties.WebPart, false);
			if (Utility.IsHttpGetRequest())
			{
				try
				{
					this.SaveChangesOnGet(layoutProperties, skipRightsCheck, skipSafeAgainstScriptCheck);
					return;
				}
				catch (Exception ex)
				{
					string text = string.Empty;
					string text2 = string.Empty;
					if (null != this.FullUrl)
					{
						text = this.FullUrl.ToString();
					}
					WebPart webPart = layoutProperties.WebPart;
					if (webPart != null)
					{
						text2 = webPart.GetType().AssemblyQualifiedName;
					}
					string stringTemp = WebPartPageResource.GetStringTemp("FailedToSavePropertiesOnGetEventMsg", text, text2, ex.Message);
					ULSEvent.eventULS7047.Send(stringTemp);
					throw;
				}
			}
			this.SaveChangesCore(layoutProperties, false, false, skipRightsCheck, skipSafeAgainstScriptCheck);
		}

		// Token: 0x0601D3F8 RID: 119800 RVA: 0x00A019A4 File Offset: 0x009FFBA4
		internal bool IsAllowedToScript(WebPart webPart)
		{
			return SPWebPartManager.CanUserScript(this.Web) || webPart == null || this.IsSafeAgainstScript(webPart);
		}

		// Token: 0x0601D3F9 RID: 119801 RVA: 0x00A019C2 File Offset: 0x009FFBC2
		internal static bool CanUserScript(SPWeb web)
		{
			return web.AllowContributorsToEditScriptableParts || web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
		}

		// Token: 0x0601D3FA RID: 119802 RVA: 0x00A019E0 File Offset: 0x009FFBE0
		internal bool IsSafeAgainstScript(WebPart webPart)
		{
			bool? flag = null;
			string text;
			if (this.Web.SafeControls.SafeAgainstScript(webPart.GetType(), out text))
			{
				bool? safeAgainstScriptAttachedProperty;
				flag = (safeAgainstScriptAttachedProperty = this.GetSafeAgainstScriptAttachedProperty(webPart));
				if (safeAgainstScriptAttachedProperty == null || flag.Value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601D3FB RID: 119803 RVA: 0x00A01A2E File Offset: 0x009FFC2E
		[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
		private void SaveChangesOnGet(SPLayoutProperties layoutProperties, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			this.SaveChangesCore(layoutProperties, true, false, skipRightsCheck, skipSafeAgainstScriptCheck);
		}

		// Token: 0x0601D3FC RID: 119804 RVA: 0x00A01A44 File Offset: 0x009FFC44
		private void SaveChangesCore(SPLayoutProperties layoutProperties, bool httpGet, bool saveCompressed, bool skipRightsCheck, bool skipSafeAgainstScriptCheck)
		{
			WebPartTypeInfo webPartTypeInfo = null;
			byte[] array = null;
			byte[] array2 = null;
			string[] array3 = null;
			this.SaveChangesCore(layoutProperties, httpGet, saveCompressed, skipRightsCheck, skipSafeAgainstScriptCheck, out webPartTypeInfo, ref array, ref array2, ref array3);
		}

		// Token: 0x0601D3FD RID: 119805 RVA: 0x00A01A70 File Offset: 0x009FFC70
		private void SaveChangesCore(SPLayoutProperties layoutProperties, bool httpGet, bool saveCompressed, bool skipRightsCheck, bool skipSafeAgainstScriptCheck, out WebPartTypeInfo newTypeId, ref byte[] newAllUsersProperties, ref byte[] newPerUserProperties, ref string[] newLinks)
		{
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = layoutProperties.WebPart;
			if (!skipSafeAgainstScriptCheck && !SPWebPartManager.CanUserScript(this.Web))
			{
				this.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
			}
			newTypeId = null;
			IntPtr intPtr = IntPtr.Zero;
			string text = null;
			string text2 = null;
			bool flag;
			if (saveCompressed)
			{
				flag = true;
				if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
				{
					intPtr = ((WebPartMarkupDataSet)this.m_webPartDataSet).pWebPartUpdater;
				}
			}
			else
			{
				flag = this.CustomizationMode;
			}
			bool flag2 = saveCompressed || this.CustomizationMode || (this.PersonalizationMode && SPWebPartManager.GetSPWebPartType(webPart) == WebPartType.OnlyForMe);
			SerializationMode serializationMode = (flag2 ? SerializationMode.UserAndShared : SerializationMode.UserOnly);
			ErrorWebPart errorWebPart = webPart as ErrorWebPart;
			if (errorWebPart != null)
			{
				if (!saveCompressed || this.m_webPartDataSet.DataOrigin != WebPartDataOrigin.FromMarkup)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("AttemptToSaveAnErrorWebPartDuringBrowse"));
				}
				text2 = errorWebPart.GetTextForSourceColumn();
			}
			else
			{
				try
				{
					BinaryWebPartSerializer binaryWebPartSerializer = BinaryWebPartSerializer.CreateBinaryWebPartSerializer(this, webPart);
					IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = binaryWebPartSerializer.Serialize(serializationMode, BinaryWebPartSerializerFlag.PropertyMaskAll, new SPSerializationBinder(this));
					newLinks = (flag2 ? binaryWebPartDatabaseSerializedData.GetSharedDataLinks() : null);
					newAllUsersProperties = (flag2 ? binaryWebPartDatabaseSerializedData.GetSharedData() : null);
					newPerUserProperties = binaryWebPartDatabaseSerializedData.GetUserData();
					text = BinaryWebPartSerializer.GetWebPartControlIdToSerialize(webPart, this);
				}
				catch (Exception ex)
				{
					if (saveCompressed && this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
					{
						WebPartMarkupDataSet webPartMarkupDataSet = this.m_webPartDataSet as WebPartMarkupDataSet;
						Exception ex2;
						string errorMessageFromException = SPUtility.GetErrorMessageFromException(ex, false, WebPartPageResource.GetString("GenericErrorText"), out ex2);
						using (StringReader stringReader = new StringReader(this.m_webPartDataSet.Source))
						{
							SourceContent contentFromSource = SourceContent.GetContentFromSource(stringReader);
							webPart = new ErrorWebPart(this, webPart.GetType(), ex, !layoutProperties.IsClosed, errorMessageFromException, contentFromSource, webPartMarkupDataSet.AllRegisterDirectives)
							{
								ID = webPart.ID
							};
							text2 = ((ErrorWebPart)webPart).GetTextForSourceColumn();
							layoutProperties = new SPLayoutProperties(this, webPart);
							goto IL_01DE;
						}
						goto IL_01DC;
						IL_01DE:
						goto IL_01E0;
					}
					IL_01DC:
					throw;
				}
			}
			IL_01E0:
			WebPartTypeInfo webPartTypeInfo;
			if (webPart is WebPart && ((WebPart)webPart).NewWebPartTypeId != Guid.Empty)
			{
				webPartTypeInfo = WebPartTypeInfo.GetWellKnownWebPartTypeInfo(((WebPart)webPart).NewWebPartTypeId);
			}
			else
			{
				webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
			}
			string text3 = SPBuiltInContentTypeId.System.ToString();
			if (webPart is DataFormWebPart)
			{
				DataFormWebPart dataFormWebPart = webPart as DataFormWebPart;
				if (!string.IsNullOrEmpty(dataFormWebPart.ViewContentTypeId))
				{
					try
					{
						SPContentTypeId spcontentTypeId = new SPContentTypeId(dataFormWebPart.ViewContentTypeId);
						text3 = spcontentTypeId.ToString();
						goto IL_02ED;
					}
					catch (ArgumentException)
					{
						goto IL_02ED;
					}
				}
				XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
				if (xsltListViewWebPart != null && xsltListViewWebPart.View != null)
				{
					SPContentTypeId contentTypeId = xsltListViewWebPart.View.ContentTypeId;
					text3 = xsltListViewWebPart.View.ContentTypeId.ToString();
				}
			}
			else if (webPart is ListViewWebPart)
			{
				ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
				if (listViewWebPart.ViewContentTypeId != null)
				{
					try
					{
						SPContentTypeId spcontentTypeId2 = new SPContentTypeId(listViewWebPart.ViewContentTypeId);
						text3 = spcontentTypeId2.ToString();
					}
					catch (ArgumentException)
					{
					}
				}
			}
			IL_02ED:
			newTypeId = webPartTypeInfo;
			layoutProperties.Commit();
			if (!this.ForWebPartRender)
			{
				try
				{
					string text4 = null;
					int num = -1;
					int num2 = -1;
					int num3 = -1;
					IListWebPart listWebPart = webPart as IListWebPart;
					WebPartMarkupDataSet webPartMarkupDataSet2 = this.m_webPartDataSet as WebPartMarkupDataSet;
					if (webPartMarkupDataSet2 != null && !string.IsNullOrEmpty(webPartMarkupDataSet2.ListName))
					{
						text4 = webPartMarkupDataSet2.ListName.ToUpper(CultureInfo.InvariantCulture);
						num = webPartMarkupDataSet2.Flags;
						num2 = webPartMarkupDataSet2.Type;
						num3 = webPartMarkupDataSet2.BaseViewId;
						ULS.SendTraceTag(842490997U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add or update a webpart from markup.");
					}
					else if (listWebPart != null && Guid.Empty != listWebPart.ListId)
					{
						text4 = listWebPart.ListId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
						num = (int)listWebPart.ViewFlags;
						num2 = (int)listWebPart.PageType;
						num3 = listWebPart.ViewId;
						ULS.SendTraceTag(842490998U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add or update an IListWebPart.");
					}
					ULS.SendTraceTag(842490999U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add or update webpart id {0}, list {1}, flags {2}, type {3}, base view id {4}.", new object[]
					{
						saveCompressed ? this.m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) : WSSProps.GetStorageKeyAsString(webPart, this.AttachedProperties).ToUpper(CultureInfo.InvariantCulture),
						string.IsNullOrEmpty(text4) ? "<not specified>" : text4,
						num,
						num2,
						num3
					});
					if (text3 == SPBuiltInContentTypeId.System.ToString() && num3 == 3)
					{
						XsltListViewWebPart xsltListViewWebPart2 = webPart as XsltListViewWebPart;
						if (xsltListViewWebPart2 != null)
						{
							SPList splist = xsltListViewWebPart2.SPList;
							if (splist != null && splist.BaseTemplate == SPListTemplateType.DiscussionBoard)
							{
								text3 = SPBuiltInContentTypeId.RootOfList.ToString();
							}
						}
					}
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							this.Web.Request.UpdateWebPart(this.Web.Url, flag, saveCompressed || skipRightsCheck, saveCompressed ? this.m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) : WSSProps.GetStorageKeyAsString(webPart, this.AttachedProperties).ToUpper(CultureInfo.InvariantCulture), this.FullUrl.ToString(), webPartTypeInfo.TpWebPartTypeId, webPartTypeInfo.TpAssembly, webPartTypeInfo.TpClass, webPartTypeInfo.TpSolutionId, webPartTypeInfo.TpSolutionWebId, !webPart.IsClosed, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState), saveCompressed ? this.m_webPartDataSet.ZoneId : layoutProperties.PersistedZoneID, Convert.ToInt32(webPart.ZoneIndex), text3, text2, ref newAllUsersProperties, ref newPerUserProperties, text, ref newLinks, httpGet, intPtr, text4, num, num2, num3);
						}
						catch
						{
							throw;
						}
					}
					this.OnPostWebPartSave(webPart);
				}
				catch (FileLoadException ex3)
				{
					throw new WebPartPageUserException(ex3.Message);
				}
				catch (FileNotFoundException)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFound"));
				}
				catch (SPException ex4)
				{
					throw new WebPartPageUserException(ex4.Message);
				}
				catch
				{
					if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
					{
						throw;
					}
				}
			}
			if (this.Scope == PersonalizationScope.User && SPWebPartManager.GetSPWebPartType(webPart) == WebPartType.Shared)
			{
				this.m_personalizationCount++;
			}
			if (!flag2)
			{
				this.SetSPWebPartType(webPart, WebPartType.Personalized);
				return;
			}
			if (webPart is WebPart)
			{
				((WebPart)webPart).Version = ((WebPart)webPart).Version + 1;
			}
		}

		// Token: 0x0601D3FE RID: 119806 RVA: 0x00A021DC File Offset: 0x00A003DC
		internal void SaveSomeChanges(SPLayoutProperties layoutProperties)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (layoutProperties == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = layoutProperties.WebPart;
			this.ThrowIfInvalidStorageKey(WSSProps.GetStorageKey(webPart, this.AttachedProperties));
			this.ProcessZoneId(webPart, false);
			try
			{
				flag = Utility.IsHttpGetRequest();
				if (flag)
				{
					flag2 = this.Web.AllowUnsafeUpdates;
					flag3 = this.Web.IgnoreCheckOutLock;
					this.Web.AllowUnsafeUpdates = true;
					this.Web.IgnoreCheckOutLock = true;
				}
				layoutProperties.Commit();
				this.OnPreWebPartSave(webPart);
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						this.Web.Request.UpdateWebPartIsIncluded(this.Web.Url, PersonalizationScope.Shared == this.Scope, WSSProps.GetStorageKeyAsString(webPart, this.AttachedProperties).ToUpper(CultureInfo.InvariantCulture), !webPart.IsClosed, layoutProperties.PersistedZoneID, webPart.ZoneIndex, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState));
					}
					catch
					{
						throw;
					}
				}
				this.OnPostWebPartSave(webPart);
			}
			catch (FileLoadException ex)
			{
				throw new WebPartPageUserException(ex.Message);
			}
			catch (FileNotFoundException)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFound"));
			}
			catch (SPException ex2)
			{
				throw new WebPartPageUserException(ex2.Message);
			}
			finally
			{
				if (flag)
				{
					this.Web.AllowUnsafeUpdates = flag2;
					this.Web.IgnoreCheckOutLock = flag3;
				}
			}
		}

		// Token: 0x0601D3FF RID: 119807 RVA: 0x00A02378 File Offset: 0x00A00578
		internal void ThrowIfNotOnPage(WebPart webPart)
		{
			if (!this.IsWebPartOnPage(webPart))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotInCollection"));
			}
		}

		// Token: 0x0601D400 RID: 119808 RVA: 0x00A02393 File Offset: 0x00A00593
		internal WebPart ThrowIfInvalidStorageKey(Guid storageKey)
		{
			return this.ThrowIfInvalidStorageKey(storageKey, SPBehaviorInternal.Version3);
		}

		// Token: 0x0601D401 RID: 119809 RVA: 0x00A023A0 File Offset: 0x00A005A0
		internal WebPart ThrowIfInvalidStorageKey(Guid storageKey, SPBehaviorInternal behavior)
		{
			if (this.m_uninitalizedClosedWebParts)
			{
				IEnumerable closedWebParts = this.ClosedWebParts;
			}
			if (behavior == SPBehaviorInternal.Version2)
			{
				foreach (object obj in base.WebParts)
				{
					WebPart webPart = (WebPart)obj;
					WebPart webPart2 = webPart as WebPart;
					if (webPart2 != null && webPart2.StorageKey.Equals(storageKey))
					{
						return webPart2;
					}
				}
				if (this.m_closedWebParts != null)
				{
					foreach (object obj2 in this.m_closedWebParts)
					{
						WebPart webPart3 = (WebPart)obj2;
						WebPart webPart4 = webPart3 as WebPart;
						if (webPart4 != null && webPart4.StorageKey.Equals(storageKey))
						{
							return webPart4;
						}
					}
				}
				if (this.m_spWebParts != null)
				{
					foreach (object obj3 in this.m_spWebParts)
					{
						WebPart webPart5 = (WebPart)obj3;
						WebPart webPart6 = webPart5 as WebPart;
						if (webPart6 != null && webPart6.StorageKey.Equals(storageKey))
						{
							return webPart6;
						}
					}
				}
				if (this.m_limitedWebPartManager == null)
				{
					goto IL_02F3;
				}
				using (IEnumerator enumerator4 = this.m_limitedWebPartManager.WebParts.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						object obj4 = enumerator4.Current;
						WebPart webPart7 = (WebPart)obj4;
						WebPart webPart8 = webPart7 as WebPart;
						if (webPart8 != null && webPart8.StorageKey.Equals(storageKey))
						{
							return webPart8;
						}
					}
					goto IL_02F3;
				}
			}
			foreach (object obj5 in base.WebParts)
			{
				WebPart webPart9 = (WebPart)obj5;
				if (WSSProps.GetStorageKey(webPart9, this.AttachedProperties).Equals(storageKey))
				{
					return webPart9;
				}
			}
			if (this.m_closedWebParts != null)
			{
				foreach (object obj6 in this.m_closedWebParts)
				{
					WebPart webPart10 = (WebPart)obj6;
					if (WSSProps.GetStorageKey(webPart10, this.AttachedProperties).Equals(storageKey))
					{
						return webPart10;
					}
				}
			}
			if (this.m_limitedWebPartManager != null)
			{
				foreach (object obj7 in this.m_limitedWebPartManager.WebParts)
				{
					WebPart webPart11 = (WebPart)obj7;
					if (WSSProps.GetStorageKey(webPart11, this.AttachedProperties).Equals(storageKey))
					{
						return webPart11;
					}
				}
			}
			IL_02F3:
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotInCollection"));
		}

		// Token: 0x0601D402 RID: 119810 RVA: 0x00A0270C File Offset: 0x00A0090C
		internal void ProcessZoneId(WebPart webPart, bool throwIfLocked)
		{
			if (this.GetZoneID(webPart) != null)
			{
				try
				{
					this.ThrowIfCantModifyZone(this.GetZoneID(webPart), throwIfLocked);
				}
				catch (ZoneMissingException)
				{
				}
			}
		}

		// Token: 0x0601D403 RID: 119811 RVA: 0x00A02748 File Offset: 0x00A00948
		internal bool IsWebPartOnPage(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			return this.m_registeredWebParts != null && this.m_registeredWebParts.Contains(webPart);
		}

		// Token: 0x0601D404 RID: 119812 RVA: 0x00A02770 File Offset: 0x00A00970
		internal void RegisterWebPart(WebPart webPart, bool allowDuplicateControlId)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (this.m_registeredWebParts == null)
			{
				this.m_registeredWebParts = new HybridDictionary(2);
				this.m_registeredWebPartIds = new HybridDictionary(2);
			}
			try
			{
				if (!this.m_registeredWebParts.Contains(webPart))
				{
					if (webPart.ID != null)
					{
						if (this.m_registeredWebPartIds.Contains(webPart.ID))
						{
							EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Store);
							ULS.SendTraceTag(7369097U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Duplicate webPart ID of '{0}' in RegisterWebPart. EffectiveType: {1}.", new object[] { webPart.ID, effectiveWebPartType });
							if (EffectiveWebPartType.AspNet == effectiveWebPartType)
							{
								if (!allowDuplicateControlId)
								{
									throw new WebPartPageUserException(WebPartPageResource.GetString("DuplicateWebPartId"));
								}
							}
							else
							{
								webPart.ID = Utility.StorageKeyToID(Guid.NewGuid());
								this.m_registeredWebPartIds.Add(webPart.ID, null);
							}
						}
						else
						{
							this.m_registeredWebPartIds.Add(webPart.ID, null);
						}
					}
					this.m_registeredWebParts.Add(webPart, null);
					WebPart webPart2 = webPart as WebPart;
					if (webPart2 != null)
					{
						webPart2.WebPartManager = this;
					}
				}
			}
			catch (ArgumentException)
			{
			}
		}

		// Token: 0x0601D405 RID: 119813 RVA: 0x00A02898 File Offset: 0x00A00A98
		internal void webPart_PreRender(object sender, EventArgs e)
		{
			WebPart webPart = sender as WebPart;
			if (webPart != null)
			{
				SPWebPartEventTimeCounter spwebPartEventTimeCounter = SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter();
				if (spwebPartEventTimeCounter != null)
				{
					spwebPartEventTimeCounter.RecordEvent(string.Format(CultureInfo.InvariantCulture, "    {0} OnPreRender", new object[] { webPart.Title }));
				}
			}
		}

		// Token: 0x0601D406 RID: 119814 RVA: 0x00A028E0 File Offset: 0x00A00AE0
		internal void webPart_Load(object sender, EventArgs e)
		{
			WebPart webPart = sender as WebPart;
			if (webPart != null)
			{
				SPWebPartEventTimeCounter spwebPartEventTimeCounter = SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter();
				if (spwebPartEventTimeCounter != null)
				{
					spwebPartEventTimeCounter.RecordEvent(string.Format(CultureInfo.InvariantCulture, "    {0} OnLoad", new object[] { webPart.Title }));
				}
			}
		}

		// Token: 0x0601D407 RID: 119815 RVA: 0x00A02928 File Offset: 0x00A00B28
		internal void UnregisterWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (this.m_registeredWebParts != null)
			{
				this.m_registeredWebPartIds.Remove(webPart.ID);
				this.m_registeredWebParts.Remove(webPart);
				WebPart webPart2 = webPart as WebPart;
				if (webPart2 != null)
				{
					webPart2.WebPartManager = null;
				}
			}
		}

		// Token: 0x0601D408 RID: 119816 RVA: 0x00A0297C File Offset: 0x00A00B7C
		internal void ThrowIfCantModifyZone(string zoneID, bool throwIfLocked)
		{
			string text = null;
			if (zoneID == null)
			{
				throw new ArgumentNullException();
			}
			if (this.m_initialState.ForRender)
			{
				WebPartZone webPartZone = this.FindZoneByID(zoneID);
				if (webPartZone == null)
				{
					throw new ZoneMissingException(WebPartPageResource.GetString("ZoneMissing"));
				}
				if (!webPartZone.AllowLayoutChange && throwIfLocked)
				{
					text = "ZoneLocked";
				}
				else if (PersonalizationScope.Shared == this.Scope && !webPartZone.AllowCustomization)
				{
					text = "ZoneDisallowCustomization";
				}
				else if (this.Scope == PersonalizationScope.User && !webPartZone.AllowPersonalization)
				{
					text = "ZoneDisallowPersonalization";
				}
				else if ((PersonalizationScope.Shared == this.Scope && webPartZone.AllowCustomization) || (this.Scope == PersonalizationScope.User && webPartZone.AllowPersonalization))
				{
					text = null;
				}
				else
				{
					text = "ZoneUnknownState";
				}
			}
			else
			{
				try
				{
					bool flag;
					bool flag2;
					bool flag3;
					this.Web.Request.CheckZoneProps(this.Web.Url, this.Web.GetWebRelativeUrlFromUrl(this.m_initialState.ServerRelativeUrl), this.MapToPersistedZoneID(zoneID), out flag, out flag2, out flag3);
				}
				catch (SPException ex)
				{
					if (SPRequestErrorCodes.ERROR_TAG_NOT_FOUND == ((COMException)ex.InnerException).ErrorCode)
					{
						throw new ZoneMissingException(WebPartPageResource.GetString("ZoneMissing"));
					}
				}
			}
			if (text != null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString(text));
			}
		}

		// Token: 0x0601D409 RID: 119817 RVA: 0x00A02AC4 File Offset: 0x00A00CC4
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		private void CheckValidZones()
		{
			if (this.Web == null)
			{
				return;
			}
			if (!this.ViewMode)
			{
				bool personalizationMode = this.PersonalizationMode;
				bool customizationMode = this.CustomizationMode;
				foreach (object obj in this.WebPartZones)
				{
					WebPartZone webPartZone = (WebPartZone)obj;
					bool flag = personalizationMode && webPartZone.AllowPersonalization;
					bool flag2 = customizationMode && webPartZone.AllowCustomization;
					bool flag3 = flag || flag2;
					if (webPartZone.AllowLayoutChange)
					{
						if ((flag && this.CanAddDeleteWebParts) || flag2)
						{
							this._validZonesAvailableAdd = true;
						}
						if (flag3)
						{
							this._validZonesAvailableLayout = true;
						}
					}
					if (flag3)
					{
						this._validZonesAvailableEdit = true;
					}
				}
			}
			this._validSwitchModes = this.WebPartZones.Count > 0 && ((this.PersonalizationMode && this.CanCustomizePages) || (this.CustomizationMode && this.CanPersonalizeWebParts));
			this._validZonesForSettings = this._validZonesAvailableAdd || this._validZonesAvailableLayout || this._validZonesAvailableEdit || this._validSwitchModes || (!this.CanPersonalizeWebParts && this.HasPersonalizedParts);
			this._zonePropertiesChecked = true;
		}

		// Token: 0x0601D40A RID: 119818 RVA: 0x00A02C14 File Offset: 0x00A00E14
		internal WebPart FindWebPart(string ID)
		{
			return this.FindControl(ID) as WebPart;
		}

		// Token: 0x0601D40B RID: 119819 RVA: 0x00A02C24 File Offset: 0x00A00E24
		internal WebPart FindWebPartByID(string ID)
		{
			if (string.IsNullOrEmpty(ID))
			{
				return null;
			}
			WebPart webPart;
			if (this.m_limitedWebPartManager == null)
			{
				webPart = base.WebParts[ID];
				if (webPart != null)
				{
					return webPart;
				}
			}
			else
			{
				webPart = this.m_limitedWebPartManager.WebParts[ID];
				if (webPart != null)
				{
					return webPart;
				}
			}
			webPart = this.OutsideZoneWebPartsHash[ID] as WebPart;
			if (webPart != null)
			{
				return webPart;
			}
			return null;
		}

		// Token: 0x17009733 RID: 38707
		// (get) Token: 0x0601D40C RID: 119820 RVA: 0x00A02C84 File Offset: 0x00A00E84
		private ArrayList InsideAndOutsideZoneWebParts
		{
			get
			{
				if (this.m_insideAndOutsideZoneWebParts == null)
				{
					this.m_insideAndOutsideZoneWebParts = new ArrayList();
					foreach (object obj in this.SupersetWebParts)
					{
						WebPart webPart = (WebPart)obj;
						this.m_insideAndOutsideZoneWebParts.Add(webPart);
					}
					if (this.m_onPage)
					{
						foreach (object obj2 in this.OutsideZoneWebPartsHash.Values)
						{
							WebPart webPart2 = (WebPart)obj2;
							if (!this.m_insideAndOutsideZoneWebParts.Contains(webPart2))
							{
								this.m_insideAndOutsideZoneWebParts.Add(webPart2);
							}
						}
					}
				}
				return this.m_insideAndOutsideZoneWebParts;
			}
		}

		// Token: 0x17009734 RID: 38708
		// (get) Token: 0x0601D40D RID: 119821 RVA: 0x00A02D70 File Offset: 0x00A00F70
		internal ArrayList ConnectionWebParts
		{
			get
			{
				if (this.m_connectionWebParts == null)
				{
					this.m_connectionWebParts = new ArrayList();
					foreach (object obj in this.InsideAndOutsideZoneWebParts)
					{
						WebPart webPart = (WebPart)obj;
						if (!webPart.IsClosed)
						{
							this.m_connectionWebParts.Add(webPart);
						}
					}
				}
				return this.m_connectionWebParts;
			}
		}

		// Token: 0x17009735 RID: 38709
		// (get) Token: 0x0601D40E RID: 119822 RVA: 0x00A02DF0 File Offset: 0x00A00FF0
		private IDictionary OutsideZoneWebPartsHash
		{
			get
			{
				if (this.m_outsideZoneWebPartsHash == null)
				{
					this.m_outsideZoneWebPartsHash = new HybridDictionary();
				}
				if (this.m_onPage && !this.SPStaticConnections.IsReadOnly && !this.SPDynamicConnections.IsReadOnly)
				{
					foreach (object obj in this.SPWebPartConnections)
					{
						SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
						if (!string.IsNullOrEmpty(spwebPartConnection.ProviderID) && base.WebParts[spwebPartConnection.ProviderID] == null && !spwebPartConnection.IsProviderCrossPageProxy)
						{
							WebPart webPart = this.FindOutsideZoneWebPartByID(spwebPartConnection.ProviderID);
							if (webPart != null && this.m_outsideZoneWebPartsHash[webPart.ID] == null)
							{
								this.m_outsideZoneWebPartsHash.Add(webPart.ID, webPart);
							}
						}
						if (!string.IsNullOrEmpty(spwebPartConnection.ConsumerID) && base.WebParts[spwebPartConnection.ConsumerID] == null && !spwebPartConnection.IsConsumerCrossPageProxy)
						{
							WebPart webPart2 = this.FindOutsideZoneWebPartByID(spwebPartConnection.ConsumerID);
							if (webPart2 != null && this.m_outsideZoneWebPartsHash[webPart2.ID] == null)
							{
								this.m_outsideZoneWebPartsHash.Add(webPart2.ID, webPart2);
							}
						}
					}
				}
				return this.m_outsideZoneWebPartsHash;
			}
		}

		// Token: 0x0601D40F RID: 119823 RVA: 0x00A02F4C File Offset: 0x00A0114C
		private WebPart FindOutsideZoneWebPartByID(string webPartID)
		{
			if (!this.m_onPage || this.m_outsideZoneWebPartsHash == null)
			{
				return null;
			}
			if (this.m_outsideZoneWebPartsHash[webPartID] != null)
			{
				return (WebPart)this.m_outsideZoneWebPartsHash[webPartID];
			}
			Control control = this.Page.FindControl(webPartID);
			if (control == null && this.Page.Master != null)
			{
				control = this.Page.Master.FindControl(webPartID);
				if (control == null)
				{
					control = this.FindControlInPlaceHolders(webPartID);
				}
			}
			if (control == null)
			{
				return null;
			}
			WebPart webPart = control as WebPart;
			if (webPart == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ControlNotSPOrAspWebPart", new object[] { webPartID }));
			}
			return webPart;
		}

		// Token: 0x0601D410 RID: 119824 RVA: 0x00A02FF4 File Offset: 0x00A011F4
		private Control FindControlInPlaceHolders(string webPartID)
		{
			Control control = null;
			FieldInfo field = typeof(MasterPage).GetField("_contentPlaceHolders", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			IList list = (IList)field.GetValue(this.Page.Master);
			foreach (object obj in list)
			{
				string text = (string)obj;
				ContentPlaceHolder contentPlaceHolder = (ContentPlaceHolder)this.Page.Master.FindControl(text);
				if (contentPlaceHolder != null)
				{
					control = contentPlaceHolder.FindControl(webPartID);
					if (control != null)
					{
						break;
					}
				}
			}
			return control;
		}

		// Token: 0x0601D411 RID: 119825 RVA: 0x00A030A4 File Offset: 0x00A012A4
		internal WebPart FindWebPartByStorageKey(string ID)
		{
			WebPart webPart;
			try
			{
				if (string.IsNullOrEmpty(ID))
				{
					webPart = null;
				}
				else
				{
					Guid guid = ((38 == ID.Length) ? Utility.IDToStorageKey(ID) : Guid.Empty);
					if (Guid.Empty == guid)
					{
						guid = new Guid(ID);
					}
					WebPart webPart2 = null;
					foreach (object obj in base.WebParts)
					{
						WebPart webPart3 = (WebPart)obj;
						if (WSSProps.GetStorageKey(webPart3, this.AttachedProperties).Equals(guid))
						{
							webPart2 = webPart3;
						}
					}
					webPart = webPart2;
				}
			}
			catch (Exception ex)
			{
				if (!(ex is FormatException) && !(ex is ArgumentOutOfRangeException))
				{
					throw;
				}
				webPart = null;
			}
			return webPart;
		}

		// Token: 0x0601D412 RID: 119826 RVA: 0x00A03184 File Offset: 0x00A01384
		internal WebPart FindWebPartByEitherID(string ID)
		{
			if (string.IsNullOrEmpty(ID))
			{
				return null;
			}
			WebPart webPart = this.FindWebPartByID(ID);
			if (webPart == null)
			{
				webPart = this.FindWebPartByStorageKey(ID);
			}
			if (webPart == null && this.m_onPage)
			{
				webPart = this.Page.FindControl(ID) as WebPart;
			}
			if (webPart != null)
			{
				return webPart;
			}
			return this.FindWebPart(ID);
		}

		// Token: 0x0601D413 RID: 119827 RVA: 0x00A031D8 File Offset: 0x00A013D8
		private void CreateConnectionDesigner()
		{
			this.ConnectionDesigner = new ConnectionDesigner(this, this.ConnectionRuntime);
			try
			{
				foreach (object obj in this.ConnectionWebParts)
				{
					WebPart webPart = (WebPart)obj;
					if (this.GetInterfaceGroups(webPart) != null && webPart.AllowConnect)
					{
						this._hasInZoneConnectibleParts = true;
						break;
					}
				}
			}
			catch (ConnectionFailedException ex)
			{
				this.ConnectionRuntime.DisableAllConnections(ex.Message);
			}
			catch (ConnectionValidationException ex2)
			{
				this.ConnectionDesigner.ErrorConnectionsDesign(ex2.Part, ex2.Message, ex2.DisableMenus);
			}
			if (this._hasInZoneConnectibleParts)
			{
				try
				{
					this.ConnectionRuntime.LoadConnections();
					this._v2ConnectionsLoaded = true;
				}
				catch (ConnectionFailedException ex3)
				{
					if (!ConnectionDesigner.IsConnectionsButtonClicked(this.Page))
					{
						this.ConnectionRuntime.DisableAllConnections(ex3.Message);
					}
				}
				catch (ConnectionValidationException ex4)
				{
					this.ConnectionDesigner.ErrorConnectionsDesign(ex4.Part, ex4.Message, ex4.DisableMenus);
				}
				try
				{
					this.ConnectionDesigner.DetermineWpCompatibilities();
					this.ConnectionDesigner.PersistChangedConnections();
					return;
				}
				catch (ConnectionFailedException ex5)
				{
					this.RegisterConnectionFailedScript(ex5.Message);
					return;
				}
				catch (ConnectionValidationException ex6)
				{
					this.ConnectionDesigner.ErrorConnectionsDesign(ex6.Part, ex6.Message, ex6.DisableMenus);
					return;
				}
			}
			this.DisableConnectionsMenus = true;
		}

		// Token: 0x0601D414 RID: 119828 RVA: 0x00A03394 File Offset: 0x00A01594
		private bool ActivateV2Connections()
		{
			ScriptBuilder scriptBuilder = new ScriptBuilder(false);
			bool flag = false;
			if (this.Web.AllowP2P)
			{
				foreach (object obj in this.ConnectionWebParts)
				{
					WebPart webPart = (WebPart)obj;
					if (webPart is WebPart && !string.IsNullOrEmpty(((WebPart)webPart).Connections))
					{
						flag = true;
						break;
					}
				}
				if (!flag && this.SPWebPartConnections != null && this.SPWebPartConnections.Count > 0)
				{
					foreach (object obj2 in this.SPWebPartConnections)
					{
						SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj2;
						if (spwebPartConnection.IsProviderV2Interface || spwebPartConnection.IsConsumerV2Interface)
						{
							flag = true;
							break;
						}
					}
				}
				try
				{
					if (this.ConnectionDesigner != null && ConnectionDesigner.IsConnectionsButtonClicked(this.Page) && this.ConnectionRuntime != null)
					{
						this.ConnectionRuntime.LoadConnections();
						this._v2ConnectionsLoaded = true;
					}
				}
				catch (ConnectionFailedException ex)
				{
					this.ConnectionRuntime.DisableAllConnections(ex.Message);
					flag = false;
				}
				catch (ConnectionValidationException)
				{
				}
				if (flag)
				{
					try
					{
						this.ConnectionRuntime.StartPartCommunication(this._v2ConnectionsLoaded);
						if (this.BeginWebPartDataFetch())
						{
							if (this._dataProvider != null)
							{
								this._dataProvider.Execute();
							}
							this.ExecuteAsyncWebPartTasks();
						}
						this.ConnectionRuntime.FirePartCommunicationInit();
						int num = 1;
						this.ConnectionRuntime.FirePartCommunicationMain();
						while (this.BeginWebPartDataFetch())
						{
							if (num > this.ConnectionRuntime.MaxChainLength)
							{
								throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationOverMaxDataFetchLimit"));
							}
							num++;
							if (this._dataProvider != null)
							{
								this._dataProvider.Execute();
							}
							this.ExecuteAsyncWebPartTasks();
							this.ConnectionRuntime.FirePartCommunicationMain();
						}
						this.ConnectionRuntime.EndPartCommunication();
						this.ConnectionRuntime.RegisterClientTransformScript(ref scriptBuilder);
						this.m_clientConnectionXml = this.ConnectionRuntime.GetConnectionXML();
						if (!string.IsNullOrEmpty(this.m_clientConnectionXml))
						{
							this.AddTextBlock(this.m_clientConnectionXml);
						}
					}
					catch (ConnectionFailedException ex2)
					{
						this.ConnectionRuntime.DisableAllConnections(ex2.Message);
						flag = false;
					}
					catch (ConnectionValidationException)
					{
					}
				}
			}
			return flag;
		}

		// Token: 0x0601D415 RID: 119829 RVA: 0x00A0361C File Offset: 0x00A0181C
		internal void RegisterConnectionFailedScript(string errorMessage)
		{
			ScriptBuilder scriptBuilder = new ScriptBuilder(false);
			ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MSO_DisplayCommError");
			scriptFunction.AddStatement("alert(\"" + Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage) + "\");");
			scriptBuilder.AddStatement("MSO_DisplayCommError()");
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SPWebPartManager), "MSO_DisplayCommError"))
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPWebPartManager), "MSO_DisplayCommError", scriptBuilder.ScriptText);
			}
		}

		// Token: 0x0601D416 RID: 119830 RVA: 0x00A036A0 File Offset: 0x00A018A0
		private void RegisterWPSCScript()
		{
			if (Utility.GetBrowserTier(HttpContext.Current) > 1)
			{
				return;
			}
			int num = 0;
			StringBuilder stringBuilder = null;
			bool flag = false;
			foreach (object obj in base.WebParts)
			{
				WebPart webPart = (WebPart)obj;
				WebPart webPart2 = webPart as WebPart;
				if (webPart2 != null && webPart2.RequiresWebPartClientScript())
				{
					flag = true;
					this.AddWebPartToWPSCScript(webPart2, ref stringBuilder, ref num);
				}
			}
			SPWebPartCollection spwebParts = this.SPWebParts;
			if (spwebParts != null)
			{
				foreach (object obj2 in spwebParts)
				{
					WebPart webPart3 = (WebPart)obj2;
					WebPart webPart4 = webPart3 as WebPart;
					if (webPart4 != null && webPart4.Zone == null && webPart4.RequiresWebPartClientScript())
					{
						flag = true;
						this.AddWebPartToWPSCScript(webPart4, ref stringBuilder, ref num);
					}
				}
			}
			if (num > 0 && stringBuilder != null)
			{
				stringBuilder.Append("WPSC.WebPartPage.WebURL = '" + Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Utilities.SPHttpUtility.UrlPathEncodeEx(this.Web.Url, true, true)) + "';\n");
				stringBuilder.Append("WPSC.WebPartPage.WebServerRelativeURL = '" + Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Utilities.SPHttpUtility.UrlPathEncodeEx(this.Web.ServerRelativeUrl, true, true)) + "';\n");
				if (!string.IsNullOrEmpty(this.m_clientConnectionXml))
				{
					stringBuilder.Append("WPSC.InitPartCommunication();\n");
				}
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				scriptBuilder.AddStatement(stringBuilder.ToString());
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPWebPartManager), "WPSCScriptBlock", scriptBuilder.ScriptText);
			}
			if (flag)
			{
				Utility.RegisterBrowserScriptFile(this, this.Page);
			}
		}

		// Token: 0x0601D417 RID: 119831 RVA: 0x00A03874 File Offset: 0x00A01A74
		private void AddWebPartToWPSCScript(WebPart wp, ref StringBuilder clientScript, ref int wpscWebPartCount)
		{
			if (wp.Parent != null && !wp.IsClosed)
			{
				if (wpscWebPartCount == 0)
				{
					clientScript = new StringBuilder(1024);
					clientScript.Append("WPSC.Init(document);\n");
				}
				wpscWebPartCount++;
				if (clientScript != null)
				{
					clientScript.Append(string.Concat(new string[]
					{
						"var ",
						wp.ClientName,
						" = WPSC.WebPartPage.Parts.Register('",
						SPWebPartManager.GetQualifier(wp),
						"','",
						WSSProps.GetStorageKeyAsString(wp, this.AttachedProperties),
						"',document.getElementById('",
						SPWebPartManager.GetDomObjectID(wp),
						"'));\n"
					}));
				}
			}
		}

		// Token: 0x0601D418 RID: 119832 RVA: 0x00A03928 File Offset: 0x00A01B28
		private void RegisterPopupMenuScript()
		{
			ScriptBuilder scriptBuilder = new ScriptBuilder(false);
			HtcMenuClientFiles.RegisterScript(this.Page);
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPWebPartManager), "OpenWebPartMenu", scriptBuilder.ScriptText);
		}

		// Token: 0x0601D419 RID: 119833 RVA: 0x00A03967 File Offset: 0x00A01B67
		internal void RegisterBrowserScriptFile()
		{
			Utility.RegisterBrowserScriptFile(this, this.Page, this.InDesignMode || this.toolPane != null);
		}

		// Token: 0x0601D41A RID: 119834 RVA: 0x00A0398D File Offset: 0x00A01B8D
		private void RegisterSPWebPartManagerScript()
		{
			this.RegisterBrowserScriptFile();
			this.RegisterLayoutScript();
		}

		// Token: 0x0601D41B RID: 119835 RVA: 0x00A0399C File Offset: 0x00A01B9C
		private void RegisterLayoutScript()
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOLayout_LayoutChanges", string.Empty);
			string text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOLayout_InDesignMode", SPRequestParameterSource.Form);
			if (this.DisplayMode == WebPartManager.DesignDisplayMode)
			{
				text = "1";
			}
			else if (this.DisplayMode == WebPartManager.BrowseDisplayMode)
			{
				text = "";
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOLayout_InDesignMode", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(text));
			if (this.DownLevelRender)
			{
				return;
			}
			if (this.InDesignMode)
			{
				this.RegisterStartInLayoutModeScript();
			}
		}

		// Token: 0x0601D41C RID: 119836 RVA: 0x00A03A2C File Offset: 0x00A01C2C
		internal static void RegisterOWSScript(Control ctrl, Page page, SPWeb web)
		{
			if (!ScriptLink.IsMinimalMode)
			{
				ScriptLink.RegisterCore(page, true);
			}
			else
			{
				ScriptLink.Register(ctrl, page, "init.js", SPUtility.ContextCompatibilityLevel < 15);
			}
			page.ClientScript.GetPostBackEventReference(page, string.Empty);
			if (web != null)
			{
				string customJSUrl = web.CustomJSUrl;
				if (!string.IsNullOrEmpty(customJSUrl))
				{
					page.ClientScript.RegisterClientScriptInclude(typeof(SPWebPartManager), "CustomJS", Microsoft.SharePoint.Utilities.SPHttpUtility.UrlPathEncodeEx(customJSUrl, true));
				}
			}
		}

		// Token: 0x0601D41D RID: 119837 RVA: 0x00A03AA4 File Offset: 0x00A01CA4
		private void RenderClientSideWebPartScript(HtmlTextWriter writer)
		{
			List<Guid> list = new List<Guid>();
			ClientSideWebPart clientSideWebPart = null;
			foreach (object obj in this.SPWebParts)
			{
				WebPart webPart = (WebPart)obj;
				ClientSideWebPart clientSideWebPart2 = webPart as ClientSideWebPart;
				if (clientSideWebPart2 != null)
				{
					list.Add(clientSideWebPart2.ClientSideWebPartId);
					clientSideWebPart = clientSideWebPart2;
				}
			}
			if (clientSideWebPart != null)
			{
				IClientSidePageGenerator clientSidePageGenerator;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
				{
					clientSidePageGenerator = RacerUtility.Instantiate<IClientSidePageGenerator>("ClientSidePageGenerator", "SPWebPartManager.RenderClientSideWebPartScript");
				}
				else
				{
					clientSidePageGenerator = new ClientSidePageGenerator();
				}
				clientSidePageGenerator.Initialize(SPWellKnownComponentIds.ClassicPagesComponentId, list, null, null);
				clientSidePageGenerator.RenderScript(writer, false);
			}
		}

		// Token: 0x0601D41E RID: 119838 RVA: 0x00A03B64 File Offset: 0x00A01D64
		internal void RegisterStartInLayoutModeScript()
		{
			if (this.DownLevelRender)
			{
				return;
			}
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPWebPartManager), "StartInLayoutModeStartupKey", "MSOLayout_SetupLayoutFlags();");
		}

		// Token: 0x0601D41F RID: 119839 RVA: 0x00A03B90 File Offset: 0x00A01D90
		internal MenuItem GetDeleteMenuItem(WebPart part)
		{
			string @string = WebPartPageResource.GetString("Delete");
			string text = "MSOMenu_Delete";
			DeleteMenuItemHandler deleteMenuItemHandler = null;
			if (part != null)
			{
				deleteMenuItemHandler = new DeleteMenuItemHandler(part);
			}
			MenuItem menuItem;
			if (deleteMenuItemHandler != null)
			{
				menuItem = new MenuItem(@string, text, new EventHandler(deleteMenuItemHandler.DeleteMenuOptionClick));
			}
			else if (this.Page != null)
			{
				menuItem = new MenuItem(@string, string.Concat(new string[] { "MSOWebPartPage_MenuDoPostBack('", this.UniqueID, "', MenuWebPartID + ';", text, "');" }), text);
			}
			else
			{
				menuItem = new MenuItem(@string, "", text);
			}
			menuItem.ClientEvent = "MSOWebPartPage_partDeleted = MenuWebPartID;" + menuItem.ClientEvent;
			if (part is ListFormWebPart)
			{
				menuItem.ConfirmText = WebPartPageResource.GetString("DeleteConfirmationForListForm");
			}
			else
			{
				menuItem.ConfirmText = WebPartPageResource.GetString("DeleteConfirmation");
			}
			menuItem.Icon = Utility.MakeLayoutsRootServerRelative("images/DelItem.gif");
			menuItem.PopupText = WebPartPageResource.GetString("DeleteTooltip");
			return menuItem;
		}

		// Token: 0x0601D420 RID: 119840 RVA: 0x00A03C8C File Offset: 0x00A01E8C
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		internal Microsoft.SharePoint.WebPartPages.Menu GetDefaultWebPartMenu(WebPart part)
		{
			Microsoft.SharePoint.WebPartPages.Menu menu = new Microsoft.SharePoint.WebPartPages.Menu();
			MenuItemCollection menuItems = menu.MenuItems;
			bool flag = CultureInfo.CurrentUICulture.LCID != 1033;
			if (!this.ViewMode && (part == null || this.GetPermissions(part) != Permissions.None))
			{
				MenuItem menuItem = null;
				MenuItem menuItem2 = null;
				string text = string.Concat(new string[]
				{
					"javascript:MSOTlPn_ShowToolPane2Wrapper('",
					WebPartManager.EditDisplayMode.Name,
					"', ",
					PostbackSource.ChromeProperties.ToString("D"),
					", MenuWebPartID)"
				});
				string originalString = SPAlternateUrl.ContextUri.OriginalString;
				string text2 = Microsoft.SharePoint.Utilities.SPHttpUtility.UrlPathEncode(this.Web.GetServerRelativeUrlFromUrl("_vti_bin/exportwp.aspx"), false) + "?pageurl=" + Microsoft.SharePoint.Utilities.SPHttpUtility.UrlKeyValueEncode(originalString) + "&guidstring=";
				string text3 = "javascript:MSOWebPartPage_ExportCheckWarning('" + Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "'+ escape(MenuWebPartID), MenuWebPart.getAttribute('HasPers') == 'true')";
				string text5;
				string text6;
				string text7;
				if (!this.DownLevelRender)
				{
					string text4 = "javascript:MSOLayout_MinimizeRestore(MenuWebPart)";
					text5 = text4;
					text6 = text4;
					text7 = "javascript:MSOLayout_RemoveWebPart(MenuWebPart)";
				}
				else
				{
					text5 = "javascript:MSOLayout_MinimizeRestoreDownLevel(MenuWebPartID, 'Minimized'," + PostbackSource.ChromeDLMinimize.ToString("D") + ")";
					text6 = "javascript:MSOLayout_MinimizeRestoreDownLevel(MenuWebPartID, 'Normal'," + PostbackSource.ChromeDLRestore.ToString("D") + ")";
					text7 = "javascript:MSOLayout_RemoveWebPartDownLevel(MenuWebPartID, true)";
				}
				string text8;
				string text9;
				if (this.PersonalizationMode)
				{
					text8 = WebPartPageResource.GetString("ModifyMyPart");
					text9 = WebPartPageResource.GetString("ModifyMyPartTooltip");
				}
				else
				{
					text8 = WebPartPageResource.GetString("ModifySharedPart");
					text9 = WebPartPageResource.GetString("ModifySharedPartTooltip");
				}
				menu.MenuID = "MSOMenu_WebPartMenu";
				MenuItem menuItem3 = new MenuItem(WebPartPageResource.GetString("Minimize"), text5, "MSOMenu_Minimize");
				menuItem3.NeedsEncoding = flag;
				menuItem3.PopupText = WebPartPageResource.GetString("MinimizeWebPartTooltip");
				menuItems.Add(menuItem3);
				MenuItem menuItem4 = new MenuItem(WebPartPageResource.GetString("Restore"), text6, "MSOMenu_Restore");
				menuItem4.NeedsEncoding = flag;
				menuItem4.PopupText = WebPartPageResource.GetString("RestoreWebPartTooltip");
				menuItems.Add(menuItem4);
				if ((this.CustomizationMode && this.CanCustomizePages) || (this.PersonalizationMode && this.CanAddDeleteWebParts))
				{
					menuItem2 = new MenuItem(WebPartPageResource.GetString("Close"), text7, "MSOMenu_Close");
					menuItem2.NeedsEncoding = flag;
					menuItem2.PopupText = WebPartPageResource.GetString("CloseWebPartTooltip");
					menuItems.Add(menuItem2);
					menuItem = this.GetDeleteMenuItem(part);
					menuItem.NeedsEncoding = flag;
					menuItems.Add(menuItem);
				}
				MenuItem menuItem5 = new MenuItem(text8, text, "MSOMenu_Edit");
				menuItem5.PopupText = text9;
				menuItem5.BeginSection = true;
				menuItem5.Icon = Utility.MakeLayoutsRootServerRelative("images/EditItem.gif");
				menuItem5.NeedsEncoding = flag;
				menuItems.Add(menuItem5);
				if (!this.DownLevelRender && this.Web.AllowP2P)
				{
					menuItems.Add(new MenuItem(WebPartPageResource.GetString("Connections"), "", "MSOMenu_Connections")
					{
						NeedsEncoding = flag,
						PopupText = WebPartPageResource.GetString("ConnectionsTooltip")
					});
				}
				MenuItem menuItem6 = new MenuItem(WebPartPageResource.GetString("Export"), text3, "MSOMenu_Export");
				menuItem6.BeginSection = true;
				menuItem6.NeedsEncoding = flag;
				menuItem6.PopupText = WebPartPageResource.GetString("ExportTooltip");
				menuItems.Add(menuItem6);
				if ((!this.DownLevelRender || (part != null && SPWebPartManager.GetSPWebPartType(part) == WebPartType.Personalized)) && this.PersonalizationMode)
				{
					menuItems.Add(new MenuItem(WebPartPageResource.GetString("ResetWebPartContent"), "MSOWebPartPage_RestorePartDefaults(MenuWebPartID);", "MSOMenu_RestorePartDefaults")
					{
						NeedsEncoding = flag,
						PopupText = WebPartPageResource.GetString("RestorePartsDefaultsTooltip")
					});
				}
				if ((this.CustomizationMode && !this.CanCustomizePages) || (this.PersonalizationMode && !this.CanPersonalizeWebParts))
				{
					menuItem5.Visible = false;
				}
				if (part != null)
				{
					if (!part.AllowMinimize)
					{
						menuItem3.Visible = false;
						menuItem4.Visible = false;
					}
					else if (part.ChromeState == PartChromeState.Minimized)
					{
						menuItem3.Visible = false;
					}
					else
					{
						menuItem4.Visible = false;
					}
					if (!part.AllowClose && menuItem2 != null)
					{
						menuItem2.Visible = false;
					}
					if (!part.AllowEdit && this.PersonalizationMode)
					{
						menuItem5.Visible = false;
					}
					if (!this.GetAllowDelete(part) && menuItem != null)
					{
						menuItem.Visible = false;
					}
					if (part.ExportMode == WebPartExportMode.None)
					{
						menuItem6.Visible = false;
					}
				}
			}
			MenuItem menuItem7 = new MenuItem(WebPartPageResource.GetString("Help"), "MSOWebPartPage_SetNewWindowLocation(MenuWebPart.getAttribute('helpLink'), MenuWebPart.getAttribute('helpMode'))", "MSOMenu_Help");
			string text10 = ((part == null) ? null : part.HelpUrl);
			menuItem7.Visible = !string.IsNullOrEmpty(text10);
			menuItem7.Icon = Utility.MakeLayoutsRootServerRelative("images/HelpIcon.gif");
			menuItem7.NeedsEncoding = flag;
			menuItems.Add(menuItem7);
			return menu;
		}

		// Token: 0x0601D421 RID: 119841 RVA: 0x00A0414A File Offset: 0x00A0234A
		internal void RenderDefaultWebPartMenu(HtmlTextWriter output)
		{
			if (!this.WebPartMenuRendered)
			{
				this.DefaultWebPartMenu.RenderAsPopup(output, null);
				this.WebPartMenuRendered = true;
			}
		}

		// Token: 0x0601D422 RID: 119842 RVA: 0x00A04168 File Offset: 0x00A02368
		internal bool GetWebPartIsClosed(WebPart webPart)
		{
			return webPart.IsClosed;
		}

		// Token: 0x0601D423 RID: 119843 RVA: 0x00A04170 File Offset: 0x00A02370
		protected override bool CheckRenderClientScript()
		{
			return false;
		}

		// Token: 0x0601D424 RID: 119844 RVA: 0x00A04174 File Offset: 0x00A02374
		protected override void OnLoad(EventArgs e)
		{
			SPWebPartEventTimeCounter spwebPartEventTimeCounter = SPWebPartEventTimeCounter.FindWebPartsEventTimeCounter();
			if (spwebPartEventTimeCounter != null)
			{
				spwebPartEventTimeCounter.Reset();
				spwebPartEventTimeCounter.RecordEvent("SPWebPartManager OnLoad");
			}
			base.OnLoad(e);
			WebPartCollection webParts = base.WebParts;
			HttpContext.Current.Items["CalendarViewPresentOnPage"] = 0;
			for (int i = 0; i < webParts.Count; i++)
			{
				WebPart webPart = webParts[i];
				if (webPart is ListViewWebPart && ((ListViewWebPart)webPart).ViewType == ViewType.Calendar)
				{
					HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
					break;
				}
			}
			string layoutChanges = this.LayoutChanges;
			if (!this.RestorePageDefaults && !string.IsNullOrEmpty(layoutChanges))
			{
				string[] array = layoutChanges.Split(new char[] { '|' });
				foreach (string text in array)
				{
					this.ApplyChangeList(text);
				}
			}
		}

		// Token: 0x0601D425 RID: 119845 RVA: 0x00A04268 File Offset: 0x00A02468
		protected override WebPartPersonalization CreatePersonalization()
		{
			SPWebPartPersonalization spwebPartPersonalization = new SPWebPartPersonalization(this);
			if (!this.m_onPage && spwebPartPersonalization.Scope != this.Scope)
			{
				spwebPartPersonalization.ChangeScopeInternal(this.Scope);
			}
			return spwebPartPersonalization;
		}

		// Token: 0x17009736 RID: 38710
		// (get) Token: 0x0601D426 RID: 119846 RVA: 0x00A0429F File Offset: 0x00A0249F
		protected override bool IsCustomPersonalizationStateDirty
		{
			get
			{
				return this.m_hasDataChanged && base.IsCustomPersonalizationStateDirty;
			}
		}

		// Token: 0x17009737 RID: 38711
		// (get) Token: 0x0601D427 RID: 119847 RVA: 0x00A042B1 File Offset: 0x00A024B1
		internal ConnectionRuntime ConnectionRuntime
		{
			get
			{
				if (this._connectionsRuntime == null)
				{
					this._connectionsRuntime = new ConnectionRuntime(this);
				}
				return this._connectionsRuntime;
			}
		}

		// Token: 0x17009738 RID: 38712
		// (get) Token: 0x0601D428 RID: 119848 RVA: 0x00A042D0 File Offset: 0x00A024D0
		internal ArrayList V2Connections
		{
			get
			{
				if (this._v2Connections != null)
				{
					if (this._v2ConnectionsLoaded)
					{
						goto IL_003B;
					}
				}
				try
				{
					this.ConnectionRuntime.LoadConnections();
					this._v2Connections = this._connectionsRuntime.V2Connections;
					this._v2ConnectionsLoaded = true;
				}
				catch (ConnectionFailedException)
				{
				}
				catch (ConnectionValidationException)
				{
				}
				IL_003B:
				return this._v2Connections;
			}
		}

		// Token: 0x17009739 RID: 38713
		// (get) Token: 0x0601D429 RID: 119849 RVA: 0x00A0433C File Offset: 0x00A0253C
		internal WebPartConnectionCollection AspConnections
		{
			get
			{
				return base.Connections;
			}
		}

		// Token: 0x1700973A RID: 38714
		// (get) Token: 0x0601D42A RID: 119850 RVA: 0x00A04344 File Offset: 0x00A02544
		internal WebPartConnectionCollection AspStaticConnections
		{
			get
			{
				return base.StaticConnections;
			}
		}

		// Token: 0x1700973B RID: 38715
		// (get) Token: 0x0601D42B RID: 119851 RVA: 0x00A0434C File Offset: 0x00A0254C
		internal WebPartConnectionCollection AspDynamicConnections
		{
			get
			{
				return base.DynamicConnections;
			}
		}

		// Token: 0x1700973C RID: 38716
		// (get) Token: 0x0601D42C RID: 119852 RVA: 0x00A04354 File Offset: 0x00A02554
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		public SPWebPartConnectionCollection SPWebPartConnections
		{
			get
			{
				if (this.m_spWebPartConnections == null)
				{
					this.m_spWebPartConnections = new SPWebPartConnectionCollection(this);
				}
				if (this.m_spConnectionsLoadedFromDB && this.m_isSPWebPartConnectionsDirty)
				{
					this.m_spWebPartConnections = new SPWebPartConnectionCollection(this);
					if (this.m_spStaticConnections != null)
					{
						foreach (object obj in this.SPStaticConnections)
						{
							SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
							if (!this.SPConnectionDeleted(spwebPartConnection))
							{
								this.m_spWebPartConnections.Add(spwebPartConnection);
							}
						}
					}
					if (this.m_spDynamicConnections != null)
					{
						foreach (object obj2 in this.SPDynamicConnections)
						{
							SPWebPartConnection spwebPartConnection2 = (SPWebPartConnection)obj2;
							if (!this.SPConnectionDeleted(spwebPartConnection2))
							{
								this.m_spWebPartConnections.Add(spwebPartConnection2);
							}
						}
					}
					this.m_spWebPartConnections.SetReadOnlyExceptionKey("SPWebPartConnections");
					this.SetIsWebPartConnectionsDirty(false);
				}
				return this.m_spWebPartConnections;
			}
		}

		// Token: 0x1700973D RID: 38717
		// (get) Token: 0x0601D42D RID: 119853 RVA: 0x00A04480 File Offset: 0x00A02680
		internal SPWebPartConnectionCollection SPIgnoredCrossPageConnections
		{
			get
			{
				if (this._spIgnoredCrossPageConnections == null)
				{
					this._spIgnoredCrossPageConnections = new SPWebPartConnectionCollection(this);
				}
				return this._spIgnoredCrossPageConnections;
			}
		}

		// Token: 0x1700973E RID: 38718
		// (get) Token: 0x0601D42E RID: 119854 RVA: 0x00A0449C File Offset: 0x00A0269C
		internal SPWebPartConnectionCollection SPStaticConnections
		{
			get
			{
				if (this.m_spStaticConnections == null)
				{
					this.m_spStaticConnections = new SPWebPartConnectionCollection(this);
				}
				return this.m_spStaticConnections;
			}
		}

		// Token: 0x1700973F RID: 38719
		// (get) Token: 0x0601D42F RID: 119855 RVA: 0x00A044B8 File Offset: 0x00A026B8
		internal SPWebPartConnectionCollection SPDynamicConnections
		{
			get
			{
				if (this.m_spDynamicConnections == null)
				{
					this.m_spDynamicConnections = new SPWebPartConnectionCollection(this);
				}
				return this.m_spDynamicConnections;
			}
		}

		// Token: 0x0601D430 RID: 119856 RVA: 0x00A044D4 File Offset: 0x00A026D4
		internal static Control ToControl(WebPart webPart)
		{
			GenericWebPart genericWebPart = webPart as GenericWebPart;
			if (genericWebPart == null)
			{
				return webPart;
			}
			Control childControl = genericWebPart.ChildControl;
			if (childControl != null)
			{
				return childControl;
			}
			throw new InvalidOperationException(WebPartPageResource.GetString("GenericWebPart_ChildControlIsNull"));
		}

		// Token: 0x0601D431 RID: 119857 RVA: 0x00A04508 File Offset: 0x00A02708
		internal static bool IsStorageWebPart(WebPartConnection connection, WebPart webPart)
		{
			return connection.Consumer == webPart;
		}

		// Token: 0x0601D432 RID: 119858 RVA: 0x00A04516 File Offset: 0x00A02716
		internal static bool IsStorageWebPart(SPWebPartConnection spConnection, WebPart webPart)
		{
			return spConnection.StorageWebPart == webPart;
		}

		// Token: 0x0601D433 RID: 119859 RVA: 0x00A04524 File Offset: 0x00A02724
		internal string GetAspTransformerTypeName(WebPart providerWebPart, WebPart consumerWebPart, string providerConnectionPointID, string consumerConnectionPointID, bool isCrossPage)
		{
			string text = string.Empty;
			SPWebPartManager.ToControl(providerWebPart);
			Control control = SPWebPartManager.ToControl(consumerWebPart);
			ProviderConnectionPoint providerConnectionPoint = this.GetProviderConnectionPoints(providerWebPart)[providerConnectionPointID];
			ConsumerConnectionPoint consumerConnectionPoint = this.GetConsumerConnectionPoints(consumerWebPart)[consumerConnectionPointID];
			if (!isCrossPage || (providerConnectionPoint.InterfaceType == typeof(IWebPartRow) && consumerConnectionPoint.InterfaceType == typeof(IWebPartParameters)))
			{
				foreach (object obj in base.AvailableTransformers)
				{
					Type type = (Type)obj;
					Type consumerType = WebPartTransformerAttribute.GetConsumerType(type);
					Type providerType = WebPartTransformerAttribute.GetProviderType(type);
					if (consumerType == providerConnectionPoint.InterfaceType && providerType == consumerConnectionPoint.InterfaceType && consumerConnectionPoint.SupportsConnection(control, ConnectionInterfaceCollection.Empty))
					{
						Type type2 = type;
						if (type == typeof(RowToParametersTransformer))
						{
							type2 = typeof(SPRowToParametersTransformer);
						}
						text = type2.AssemblyQualifiedName;
						break;
					}
				}
			}
			return text;
		}

		// Token: 0x0601D434 RID: 119860 RVA: 0x00A04658 File Offset: 0x00A02858
		internal static AspCrossPageSource GetAspCrossPageSource(SPWebPartConnection spConnection)
		{
			return new AspCrossPageSource(spConnection);
		}

		// Token: 0x0601D435 RID: 119861 RVA: 0x00A04660 File Offset: 0x00A02860
		internal static AspCrossPageTarget GetAspCrossPageTarget(SPWebPartConnection spConnection)
		{
			return new AspCrossPageTarget(spConnection);
		}

		// Token: 0x0601D436 RID: 119862 RVA: 0x00A04668 File Offset: 0x00A02868
		internal void SetConnectErrorMessageInternal(WebPart webPart, string connectErrorMessage)
		{
			base.Internals.SetConnectErrorMessage(webPart, connectErrorMessage);
		}

		// Token: 0x0601D437 RID: 119863 RVA: 0x00A04677 File Offset: 0x00A02877
		internal object CreateObjectFromType(Type type)
		{
			return base.Internals.CreateObjectFromType(type);
		}

		// Token: 0x0601D438 RID: 119864 RVA: 0x00A04685 File Offset: 0x00A02885
		internal void SetIsShared(WebPartConnection connection, bool isShared)
		{
			base.Internals.SetIsShared(connection, isShared);
		}

		// Token: 0x0601D439 RID: 119865 RVA: 0x00A04694 File Offset: 0x00A02894
		internal void SetIsShared(SPWebPartConnection spConnection, bool isShared)
		{
			spConnection.SetIsShared(isShared);
		}

		// Token: 0x0601D43A RID: 119866 RVA: 0x00A0469D File Offset: 0x00A0289D
		internal void SetIsStatic(WebPartConnection connection, bool isStatic)
		{
			base.Internals.SetIsStatic(connection, isStatic);
		}

		// Token: 0x0601D43B RID: 119867 RVA: 0x00A046AC File Offset: 0x00A028AC
		internal void SetIsStatic(SPWebPartConnection spConnection, bool isStatic)
		{
			spConnection.SetIsStatic(isStatic);
		}

		// Token: 0x0601D43C RID: 119868 RVA: 0x00A046B5 File Offset: 0x00A028B5
		internal void SetTransformer(WebPartConnection connection, WebPartTransformer transformer)
		{
			base.Internals.SetTransformer(connection, transformer);
		}

		// Token: 0x0601D43D RID: 119869 RVA: 0x00A046C4 File Offset: 0x00A028C4
		internal void SetTransformer(SPWebPartConnection spConnection, WebPartTransformer transformer)
		{
			spConnection.SetTransformer(transformer);
		}

		// Token: 0x0601D43E RID: 119870 RVA: 0x00A046CD File Offset: 0x00A028CD
		internal void SetIsEnabled(SPWebPartConnection spConnection, bool isEnabled)
		{
			spConnection.SetIsEnabled(isEnabled);
		}

		// Token: 0x0601D43F RID: 119871 RVA: 0x00A046D6 File Offset: 0x00A028D6
		internal bool AspConnectionDeleted(WebPartConnection connection)
		{
			return base.Internals.ConnectionDeleted(connection);
		}

		// Token: 0x0601D440 RID: 119872 RVA: 0x00A046E4 File Offset: 0x00A028E4
		internal void DeleteAspConnection(WebPartConnection connection)
		{
			base.Internals.DeleteConnection(connection);
		}

		// Token: 0x0601D441 RID: 119873 RVA: 0x00A046F2 File Offset: 0x00A028F2
		internal bool SPConnectionDeleted(SPWebPartConnection spConnection)
		{
			return spConnection.Deleted;
		}

		// Token: 0x0601D442 RID: 119874 RVA: 0x00A046FA File Offset: 0x00A028FA
		internal void DeleteSPConnection(SPWebPartConnection spConnection)
		{
			spConnection.Deleted = true;
			this.SetIsWebPartConnectionsDirty(true);
		}

		// Token: 0x0601D443 RID: 119875 RVA: 0x00A0470A File Offset: 0x00A0290A
		private bool IsPlainAspConnection(SPWebPartConnection spConnection)
		{
			return this.IsPlainAspConnectionCore(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint, false);
		}

		// Token: 0x0601D444 RID: 119876 RVA: 0x00A0472B File Offset: 0x00A0292B
		private bool IsPlainAspConnection(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			return this.IsPlainAspConnectionCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, false);
		}

		// Token: 0x0601D445 RID: 119877 RVA: 0x00A0473C File Offset: 0x00A0293C
		private bool IsPlainAspConnectionCore(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, bool throwOnError)
		{
			if (provider == null || providerConnectionPoint == null || consumer == null || consumerConnectionPoint == null)
			{
				return false;
			}
			if (this.IsV2Interface(provider, providerConnectionPoint.ID))
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForV2Interface", new object[] { providerConnectionPoint.ID, provider.ID }));
				}
				return false;
			}
			else if (this.IsV2Interface(consumer, consumerConnectionPoint.ID))
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForV2Interface", new object[] { consumerConnectionPoint.ID, consumer.ID }));
				}
				return false;
			}
			else if (this.m_limitedWebPartManager == null && provider.Zone == null)
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForOutsideZone", new object[] { provider.ID }));
				}
				return false;
			}
			else
			{
				if (this.m_limitedWebPartManager != null || consumer.Zone != null)
				{
					return true;
				}
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_UseSPWebPartConnectionForOutsideZone", new object[] { consumer.ID }));
				}
				return false;
			}
		}

		// Token: 0x0601D446 RID: 119878 RVA: 0x00A04847 File Offset: 0x00A02A47
		private void SetIsWebPartConnectionsDirty(bool isDirty)
		{
			this.m_isSPWebPartConnectionsDirty = isDirty;
		}

		// Token: 0x0601D447 RID: 119879 RVA: 0x00A04850 File Offset: 0x00A02A50
		public override bool CanConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
		{
			return base.CanConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer) && this.IsPlainAspConnection(provider, providerConnectionPoint, consumer, consumerConnectionPoint) && this.CanSPConnectWebPartsCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, false);
		}

		// Token: 0x0601D448 RID: 119880 RVA: 0x00A04898 File Offset: 0x00A02A98
		public bool CanSPConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
		{
			return this.CanSPConnectWebPartsCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, false);
		}

		// Token: 0x0601D449 RID: 119881 RVA: 0x00A048A8 File Offset: 0x00A02AA8
		private bool CanSPConnectWebPartsCore(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer, bool throwOnError)
		{
			if (!base.Personalization.IsModifiable)
			{
				if (!throwOnError)
				{
					return false;
				}
				base.Personalization.EnsureEnabled(true);
			}
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (this.FindWebPartByID(provider.ID) == null)
			{
				throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_UnknownWebPart"), "provider");
			}
			if (consumer == null)
			{
				throw new ArgumentNullException("consumer");
			}
			if (this.FindWebPartByID(consumer.ID) == null)
			{
				throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_UnknownWebPart"), "consumer");
			}
			if (this.m_limitedWebPartManager == null && (provider.Zone == null || (provider.Zone != null && provider.Zone.GetType() != typeof(WebPartZone))))
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_CantConnectOutsideZoneWebPartsThruOM", new object[] { provider.ID }));
			}
			if (this.m_limitedWebPartManager == null && (consumer.Zone == null || (consumer.Zone != null && consumer.Zone.GetType() != typeof(WebPartZone))))
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_CantConnectOutsideZoneWebPartsThruOM", new object[] { consumer.ID }));
			}
			if (providerConnectionPoint == null)
			{
				throw new ArgumentNullException("providerConnectionPoint");
			}
			if (consumerConnectionPoint == null)
			{
				throw new ArgumentNullException("consumerConnectionPoint");
			}
			Control control = null;
			Control control2 = null;
			bool flag = this.IsV2Interface(provider, providerConnectionPoint.ID);
			bool flag2 = this.IsV2Interface(consumer, consumerConnectionPoint.ID);
			bool flag3 = this.IsAspInterface(provider, providerConnectionPoint.ID);
			bool flag4 = this.IsAspInterface(consumer, consumerConnectionPoint.ID);
			if (flag && flag2)
			{
				if (throwOnError)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NotSupportV2ToV2", new object[] { provider.ID, providerConnectionPoint.ID, consumer.ID, consumerConnectionPoint.ID }));
				}
				return false;
			}
			else
			{
				if (flag && flag4)
				{
					control = ((WebPart)provider).GetConnectionAgentByInterfaceName(providerConnectionPoint.ID);
					control2 = SPWebPartManager.ToControl(consumer);
				}
				else if (flag3 && flag2)
				{
					control = SPWebPartManager.ToControl(provider);
					control2 = ((WebPart)consumer).GetConnectionAgentByInterfaceName(consumerConnectionPoint.ID);
				}
				else if (flag3 && flag4)
				{
					control = SPWebPartManager.ToControl(provider);
					control2 = SPWebPartManager.ToControl(consumer);
				}
				if (providerConnectionPoint.ControlType != control.GetType())
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_InvalidConnectionPoint"));
				}
				if (consumerConnectionPoint.ControlType != control2.GetType())
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_InvalidConnectionPoint"));
				}
				if (provider == consumer)
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectToSelf"));
					}
					return false;
				}
				else if (provider.IsClosed)
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectClosed", new object[] { provider.ID }));
					}
					return false;
				}
				else if (consumer.IsClosed)
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectClosed", new object[] { consumer.ID }));
					}
					return false;
				}
				else if (!providerConnectionPoint.GetEnabled(control))
				{
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", new object[] { providerConnectionPoint.ID, provider.ID }));
					}
					return false;
				}
				else
				{
					if (consumerConnectionPoint.GetEnabled(control2))
					{
						if (!providerConnectionPoint.AllowsMultipleConnections)
						{
							foreach (object obj in this.SPWebPartConnections)
							{
								SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
								if (spwebPartConnection.Provider == provider && spwebPartConnection.ProviderConnectionPoint == providerConnectionPoint)
								{
									if (throwOnError)
									{
										throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", new object[] { providerConnectionPoint.ID, provider.ID }));
									}
									return false;
								}
							}
							foreach (object obj2 in this.V2Connections)
							{
								Connection connection = (Connection)obj2;
								if (connection.Provider == provider && connection.ProviderInterfaceName == providerConnectionPoint.ID)
								{
									if (throwOnError)
									{
										throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", new object[] { providerConnectionPoint.ID, provider.ID }));
									}
									return false;
								}
							}
						}
						if (!consumerConnectionPoint.AllowsMultipleConnections)
						{
							foreach (object obj3 in this.SPWebPartConnections)
							{
								SPWebPartConnection spwebPartConnection2 = (SPWebPartConnection)obj3;
								if (spwebPartConnection2.Consumer == consumer && spwebPartConnection2.ConsumerConnectionPoint == consumerConnectionPoint)
								{
									if (throwOnError)
									{
										throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", new object[] { consumerConnectionPoint.ID, consumer.ID }));
									}
									return false;
								}
							}
							foreach (object obj4 in this.V2Connections)
							{
								Connection connection2 = (Connection)obj4;
								if (connection2.Consumer == consumer && connection2.ConsumerInterfaceName == consumerConnectionPoint.ID)
								{
									if (throwOnError)
									{
										throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_Duplicate", new object[] { consumerConnectionPoint.ID, consumer.ID }));
									}
									return false;
								}
							}
						}
						if (transformer == null)
						{
							if (providerConnectionPoint.InterfaceType != consumerConnectionPoint.InterfaceType)
							{
								if (throwOnError)
								{
									throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoCommonInterface", new object[] { providerConnectionPoint.DisplayName, provider.ID, consumerConnectionPoint.DisplayName, consumer.ID }));
								}
								return false;
							}
							else
							{
								ConnectionInterfaceCollection secondaryInterfaces = providerConnectionPoint.GetSecondaryInterfaces(control);
								if (!consumerConnectionPoint.SupportsConnection(control2, secondaryInterfaces))
								{
									if (throwOnError)
									{
										throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_IncompatibleSecondaryInterfaces", new object[] { consumerConnectionPoint.DisplayName, consumer.ID, providerConnectionPoint.DisplayName, provider.ID }));
									}
									return false;
								}
							}
						}
						else
						{
							Type type = transformer.GetType();
							if (HttpContext.Current != null && !base.AvailableTransformers.Contains(type))
							{
								throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_TransformerNotAvailable", new object[] { type.FullName }));
							}
							Type consumerType = WebPartTransformerAttribute.GetConsumerType(type);
							Type providerType = WebPartTransformerAttribute.GetProviderType(type);
							if (providerConnectionPoint.InterfaceType != consumerType)
							{
								if (throwOnError)
								{
									throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_IncompatibleProviderTransformer", new object[] { providerConnectionPoint.DisplayName, provider.ID, type.FullName }));
								}
								return false;
							}
							else if (providerType != consumerConnectionPoint.InterfaceType)
							{
								if (throwOnError)
								{
									throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_IncompatibleConsumerTransformer", new object[] { type.FullName, consumerConnectionPoint.DisplayName, consumer.ID }));
								}
								return false;
							}
							else if (!consumerConnectionPoint.SupportsConnection(control2, new ConnectionInterfaceCollection()))
							{
								if (throwOnError)
								{
									throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_ConsumerRequiresSecondaryInterfaces", new object[] { consumerConnectionPoint.DisplayName, consumer.ID }));
								}
								return false;
							}
						}
						return true;
					}
					if (throwOnError)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", new object[] { consumerConnectionPoint.ID, consumer.ID }));
					}
					return false;
				}
			}
		}

		// Token: 0x0601D44A RID: 119882 RVA: 0x00A050C0 File Offset: 0x00A032C0
		private List<SPWebPartConnection> SPConnectionsToActivate()
		{
			List<SPWebPartConnection> list = new List<SPWebPartConnection>();
			HybridDictionary hybridDictionary = new HybridDictionary();
			SPWebPartConnection[] array = new SPWebPartConnection[this.SPStaticConnections.Count + this.SPDynamicConnections.Count];
			this.SPStaticConnections.CopyTo(array, 0);
			this.SPDynamicConnections.CopyTo(array, this.SPStaticConnections.Count);
			foreach (SPWebPartConnection spwebPartConnection in array)
			{
				this.SPConnectionsToActivateHelper(spwebPartConnection, hybridDictionary, list);
			}
			List<SPWebPartConnection> list2 = new List<SPWebPartConnection>(list);
			foreach (SPWebPartConnection spwebPartConnection2 in list2)
			{
				if (!spwebPartConnection2.IsShared)
				{
					ArrayList arrayList = new ArrayList();
					foreach (SPWebPartConnection spwebPartConnection3 in list)
					{
						if (spwebPartConnection2 != spwebPartConnection3 && spwebPartConnection3.IsShared && spwebPartConnection2.ConflictsWith(spwebPartConnection3))
						{
							arrayList.Add(spwebPartConnection3);
						}
					}
					foreach (object obj in arrayList)
					{
						SPWebPartConnection spwebPartConnection4 = (SPWebPartConnection)obj;
						this.SPDisconnectWebParts(spwebPartConnection4);
						list.Remove(spwebPartConnection4);
					}
				}
			}
			list2.Clear();
			list2.AddRange(list);
			foreach (SPWebPartConnection spwebPartConnection5 in list2)
			{
				if (spwebPartConnection5.IsShared && !spwebPartConnection5.IsStatic)
				{
					ArrayList arrayList2 = new ArrayList();
					foreach (SPWebPartConnection spwebPartConnection6 in list)
					{
						if (spwebPartConnection5 != spwebPartConnection6 && spwebPartConnection6.IsStatic && spwebPartConnection5.ConflictsWith(spwebPartConnection6))
						{
							arrayList2.Add(spwebPartConnection6);
						}
					}
					foreach (object obj2 in arrayList2)
					{
						SPWebPartConnection spwebPartConnection7 = (SPWebPartConnection)obj2;
						this.SPDisconnectWebParts(spwebPartConnection7);
						list.Remove(spwebPartConnection7);
					}
				}
			}
			List<SPWebPartConnection> list3 = new List<SPWebPartConnection>();
			foreach (SPWebPartConnection spwebPartConnection8 in list)
			{
				bool flag = false;
				foreach (SPWebPartConnection spwebPartConnection9 in list)
				{
					if (spwebPartConnection8 != spwebPartConnection9)
					{
						if (spwebPartConnection8.ConflictsWithConsumer(spwebPartConnection9))
						{
							this.SetConnectErrorMessageInternal(spwebPartConnection8.Consumer, WebPartPageResource.GetString("SPWebPartConnection_Duplicate", new object[]
							{
								spwebPartConnection8.ConsumerConnectionPoint.DisplayName,
								spwebPartConnection8.Consumer.DisplayTitle
							}));
							flag = true;
						}
						if (spwebPartConnection8.ConflictsWithProvider(spwebPartConnection9))
						{
							this.SetConnectErrorMessageInternal(spwebPartConnection8.Consumer, WebPartPageResource.GetString("SPWebPartConnection_Duplicate", new object[]
							{
								spwebPartConnection8.ProviderConnectionPoint.DisplayName,
								spwebPartConnection8.Provider.DisplayTitle
							}));
							flag = true;
						}
					}
				}
				if (!flag)
				{
					list3.Add(spwebPartConnection8);
				}
			}
			if (list3.Count > 1)
			{
				this.ThrowIfCyclePresent(list3);
			}
			this.SPStaticConnections.SetReadOnlyExceptionKey("SPStaticConnections");
			this.SPDynamicConnections.SetReadOnlyExceptionKey("SPDynamicConnections");
			return list3;
		}

		// Token: 0x0601D44B RID: 119883 RVA: 0x00A0553C File Offset: 0x00A0373C
		private void ThrowIfCyclePresent(List<SPWebPartConnection> finalSPConnectionsToActivate)
		{
			RuntimeConnectionCycleDetection runtimeConnectionCycleDetection = new RuntimeConnectionCycleDetection(finalSPConnectionsToActivate);
			runtimeConnectionCycleDetection.ThrowIfCyclePresent();
		}

		// Token: 0x0601D44C RID: 119884 RVA: 0x00A05558 File Offset: 0x00A03758
		private void SPConnectionsToActivateHelper(SPWebPartConnection spConnection, IDictionary spConnectionIDs, List<SPWebPartConnection> spConnectionsToActivate)
		{
			string id = spConnection.ID;
			if (string.IsNullOrEmpty(id))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoID"));
			}
			if (spConnectionIDs.Contains(id))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_DuplicateConnectionID", new object[] { id }));
			}
			spConnectionIDs.Add(id, null);
			if (spConnection.Deleted)
			{
				return;
			}
			if (!spConnection.IsEnabled)
			{
				return;
			}
			if (spConnection.IsCrossPageDisabled)
			{
				return;
			}
			WebPart provider = spConnection.Provider;
			if (provider == null)
			{
				if (spConnection.IsStatic)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoProvider", new object[] { spConnection.ProviderID }));
				}
				if (!spConnection.IsProviderStorageWebPart)
				{
					this.SPDisconnectWebParts(spConnection, true);
					return;
				}
				this.SPDisconnectWebParts(spConnection, false);
				return;
			}
			else
			{
				WebPart consumer = spConnection.Consumer;
				if (consumer == null)
				{
					if (spConnection.IsStatic)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartConnection_NoConsumer", new object[] { spConnection.ConsumerID }));
					}
					if (spConnection.IsProviderStorageWebPart)
					{
						this.SPDisconnectWebParts(spConnection, true);
						return;
					}
					this.SPDisconnectWebParts(spConnection, false);
					return;
				}
				else
				{
					if (provider is ProxyWebPart || consumer is ProxyWebPart)
					{
						return;
					}
					Control control = SPWebPartManager.ToControl(provider);
					Control control2 = SPWebPartManager.ToControl(consumer);
					bool flag = false;
					if (control2 is XsltListViewWebPart && spConnection.ConsumerConnectionPointID == "ListViewFilterConsumer_WPQ_")
					{
						spConnection.ConsumerConnectionPointID = "DFWP Filter Consumer ID";
						flag = true;
					}
					if (control is XsltListViewWebPart && spConnection.ProviderConnectionPointID == "ListViewRowProvider_WPQ_")
					{
						spConnection.ProviderConnectionPointID = "DFWP Row Provider ID";
						flag = true;
					}
					if (flag)
					{
						this.SPDisconnectWebParts(spConnection, true);
						this.SPConnectWebParts(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint, spConnection.Transformer, false);
					}
					if (control == control2)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_CantConnectToSelf"));
					}
					if (spConnection.ProviderConnectionPoint == null)
					{
						this.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_NoProviderConnectionPoint", new object[] { spConnection.ProviderConnectionPointID, provider.DisplayTitle }));
						return;
					}
					if (spConnection.ConsumerConnectionPoint == null)
					{
						this.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_NoConsumerConnectionPoint", new object[] { spConnection.ConsumerConnectionPointID, consumer.DisplayTitle }));
						return;
					}
					spConnectionsToActivate.Add(spConnection);
					return;
				}
			}
		}

		// Token: 0x0601D44D RID: 119885 RVA: 0x00A057AC File Offset: 0x00A039AC
		private WebPartConnection CreateAspConnection(SPWebPartConnection spConnection)
		{
			WebPartConnection webPartConnection = new WebPartConnection();
			webPartConnection.ID = spConnection.ID;
			webPartConnection.ProviderID = spConnection.ProviderID;
			webPartConnection.ConsumerID = spConnection.ConsumerID;
			webPartConnection.ProviderConnectionPointID = spConnection.ProviderConnectionPointID;
			webPartConnection.ConsumerConnectionPointID = spConnection.ConsumerConnectionPointID;
			if (spConnection.Transformer != null)
			{
				this.SetTransformer(webPartConnection, spConnection.Transformer);
			}
			this.SetIsShared(webPartConnection, this.Scope == PersonalizationScope.Shared);
			this.SetIsStatic(webPartConnection, false);
			return webPartConnection;
		}

		// Token: 0x0601D44E RID: 119886 RVA: 0x00A0582C File Offset: 0x00A03A2C
		public override WebPartConnection ConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
		{
			this.IsPlainAspConnectionCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, true);
			SPWebPartConnection spwebPartConnection = this.SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer);
			return this.GetAspConnection(spwebPartConnection);
		}

		// Token: 0x0601D44F RID: 119887 RVA: 0x00A0585F File Offset: 0x00A03A5F
		public SPWebPartConnection SPConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			return this.SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, null);
		}

		// Token: 0x0601D450 RID: 119888 RVA: 0x00A0586D File Offset: 0x00A03A6D
		public SPWebPartConnection SPConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
		{
			return this.SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, true);
		}

		// Token: 0x0601D451 RID: 119889 RVA: 0x00A05880 File Offset: 0x00A03A80
		internal SPWebPartConnection SPConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer, bool bCheck)
		{
			if (bCheck)
			{
				this.CanSPConnectWebPartsCore(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer, true);
			}
			if (this.SPDynamicConnections.IsReadOnly)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("SPWebPartManager_ConnectTooLate"));
			}
			WebPartConnectionsCancelEventArgs e = new WebPartConnectionsCancelEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
			this.OnWebPartsConnecting(e);
			if (e.Cancel)
			{
				return null;
			}
			Control control = SPWebPartManager.ToControl(provider);
			Control control2 = SPWebPartManager.ToControl(consumer);
			SPWebPartConnection spwebPartConnection = new SPWebPartConnection();
			spwebPartConnection.ID = this.CreateDynamicConnectionID();
			spwebPartConnection.ProviderID = control.ID;
			spwebPartConnection.ConsumerID = control2.ID;
			spwebPartConnection.ProviderConnectionPointID = providerConnectionPoint.ID;
			spwebPartConnection.ConsumerConnectionPointID = consumerConnectionPoint.ID;
			if (transformer != null)
			{
				this.SetTransformer(spwebPartConnection, transformer);
			}
			this.SetIsShared(spwebPartConnection, this.Scope == PersonalizationScope.Shared);
			this.SetIsStatic(spwebPartConnection, false);
			this.SPDynamicConnections.Add(spwebPartConnection);
			this.SetIsWebPartConnectionsDirty(true);
			if (this.IsPlainAspConnection(spwebPartConnection))
			{
				WebPartConnection webPartConnection = this.CreateAspConnection(spwebPartConnection);
				this.AspDynamicConnections.Add(webPartConnection);
			}
			this.m_hasDataChanged = true;
			bool flag = this.IsV2Interface(provider, providerConnectionPoint.ID);
			bool flag2 = this.IsV2Interface(consumer, consumerConnectionPoint.ID);
			if (flag || flag2)
			{
				this._v2ConnectionsLoaded = false;
			}
			this.OnWebPartsConnected(new WebPartConnectionsEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint));
			((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(spwebPartConnection.Provider);
			((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(spwebPartConnection.Consumer);
			return spwebPartConnection;
		}

		// Token: 0x0601D452 RID: 119890 RVA: 0x00A059F8 File Offset: 0x00A03BF8
		internal void SPDisconnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			SPWebPartConnection spconnection = this.GetSPConnection(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
			if (spconnection != null)
			{
				this.SPDisconnectWebParts(spconnection);
			}
		}

		// Token: 0x0601D453 RID: 119891 RVA: 0x00A05A1C File Offset: 0x00A03C1C
		protected override void DisconnectWebPart(WebPart webPart)
		{
			foreach (object obj in this.SPWebPartConnections)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
				if (spwebPartConnection.Provider == webPart || spwebPartConnection.Consumer == webPart)
				{
					this.SPDisconnectWebParts(spwebPartConnection);
				}
			}
		}

		// Token: 0x0601D454 RID: 119892 RVA: 0x00A05A88 File Offset: 0x00A03C88
		internal void DisconnectWebPartInternal(WebPart webPart)
		{
			this.DisconnectWebPart(webPart);
		}

		// Token: 0x0601D455 RID: 119893 RVA: 0x00A05A94 File Offset: 0x00A03C94
		public override void DisconnectWebParts(WebPartConnection connection)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			SPWebPartConnection spconnection = this.GetSPConnection(connection);
			if (spconnection != null)
			{
				this.SPDisconnectWebParts(spconnection);
			}
		}

		// Token: 0x0601D456 RID: 119894 RVA: 0x00A05AC1 File Offset: 0x00A03CC1
		public void SPDisconnectWebParts(SPWebPartConnection spConnection)
		{
			this.SPDisconnectWebParts(spConnection, true);
		}

		// Token: 0x0601D457 RID: 119895 RVA: 0x00A05ACC File Offset: 0x00A03CCC
		private void SPDisconnectWebParts(SPWebPartConnection spConnection, bool saveChanges)
		{
			base.Personalization.EnsureEnabled(true);
			if (spConnection == null)
			{
				throw new ArgumentNullException("spConnection");
			}
			WebPart provider = spConnection.Provider;
			ProviderConnectionPoint providerConnectionPoint = spConnection.ProviderConnectionPoint;
			WebPart consumer = spConnection.Consumer;
			ConsumerConnectionPoint consumerConnectionPoint = spConnection.ConsumerConnectionPoint;
			WebPartConnectionsCancelEventArgs e = new WebPartConnectionsCancelEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
			this.OnWebPartsDisconnecting(e);
			if (e.Cancel)
			{
				return;
			}
			if (consumer is XsltListViewWebPart && spConnection.Transformer is SPRowToParametersTransformer)
			{
				foreach (string text in ((SPRowToParametersTransformer)spConnection.Transformer).ConsumerFieldNames)
				{
					((XsltListViewWebPart)consumer).FilterOperations.Remove(text);
				}
			}
			WebPartConnectionsEventArgs e2 = new WebPartConnectionsEventArgs(provider, providerConnectionPoint, consumer, consumerConnectionPoint);
			foreach (object obj in this.SPStaticConnections)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
				if (spwebPartConnection == spConnection)
				{
					if (this.SPStaticConnections.IsReadOnly)
					{
						throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_DisconnectTooLate"));
					}
					if (this.SPConnectionDeleted(spwebPartConnection))
					{
						throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_AlreadyDisconnected"));
					}
					spwebPartConnection.Deleted = true;
					this.m_hasDataChanged = true;
					this.SetIsWebPartConnectionsDirty(true);
					if (saveChanges && spwebPartConnection.Provider != null && spwebPartConnection.Consumer != null)
					{
						((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(spwebPartConnection.Provider);
						((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(spwebPartConnection.Consumer);
					}
					this.OnWebPartsDisconnected(e2);
					return;
				}
			}
			foreach (object obj2 in this.SPDynamicConnections)
			{
				SPWebPartConnection spwebPartConnection2 = (SPWebPartConnection)obj2;
				if (spwebPartConnection2 == spConnection)
				{
					if (this.SPDynamicConnections.IsReadOnly)
					{
						throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_DisconnectTooLate"));
					}
					WebPartConnection webPartConnection = null;
					if (this.IsPlainAspConnection(spConnection))
					{
						webPartConnection = this.GetAspConnection(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint);
					}
					if (this.ShouldRemoveSPConnection(spwebPartConnection2))
					{
						this.SPDynamicConnections.Remove(spwebPartConnection2);
						if (webPartConnection != null)
						{
							this.AspDynamicConnections.Remove(webPartConnection);
						}
					}
					else
					{
						if (this.SPConnectionDeleted(spwebPartConnection2))
						{
							throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartManager_AlreadyDisconnected"));
						}
						this.DeleteSPConnection(spwebPartConnection2);
						if (webPartConnection != null)
						{
							this.DeleteAspConnection(webPartConnection);
						}
					}
					this.m_hasDataChanged = true;
					this.SetIsWebPartConnectionsDirty(true);
					if (saveChanges && spwebPartConnection2.Provider != null && spwebPartConnection2.Consumer != null)
					{
						((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(spwebPartConnection2.Provider);
						((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(spwebPartConnection2.Consumer);
					}
					this.OnWebPartsDisconnected(e2);
					return;
				}
			}
			throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_NoSPWebPartConnectionFound", new object[] { spConnection }));
		}

		// Token: 0x0601D458 RID: 119896 RVA: 0x00A05E10 File Offset: 0x00A04010
		private bool ShouldRemoveSPConnection(SPWebPartConnection spConnection)
		{
			return !spConnection.IsShared || this.Scope != PersonalizationScope.User;
		}

		// Token: 0x0601D459 RID: 119897 RVA: 0x00A05E28 File Offset: 0x00A04028
		private ICollection GetEnabledConnectionPoints(ICollection connectionPoints, WebPart webPart)
		{
			if (connectionPoints == null || webPart == null)
			{
				return null;
			}
			Control control = SPWebPartManager.ToControl(webPart);
			ArrayList arrayList = new ArrayList();
			foreach (object obj in connectionPoints)
			{
				ConnectionPoint connectionPoint = (ConnectionPoint)obj;
				if (connectionPoint.GetEnabled(control))
				{
					arrayList.Add(connectionPoint);
				}
			}
			return arrayList;
		}

		// Token: 0x0601D45A RID: 119898 RVA: 0x00A05EA0 File Offset: 0x00A040A0
		internal bool HasSPWebPartConnection(WebPart webPart)
		{
			SPWebPartConnectionCollection spwebPartConnectionCollection;
			if (WebPartDataOrigin.FromMarkup == this.m_webPartDataSet.DataOrigin)
			{
				spwebPartConnectionCollection = this.m_spDynamicConnections;
			}
			else
			{
				spwebPartConnectionCollection = this.SPWebPartConnections;
			}
			if (spwebPartConnectionCollection != null)
			{
				foreach (object obj in spwebPartConnectionCollection)
				{
					SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
					if (spwebPartConnection.ProviderID == webPart.ID || spwebPartConnection.ConsumerID == webPart.ID)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0601D45B RID: 119899 RVA: 0x00A05F40 File Offset: 0x00A04140
		internal ProviderConnectionPointCollection GetEnabledDirectProviderConnectionPoints(WebPart webPart)
		{
			ICollection enabledConnectionPoints = this.GetEnabledConnectionPoints(this.GetDirectProviderConnectionPoints(webPart), webPart);
			return new ProviderConnectionPointCollection(enabledConnectionPoints);
		}

		// Token: 0x0601D45C RID: 119900 RVA: 0x00A05F64 File Offset: 0x00A04164
		internal ConsumerConnectionPointCollection GetEnabledDirectConsumerConnectionPoints(WebPart webPart)
		{
			ICollection enabledConnectionPoints = this.GetEnabledConnectionPoints(this.GetDirectConsumerConnectionPoints(webPart), webPart);
			return new ConsumerConnectionPointCollection(enabledConnectionPoints);
		}

		// Token: 0x0601D45D RID: 119901 RVA: 0x00A05F88 File Offset: 0x00A04188
		internal ArrayList GetInterfaceGroups(WebPart webPart)
		{
			if (this._webPartInterfaceGroups == null)
			{
				this._webPartInterfaceGroups = new HybridDictionary();
			}
			if (!this._webPartInterfaceGroups.Contains(webPart))
			{
				ArrayList arrayList = null;
				if (webPart is WebPart)
				{
					ArrayList interfaceProperties = ((WebPart)webPart).Connector.InterfaceProperties;
					if (interfaceProperties != null && interfaceProperties.Count > 0)
					{
						foreach (object obj in interfaceProperties)
						{
							InterfaceProperties interfaceProperties2 = (InterfaceProperties)obj;
							interfaceProperties2.ValidateV2InterfaceProperties((WebPart)webPart);
							this.AddInterfacePropertiesToInterfaceGroups(interfaceProperties2, webPart, ref arrayList);
						}
					}
				}
				ProviderConnectionPointCollection enabledDirectProviderConnectionPoints = this.GetEnabledDirectProviderConnectionPoints(webPart);
				if (enabledDirectProviderConnectionPoints != null && enabledDirectProviderConnectionPoints.Count > 0)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					foreach (object obj2 in enabledDirectProviderConnectionPoints)
					{
						ProviderConnectionPoint providerConnectionPoint = (ProviderConnectionPoint)obj2;
						InterfaceProperties interfaceProperties3 = new InterfaceProperties(webPart, providerConnectionPoint);
						this.AddInterfacePropertiesToInterfaceGroups(interfaceProperties3, webPart, ref arrayList);
					}
				}
				ConsumerConnectionPointCollection enabledDirectConsumerConnectionPoints = this.GetEnabledDirectConsumerConnectionPoints(webPart);
				if (enabledDirectConsumerConnectionPoints != null && enabledDirectConsumerConnectionPoints.Count > 0)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					foreach (object obj3 in enabledDirectConsumerConnectionPoints)
					{
						ConsumerConnectionPoint consumerConnectionPoint = (ConsumerConnectionPoint)obj3;
						InterfaceProperties interfaceProperties4 = new InterfaceProperties(webPart, consumerConnectionPoint);
						this.AddInterfacePropertiesToInterfaceGroups(interfaceProperties4, webPart, ref arrayList);
					}
				}
				this._webPartInterfaceGroups.Add(webPart, arrayList);
			}
			return (ArrayList)this._webPartInterfaceGroups[webPart];
		}

		// Token: 0x0601D45E RID: 119902 RVA: 0x00A0614C File Offset: 0x00A0434C
		private void AddInterfacePropertiesToInterfaceGroups(InterfaceProperties interfaceProperties, WebPart webPart, ref ArrayList interfaceGroups)
		{
			if (interfaceGroups == null)
			{
				interfaceGroups = new ArrayList();
			}
			if (webPart is WebPart && interfaceProperties.IsV2Type)
			{
				interfaceProperties.ValidateV2InterfaceProperties((WebPart)webPart);
			}
			if (interfaceGroups.Count >= 12)
			{
				throw new ConnectionValidationException(webPart, WebPartPageResource.GetString("CommunicationMaxInterfaceLimitReached", new object[] { WebPart.GetEffectiveTitleUnencoded(webPart) }), true);
			}
			foreach (object obj in interfaceGroups)
			{
				InterfaceGroup interfaceGroup = (InterfaceGroup)obj;
				if (interfaceGroup.InterfaceProperties.InterfaceName == interfaceProperties.InterfaceName)
				{
					throw new ConnectionValidationException(webPart, WebPartPageResource.GetString("CommunicationDuplicateInterfaceName", new object[]
					{
						interfaceProperties.InterfaceName,
						WebPart.GetEffectiveTitleUnencoded(webPart)
					}), true);
				}
			}
			InterfaceGroup interfaceGroup2 = new InterfaceGroup(interfaceProperties);
			interfaceGroups.Add(interfaceGroup2);
		}

		// Token: 0x0601D45F RID: 119903 RVA: 0x00A0624C File Offset: 0x00A0444C
		public override ProviderConnectionPointCollection GetProviderConnectionPoints(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (this.m_providerConnectionPointsCache == null)
			{
				this.m_providerConnectionPointsCache = new HybridDictionary();
			}
			if (!this.m_providerConnectionPointsCache.Contains(webPart))
			{
				ProviderConnectionPointCollection providerConnectionPointCollection = null;
				if (webPart is WebPart)
				{
					ArrayList arrayList = new ArrayList();
					ProviderConnectionPointCollection providerConnectionPointsOnConnectionAgent = ((WebPart)webPart).ProviderConnectionPointsOnConnectionAgent;
					if (providerConnectionPointsOnConnectionAgent != null && providerConnectionPointsOnConnectionAgent.Count > 0)
					{
						foreach (object obj in providerConnectionPointsOnConnectionAgent)
						{
							ProviderConnectionPoint providerConnectionPoint = (ProviderConnectionPoint)obj;
							arrayList.Add(providerConnectionPoint);
						}
					}
					ProviderConnectionPointCollection directProviderConnectionPoints = this.GetDirectProviderConnectionPoints(webPart);
					if (directProviderConnectionPoints != null && directProviderConnectionPoints.Count > 0)
					{
						foreach (object obj2 in directProviderConnectionPoints)
						{
							ProviderConnectionPoint providerConnectionPoint2 = (ProviderConnectionPoint)obj2;
							arrayList.Add(providerConnectionPoint2);
						}
					}
					providerConnectionPointCollection = new ProviderConnectionPointCollection(arrayList);
				}
				else if (webPart != null)
				{
					providerConnectionPointCollection = this.GetDirectProviderConnectionPoints(webPart);
				}
				this.m_providerConnectionPointsCache.Add(webPart, providerConnectionPointCollection);
			}
			return (ProviderConnectionPointCollection)this.m_providerConnectionPointsCache[webPart];
		}

		// Token: 0x0601D460 RID: 119904 RVA: 0x00A0639C File Offset: 0x00A0459C
		internal ProviderConnectionPointCollection GetDirectProviderConnectionPoints(WebPart webPart)
		{
			if (webPart == null)
			{
				return null;
			}
			return base.GetProviderConnectionPoints(webPart);
		}

		// Token: 0x0601D461 RID: 119905 RVA: 0x00A063AC File Offset: 0x00A045AC
		public override ConsumerConnectionPointCollection GetConsumerConnectionPoints(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (this.m_consumerConnectionPointsCache == null)
			{
				this.m_consumerConnectionPointsCache = new HybridDictionary();
			}
			if (!this.m_consumerConnectionPointsCache.Contains(webPart))
			{
				ConsumerConnectionPointCollection consumerConnectionPointCollection = null;
				if (webPart is WebPart)
				{
					ArrayList arrayList = new ArrayList();
					ConsumerConnectionPointCollection consumerConnectionPointsOnConnectionAgent = ((WebPart)webPart).ConsumerConnectionPointsOnConnectionAgent;
					if (consumerConnectionPointsOnConnectionAgent != null && consumerConnectionPointsOnConnectionAgent.Count > 0)
					{
						foreach (object obj in consumerConnectionPointsOnConnectionAgent)
						{
							ConsumerConnectionPoint consumerConnectionPoint = (ConsumerConnectionPoint)obj;
							arrayList.Add(consumerConnectionPoint);
						}
					}
					ConsumerConnectionPointCollection directConsumerConnectionPoints = this.GetDirectConsumerConnectionPoints(webPart);
					if (directConsumerConnectionPoints != null && directConsumerConnectionPoints.Count > 0)
					{
						foreach (object obj2 in directConsumerConnectionPoints)
						{
							ConsumerConnectionPoint consumerConnectionPoint2 = (ConsumerConnectionPoint)obj2;
							arrayList.Add(consumerConnectionPoint2);
						}
					}
					consumerConnectionPointCollection = new ConsumerConnectionPointCollection(arrayList);
				}
				else if (webPart != null)
				{
					consumerConnectionPointCollection = this.GetDirectConsumerConnectionPoints(webPart);
				}
				this.m_consumerConnectionPointsCache.Add(webPart, consumerConnectionPointCollection);
			}
			return (ConsumerConnectionPointCollection)this.m_consumerConnectionPointsCache[webPart];
		}

		// Token: 0x0601D462 RID: 119906 RVA: 0x00A064FC File Offset: 0x00A046FC
		internal ConsumerConnectionPointCollection GetDirectConsumerConnectionPoints(WebPart webPart)
		{
			if (webPart == null)
			{
				return null;
			}
			return base.GetConsumerConnectionPoints(webPart);
		}

		// Token: 0x0601D463 RID: 119907 RVA: 0x00A0650C File Offset: 0x00A0470C
		internal bool IsV2Interface(WebPart webPart, string ConnectionPointID)
		{
			if (webPart is WebPart && ((WebPart)webPart).InterfaceProperties != null && ((WebPart)webPart).InterfaceProperties.Count > 0)
			{
				foreach (object obj in ((WebPart)webPart).InterfaceProperties)
				{
					InterfaceProperties interfaceProperties = (InterfaceProperties)obj;
					if (interfaceProperties.InterfaceName == ConnectionPointID)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0601D464 RID: 119908 RVA: 0x00A065A0 File Offset: 0x00A047A0
		internal bool IsAspInterface(WebPart webPart, string ConnectionPointID)
		{
			ProviderConnectionPointCollection directProviderConnectionPoints = this.GetDirectProviderConnectionPoints(webPart);
			ConsumerConnectionPointCollection directConsumerConnectionPoints = this.GetDirectConsumerConnectionPoints(webPart);
			return (directProviderConnectionPoints != null && directProviderConnectionPoints.Count > 0 && directProviderConnectionPoints[ConnectionPointID] != null) || (directConsumerConnectionPoints != null && directConsumerConnectionPoints.Count > 0 && directConsumerConnectionPoints[ConnectionPointID] != null);
		}

		// Token: 0x0601D465 RID: 119909 RVA: 0x00A065EC File Offset: 0x00A047EC
		internal SPWebPartConnection GetSPConnection(string providerID, string providerConnectionPointID, string consumerID, string consumerConnectionPointID)
		{
			if (string.IsNullOrEmpty(providerID) || string.IsNullOrEmpty(providerConnectionPointID) || string.IsNullOrEmpty(consumerID) || string.IsNullOrEmpty(consumerConnectionPointID))
			{
				return null;
			}
			foreach (object obj in this.SPWebPartConnections)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
				if (spwebPartConnection.ProviderID == providerID && spwebPartConnection.ProviderConnectionPointID == providerConnectionPointID && spwebPartConnection.ConsumerID == consumerID && spwebPartConnection.ConsumerConnectionPointID == consumerConnectionPointID)
				{
					return spwebPartConnection;
				}
			}
			return null;
		}

		// Token: 0x0601D466 RID: 119910 RVA: 0x00A066A4 File Offset: 0x00A048A4
		internal SPWebPartConnection GetSPConnection(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			if (provider == null || providerConnectionPoint == null || consumer == null || consumerConnectionPoint == null)
			{
				return null;
			}
			return this.GetSPConnection(provider.ID, providerConnectionPoint.ID, consumer.ID, consumerConnectionPoint.ID);
		}

		// Token: 0x0601D467 RID: 119911 RVA: 0x00A066D4 File Offset: 0x00A048D4
		internal SPWebPartConnection GetSPConnection(WebPartConnection connection)
		{
			if (connection == null)
			{
				return null;
			}
			return this.GetSPConnection(connection.Provider, connection.ProviderConnectionPoint, connection.Consumer, connection.ConsumerConnectionPoint);
		}

		// Token: 0x0601D468 RID: 119912 RVA: 0x00A066FC File Offset: 0x00A048FC
		internal WebPartConnection GetAspConnection(string providerID, string providerConnectionPointID, string consumerID, string consumerConnectionPointID)
		{
			if (string.IsNullOrEmpty(providerID) || string.IsNullOrEmpty(providerConnectionPointID) || string.IsNullOrEmpty(consumerID) || string.IsNullOrEmpty(consumerConnectionPointID))
			{
				return null;
			}
			foreach (object obj in this.AspConnections)
			{
				WebPartConnection webPartConnection = (WebPartConnection)obj;
				if (webPartConnection.ProviderID == providerID && webPartConnection.ProviderConnectionPointID == providerConnectionPointID && webPartConnection.ConsumerID == consumerID && webPartConnection.ConsumerConnectionPointID == consumerConnectionPointID)
				{
					return webPartConnection;
				}
			}
			return null;
		}

		// Token: 0x0601D469 RID: 119913 RVA: 0x00A067B4 File Offset: 0x00A049B4
		internal WebPartConnection GetAspConnection(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			if (provider == null || providerConnectionPoint == null || consumer == null || consumerConnectionPoint == null)
			{
				return null;
			}
			return this.GetAspConnection(provider.ID, providerConnectionPoint.ID, consumer.ID, consumerConnectionPoint.ID);
		}

		// Token: 0x0601D46A RID: 119914 RVA: 0x00A067E4 File Offset: 0x00A049E4
		internal WebPartConnection GetAspConnection(SPWebPartConnection spConnection)
		{
			if (spConnection == null)
			{
				return null;
			}
			return this.GetAspConnection(spConnection.Provider, spConnection.ProviderConnectionPoint, spConnection.Consumer, spConnection.ConsumerConnectionPoint);
		}

		// Token: 0x0601D46B RID: 119915 RVA: 0x00A0680C File Offset: 0x00A04A0C
		protected override void ActivateConnections()
		{
			using (new SPMonitoredScope("Activate web part connections", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				if (base.StaticConnections.Count > 0)
				{
					throw new ArgumentException(WebPartPageResource.GetString("SPWebPartManager_NoStaticConnectionsAllowed"));
				}
				if (this.Web.AllowP2P)
				{
					if (this.InDesignMode)
					{
						this.CreateConnectionDesigner();
					}
					foreach (SPWebPartConnection spwebPartConnection in this.SPConnectionsToActivate())
					{
						spwebPartConnection.Activate();
					}
				}
				this.ActivateV2ConnectionsAndSharePointDataFetch();
				if (this.Web.AllowP2P)
				{
					this.RegisterConnectionScriptAndFormFields();
					if (!string.IsNullOrEmpty(this.ErrorMessage))
					{
						ScriptBuilder scriptBuilder = new ScriptBuilder(false);
						scriptBuilder.AddStatement("alert('" + Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(this.ErrorMessage) + "');");
						SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPWebPartManager), "ErrorMsgAlert", scriptBuilder.ScriptText);
					}
				}
			}
		}

		// Token: 0x0601D46C RID: 119916 RVA: 0x00A06944 File Offset: 0x00A04B44
		internal void ActivateConnectionsOnDemand()
		{
			this.ActivateConnections();
		}

		// Token: 0x0601D46D RID: 119917 RVA: 0x00A0694C File Offset: 0x00A04B4C
		internal void AddTextBlock(string text)
		{
			if (this.m_textBlocks == null)
			{
				this.m_textBlocks = new StringBuilder();
			}
			this.m_textBlocks.Append(text);
		}

		// Token: 0x0601D46E RID: 119918 RVA: 0x00A06970 File Offset: 0x00A04B70
		private void RegisterConnectionScriptAndFormFields()
		{
			if (this.ConnectionDesigner != null && this.InDesignMode && !this.DownLevelRender && !this.DisableConnectionsMenus)
			{
				try
				{
					this.ConnectionDesigner.RegisterScriptAndFormFields();
				}
				catch (ConnectionFailedException ex)
				{
					this.RegisterConnectionFailedScript(ex.Message);
				}
				catch (ConnectionValidationException ex2)
				{
					this.ConnectionDesigner.ErrorConnectionsDesign(ex2.Part, ex2.Message, ex2.DisableMenus);
				}
			}
		}

		// Token: 0x0601D46F RID: 119919 RVA: 0x00A069F8 File Offset: 0x00A04BF8
		[SharePointPermission(SecurityAction.Assert, Unrestricted = true)]
		private void CreateWebPartsFromRowSetData(bool onlyInitializeClosedWebParts)
		{
			List<WebPart> list = null;
			SafeControls safeControls = null;
			bool flag = false;
			if (this.m_webPartDataSet.Count < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (this.m_registeredWebParts == null && this.m_webPartDataSet.Count > 0)
			{
				this.m_registeredWebParts = new HybridDictionary(this.m_webPartDataSet.Count);
				this.m_registeredWebPartIds = new HybridDictionary(this.m_webPartDataSet.Count);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(WebPartNameTable.GlobalNameTable());
			SPWebPartManager.ShouldValidateWebPartProperties = false;
			bool flag2 = null != HttpContext.Current;
			bool flag3 = false;
			if (flag2)
			{
				this.SetupExplicitStorageKey();
				flag3 = this.ExplicitStorageKey != Guid.Empty;
			}
			this.m_closedWebPartCount = 0;
			this.m_uninitalizedClosedWebParts = false;
			string @string = SPResource.GetString("SPAddWebPartWithError", new object[0]);
			this.m_webPartDataSet.Index = 0;
			while (this.m_webPartDataSet.Index < this.m_webPartDataSet.Count)
			{
				if (!flag3 || !(this.m_webPartDataSet.StorageKey != this.ExplicitStorageKey))
				{
					bool flag4 = false;
					if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
					{
						flag4 = !((WebPartResultSet)this.m_webPartDataSet).IsIncluded;
						if (!flag4 && onlyInitializeClosedWebParts)
						{
							goto IL_0C77;
						}
					}
					WebPartType webPartType = this.m_webPartDataSet.WebPartType;
					if (webPartType != WebPartType.Shared)
					{
						this.m_personalizationCount++;
					}
					if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase && flag4 && this.m_onPage && !onlyInitializeClosedWebParts)
					{
						this.m_closedWebPartCount++;
						this.m_uninitalizedClosedWebParts = true;
					}
					else
					{
						WebPart webPart = null;
						Guid guid = Guid.Empty;
						using (new SPMonitoredScope(@string, TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
						{
							new SPSqlQueryCounter(),
							new SPRequestUsageCounter()
						}))
						{
							Type type = null;
							if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
							{
								guid = ((WebPartResultSet)this.m_webPartDataSet).WebPartTypeID;
							}
							string source = this.m_webPartDataSet.Source;
							if (!string.IsNullOrEmpty(source))
							{
								try
								{
									if (safeControls == null && !this.m_disableSafeControlsCheck)
									{
										safeControls = this.Web.SafeControls;
									}
									SPWebPartManager.ShouldValidateWebPartProperties = true;
									webPart = this.CompressWebPartNoSave(flag4);
									if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
									{
										type = webPart.GetType();
										webPart = this.FixupListWebParts(webPart, type, flag4);
									}
									else if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup && webPart != null)
									{
										WebPartMarkupDataSet webPartMarkupDataSet = this.m_webPartDataSet as WebPartMarkupDataSet;
										if (webPartMarkupDataSet != null && webPart is IListWebPart)
										{
											IListWebPart listWebPart = (IListWebPart)webPart;
											if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.ListName) && !string.IsNullOrEmpty(webPartMarkupDataSet.ListName))
											{
												Guid empty = Guid.Empty;
												if (SPUtility.TryParseGuid(webPartMarkupDataSet.ListName, out empty))
												{
													listWebPart.ListId = empty;
												}
												else
												{
													ULS.SendTraceTag(926444653U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Failed to convert the list name {0} to a Guid. When creating an IListWebPart from markup, the ListName must be the SPList Id Guid in string format. This conversion failure will be ignored and operation will continue. This web part will not have a SPList association", new object[] { webPartMarkupDataSet.ListName });
												}
											}
											if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.Type) && -1 != webPartMarkupDataSet.Type)
											{
												listWebPart.PageType = (PAGETYPE)webPartMarkupDataSet.Type;
											}
											if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.Flags) && -1 != webPartMarkupDataSet.Flags)
											{
												listWebPart.ViewFlags = (SPViewFlags)webPartMarkupDataSet.Flags;
											}
											if (!webPartMarkupDataSet.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.BaseViewId) && -1 != webPartMarkupDataSet.BaseViewId)
											{
												listWebPart.ViewId = webPartMarkupDataSet.BaseViewId;
											}
										}
									}
									if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup && webPart != null)
									{
										IPersonalizable personalizable = webPart as IPersonalizable;
										SPUserCodeWebPart spuserCodeWebPart = webPart as SPUserCodeWebPart;
										if (personalizable != null || spuserCodeWebPart != null || EffectiveWebPartType.AspNet == SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Store) || this.m_web.IsMultilingual)
										{
											if (this.m_wpm == null)
											{
												try
												{
													this.m_wpm = this.m_web.GetLimitedWebPartManager(this.m_initialState.PageUrl.ToString(), PersonalizationScope.Shared);
												}
												catch
												{
												}
											}
											WebPart webPart2;
											if (this.m_wpm != null && this.m_wpm.WebParts.TryGetWebPart(this.m_webPartDataSet.StorageKey, out webPart2) && WebPartTypeInfo.GetWebPartTypeInfo(webPart).WebPartTypeId == WebPartTypeInfo.GetWebPartTypeInfo(webPart2).WebPartTypeId)
											{
												SPWebPartManager.TransferNonMarkupProperties(this.m_wpm.WebPartManager, webPart2, this, webPart);
											}
										}
									}
									SPWebPartManager.ShouldValidateWebPartProperties = false;
									if (WebPartType.Personalized == webPartType)
									{
										WebPartResultSet webPartResultSet = this.m_webPartDataSet as WebPartResultSet;
										type = safeControls.GetTypeFromGuid(this.Web.IsAppWeb, guid, webPartResultSet.SolutionId, webPartResultSet.SolutionWebId, webPartResultSet.AssemblyFullName, webPartResultSet.TypeFullName, true);
										BinaryWebPartDeserializer binaryWebPartDeserializer = BinaryWebPartDeserializer.CreateBinaryDeserializer(this, new SPSerializationBinder(this), xmlNamespaceManager, guid, webPartResultSet.AssemblyFullName, webPartResultSet.TypeFullName, webPartResultSet.SolutionId, webPartResultSet.SolutionHash, webPartResultSet.SolutionValidatorsHash, webPartResultSet.SolutionValidationErrorUrl, webPartResultSet.SolutionValidationErrorMessage, webPartResultSet.PerUserProperties, webPartResultSet.AllUsersProperties, webPartResultSet.ID, webPartResultSet.Links, null, type, this.Web, null, BinaryWebPartDeserializerFlag.None, new Guid?(webPartResultSet.StorageKey), webPartResultSet.PropertyResources);
										webPart = binaryWebPartDeserializer.Deserialize();
										webPart = this.FixupListWebParts(webPart, type, flag4);
									}
									else if (!string.IsNullOrEmpty(this.m_webPartDataSet.ID))
									{
										webPart.ID = this.m_webPartDataSet.ID;
									}
								}
								catch (Exception ex)
								{
									if (webPart == null)
									{
										SourceContent sourceContent = null;
										SourceContent contentFromSource = SourceContent.GetContentFromSource(new StringReader(source));
										string text = null;
										if (this.m_webPartDataSet is WebPartMarkupDataSet)
										{
											sourceContent = contentFromSource;
											text = ((WebPartMarkupDataSet)this.m_webPartDataSet).AllRegisterDirectives;
										}
										else
										{
											if (contentFromSource.SrcType == "BADMARKUP")
											{
												try
												{
													sourceContent = this.GetOriginalSourceContentFromBadMarkup(contentFromSource, out text);
													goto IL_05B5;
												}
												catch (Exception ex2)
												{
													webPart = new ErrorWebPart(this, null, ex2, !flag4);
													webPart.ID = this.m_webPartDataSet.ID;
													goto IL_05B5;
												}
											}
											sourceContent = contentFromSource;
										}
										IL_05B5:
										if (webPart == null)
										{
											webPart = new ErrorWebPart(this, type, ex, !flag4, sourceContent, text);
											webPart.ID = this.m_webPartDataSet.ID;
										}
									}
								}
								this.ThrowIfPartIsNull(webPart);
								this.CompressedWebPartsToSave.Add(new SPWebPartManager.CompressedWebPart(webPart, this.m_webPartDataSet.Index));
							}
							else
							{
								try
								{
									if (this.m_webPartDataSet is WebPartResultSet)
									{
										WebPartResultSet webPartResultSet2 = this.m_webPartDataSet as WebPartResultSet;
										if (safeControls == null)
										{
											safeControls = this.Web.SafeControls;
										}
										type = safeControls.GetTypeFromGuid(this.Web.IsAppWeb, guid, webPartResultSet2.SolutionId, webPartResultSet2.SolutionWebId, webPartResultSet2.AssemblyFullName, webPartResultSet2.TypeFullName, true);
										BinaryWebPartDeserializer binaryWebPartDeserializer2 = BinaryWebPartDeserializer.CreateBinaryDeserializer(this, new SPSerializationBinder(this), xmlNamespaceManager, guid, webPartResultSet2.AssemblyFullName, webPartResultSet2.TypeFullName, webPartResultSet2.SolutionId, webPartResultSet2.SolutionHash, webPartResultSet2.SolutionValidatorsHash, webPartResultSet2.SolutionValidationErrorUrl, webPartResultSet2.SolutionValidationErrorMessage, webPartResultSet2.PerUserProperties, webPartResultSet2.AllUsersProperties, webPartResultSet2.ID, webPartResultSet2.Links, null, type, this.Web, null, BinaryWebPartDeserializerFlag.None, new Guid?(webPartResultSet2.StorageKey), webPartResultSet2.PropertyResources);
										webPart = binaryWebPartDeserializer2.Deserialize();
										if (!SPWebPartManager.IsValidMetrics(webPart.Width) || !SPWebPartManager.IsValidMetrics(webPart.Height))
										{
											webPart = null;
											throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyHeightWidthInvalidUnitType"));
										}
										if (!(webPart is SPUserCodeWebPart))
										{
											Guid webPartTypeID = SPWebPartReflectionHelper.GetWebPartTypeID(webPart.GetType());
											if (guid != webPartTypeID)
											{
												string text2 = webPartResultSet2.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture);
												string string2 = WebPartPageResource.GetString("UpgradedWebPartEventMsg", new object[]
												{
													(null != this.FullUrl) ? this.FullUrl.ToString() : string.Empty,
													type.AssemblyQualifiedName,
													text2,
													guid,
													webPartTypeID
												});
												ULSEvent.eventULS2122.Send(string2);
												WebPartTypeInfo webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
												this.Web.Request.UpdateWebPartTypeId(this.Web.Url, text2, webPartTypeInfo.TpWebPartTypeId, webPartTypeInfo.TpAssembly, webPartTypeInfo.TpClass, webPartTypeInfo.TpSolutionId, webPartTypeInfo.TpSolutionWebId);
											}
										}
									}
								}
								catch (Exception ex3)
								{
									if (webPart == null)
									{
										webPart = new ErrorWebPart(this, type, ex3, false);
										webPart.ID = this.m_webPartDataSet.ID;
										if (type == null && source == null)
										{
											((ErrorWebPart)webPart).FatalError = true;
											((ErrorWebPart)webPart).ErrorType = ErrorType.Unsafe;
										}
										else if (type != null && string.IsNullOrEmpty(source))
										{
											try
											{
												WebPartResultSet webPartResultSet3 = this.m_webPartDataSet as WebPartResultSet;
												int num = BinaryWebPartSerializer.SerializationVersion(webPartResultSet3.PerUserProperties, webPartResultSet3.AllUsersProperties);
												if (1 == num)
												{
													XmlReader xmlReader = new CompressedXmlReader(xmlNamespaceManager, webPartResultSet3.PerUserProperties, webPartResultSet3.AllUsersProperties);
													if (xmlReader.MoveToContent() != XmlNodeType.None)
													{
														XmlDocument xmlDocument = new XmlDocument();
														xmlDocument.Load(xmlReader);
														webPart = new ErrorWebPart(this, type, ex3, false, WebPartPageResource.GetString("CannotDeserialize"), xmlDocument.OuterXml, null, null);
														webPart.ID = this.m_webPartDataSet.ID;
													}
												}
											}
											catch
											{
												webPart = new ErrorWebPart(this, type, ex3, false, WebPartPageResource.GetString("CannotDeserialize"));
												webPart.ID = this.m_webPartDataSet.ID;
												((ErrorWebPart)webPart).FatalError = true;
												((ErrorWebPart)webPart).ErrorType = ErrorType.Deserialize;
											}
										}
										if (!flag4)
										{
											((ErrorWebPart)webPart).LogError();
										}
									}
								}
								this.ThrowIfPartIsNull(webPart);
							}
							this.RegisterWebPart(webPart, true);
							WebPart webPart3 = webPart as WebPart;
							try
							{
								WSSProps.SetIgnoreLayoutLocked(webPart, true, this.AttachedProperties);
								if (string.IsNullOrEmpty(source) && this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
								{
									webPart = this.FixupListWebParts(webPart, type, flag4);
								}
								WSSProps.SetStorageKeyInternal(webPart, this.m_webPartDataSet.StorageKey, this.AttachedProperties);
								this.SetSPWebPartType(webPart, webPartType);
								if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
								{
									WebPartResultSet webPartResultSet4 = this.m_webPartDataSet as WebPartResultSet;
									this.SetIsClosed(webPart, flag4, false);
									if (webPart3 != null)
									{
										webPart3.Version = webPartResultSet4.Version;
										webPart3.PartCacheUpdate(this, webPartResultSet4.AllUsersCache, webPartResultSet4.PerUserCache);
									}
									webPart.ChromeState = WebPart.ConvertToAspPartChromeState(webPartResultSet4.FrameState);
								}
								string text3 = this.MapToValidZoneID(this.m_webPartDataSet.ZoneId);
								this.SetZoneID(webPart, text3, false);
								this.SetZoneIndex(webPart, (this.m_webPartDataSet.PartOrder < 0) ? 0 : this.m_webPartDataSet.PartOrder);
							}
							finally
							{
								WSSProps.SetIgnoreLayoutLocked(webPart, false, this.AttachedProperties);
							}
							WSSProps.SetIgnoreLayoutLocked(webPart, false, this.AttachedProperties);
							if (!(webPart is ErrorWebPart))
							{
								EffectedProperties isDirty = WSSProps.GetIsDirty(webPart, this.AttachedProperties);
								if (isDirty != EffectedProperties.None)
								{
									if (list == null)
									{
										list = new List<WebPart>(2);
									}
									list.Add(webPart);
								}
							}
							if (this.m_limitedWebPartManager != null)
							{
								this.m_limitedWebPartManager.WebParts.Add(webPart);
							}
							else if (this.m_onPage && flag2 && !flag4 && (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase || this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromRemoteRender))
							{
								this.AddDynamicWebPart(webPart);
								if (webPart.Zone == null && !webPart.IsClosed)
								{
									string text4 = string.Empty;
									if (this.m_initialState != null && null != this.m_initialState.PageUrl)
									{
										text4 = this.m_initialState.PageUrl.ToString();
									}
									ULS.SendTraceTag(275864U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", new object[] { string.Concat(new object[]
									{
										"Orphaned WebPart. WebPartId: ",
										webPart.ID,
										" StorageKey: ",
										this.m_webPartDataSet.StorageKey,
										" ZoneID: ",
										this.m_webPartDataSet.ZoneId,
										" PageUrl: ",
										text4,
										" DataOrigin: ",
										this.m_webPartDataSet.DataOrigin.ToString()
									}) });
									flag = true;
								}
							}
							SPMonitoredScope.Current.Name = (string.IsNullOrEmpty(webPart.Title) ? webPart.GetType().Name : webPart.Title);
						}
					}
				}
				IL_0C77:
				this.m_webPartDataSet.Index++;
			}
			if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
			{
				this.ParseConnectionData();
			}
			if (this.m_wpm != null)
			{
				this.m_wpm.Dispose();
				this.m_wpm = null;
			}
			xmlNamespaceManager = null;
			if (this.m_compressedWebPartsToSave != null)
			{
				foreach (SPWebPartManager.CompressedWebPart compressedWebPart in this.CompressedWebPartsToSave)
				{
					WebPart part = compressedWebPart.m_part;
					this.m_webPartDataSet.Index = compressedWebPart.m_index;
					this.SaveCompressedWebPart(part);
				}
				this.m_compressedWebPartsToSave = null;
			}
			SPWebPartManager.ShouldValidateWebPartProperties = true;
			this.m_partsCreated = true;
			if (this._documentDesigner != null)
			{
				this._documentDesigner.Destroy();
				this._documentDesigner = null;
			}
			if (this.HasPersonalizedParts)
			{
				this.SetPersonalizationScope(PersonalizationScope.User);
				((SPWebPartPersonalization)base.Personalization).SetScope(this.m_personalizationScope);
			}
			if (flag && base.Zones != null && base.Zones.Count > 0)
			{
				WebPartZoneBase webPartZoneBase = null;
				for (int i = base.Zones.Count - 1; i >= 0; i--)
				{
					WebPartZoneBase webPartZoneBase2 = base.Zones[i];
					if (!this.IsWikiWebpartZone(webPartZoneBase2))
					{
						webPartZoneBase = webPartZoneBase2;
						break;
					}
				}
				if (webPartZoneBase != null)
				{
					int num2 = -1;
					foreach (object obj in webPartZoneBase.WebParts)
					{
						WebPart webPart4 = (WebPart)obj;
						if (webPart4.ZoneIndex > num2)
						{
							num2 = webPart4.ZoneIndex;
						}
					}
					foreach (object obj2 in base.WebParts)
					{
						WebPart webPart5 = (WebPart)obj2;
						if (webPart5.Zone == null && !webPart5.IsClosed)
						{
							this.RemoveWebPartFromControlCollection(webPart5);
							this.SetZoneID(webPart5, webPartZoneBase.ID, false);
							num2++;
							this.SetZoneIndex(webPart5, num2);
							this.AddDynamicWebPart(webPart5);
						}
					}
				}
			}
			if (list != null)
			{
				bool flag5 = (PersonalizationScope.Shared == this.Scope && this.CanCustomizePages) || (this.Scope == PersonalizationScope.User && this.CanPersonalizeWebParts);
				if (flag5 || PersonalizationScope.Shared == this.Scope)
				{
					foreach (WebPart webPart6 in list)
					{
						try
						{
							if (PersonalizationScope.Shared == this.Scope)
							{
								SPLayoutProperties splayoutProperties = new SPLayoutProperties(this, webPart6);
								this.SaveChanges(splayoutProperties, true, true);
							}
							else if (flag5)
							{
								EffectedProperties isDirty2 = WSSProps.GetIsDirty(webPart6, this.AttachedProperties);
								if (SPWebPartManager.GetSPWebPartType(webPart6) == WebPartType.OnlyForMe || (SPWebPartManager.GetSPWebPartType(webPart6) == WebPartType.Personalized && (EffectedProperties.User == isDirty2 || EffectedProperties.All == isDirty2)))
								{
									WebPart webPart7 = this.ThrowIfInvalidStorageKey(WSSProps.GetStorageKey(webPart6, this.AttachedProperties));
									SPLayoutProperties splayoutProperties2 = new SPLayoutProperties(this, webPart7);
									this.SaveChangesInternal(splayoutProperties2, false, true);
								}
							}
						}
						catch
						{
						}
						finally
						{
							WSSProps.SetIsDirty(webPart6, EffectedProperties.None, this.AttachedProperties);
						}
					}
				}
				list = null;
			}
			if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase && !onlyInitializeClosedWebParts)
			{
				this.LoadConnectionsState();
			}
			if (this.m_onPage && this.WebPartZones.Count > 0 && this.m_initialState.Count - this.m_closedWebPartCount > Utility.ConfigSettings.MaxZoneParts)
			{
				string string3 = WebPartPageResource.GetString("TooManyWebParts");
				ULSEvent.eventULS7049.Send(this.FullUrl.ToString(), string3);
				throw new MaxZonePartsExceededException(string3);
			}
		}

		// Token: 0x0601D470 RID: 119920 RVA: 0x00A07B70 File Offset: 0x00A05D70
		internal void ThrowIfPartIsNull(WebPart part)
		{
			if (part == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("UnexpectedError"));
			}
		}

		// Token: 0x0601D471 RID: 119921 RVA: 0x00A07B88 File Offset: 0x00A05D88
		private bool MatchesValidSharepointAssemblyVersion(AssemblyName assembly)
		{
			foreach (AssemblyName assemblyName in SPWebPartManager.SharepointAssemblyNames)
			{
				if (assemblyName.Version.Equals(assembly.Version))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601D472 RID: 119922 RVA: 0x00A07BC8 File Offset: 0x00A05DC8
		private void ParseConnectionData()
		{
			bool flag = true;
			int num = 1 + this.m_connectionDataList.GetUpperBound(1);
			if (num == 0)
			{
				return;
			}
			if (this._documentDesigner == null)
			{
				this._documentDesigner = ((WebPartMarkupDataSet)this.m_webPartDataSet).documentDesigner;
			}
			RegisterDirectiveManager registerDirectiveManager = this._documentDesigner.GetRegisterDirectiveManager();
			string text = null;
			bool flag2 = false;
			string fullName = typeof(WebPart).Assembly.FullName;
			AssemblyName assemblyName = new AssemblyName(Assembly.GetExecutingAssembly().FullName);
			foreach (object obj in registerDirectiveManager.AllDirectives)
			{
				RegisterDirective registerDirective = (RegisterDirective)obj;
				try
				{
					AssemblyName assemblyName2 = new AssemblyName(registerDirective.Assembly);
					if (!registerDirective.IsImplicit && registerDirective.IsCustomControl && string.Compare(assemblyName2.Name, assemblyName.Name, true, CultureInfo.InvariantCulture) == 0 && this.MatchesValidSharepointAssemblyVersion(assemblyName2) && assemblyName2.CultureInfo.Equals(assemblyName.CultureInfo) && string.Compare(BitConverter.ToString(assemblyName2.GetPublicKeyToken()), BitConverter.ToString(assemblyName.GetPublicKeyToken()), true, CultureInfo.InvariantCulture) == 0 && string.Compare(registerDirective.Namespace, "Microsoft.SharePoint.WebPartPages", true, CultureInfo.InvariantCulture) == 0)
					{
						text = registerDirective.TagPrefix;
					}
				}
				catch (ArgumentException)
				{
				}
				if (registerDirective.IsCustomControl && string.Compare(registerDirective.Assembly, fullName, true, CultureInfo.InvariantCulture) == 0 && string.Compare(registerDirective.Namespace, "System.Web.UI.WebControls.WebParts", true, CultureInfo.InvariantCulture) == 0)
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				this._documentDesigner.AddCustomControlRegisterDirective("asp", "System.Web.UI.WebControls.WebParts", fullName);
			}
			if (text != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("<" + text + ":SPWebPartsConnectionBuilder runat=\"server\" id=\"connectionBuilder\">");
				stringBuilder.AppendLine("<SPWebPartConnections>");
				for (int i = 0; i < num; i++)
				{
					stringBuilder.AppendLine((string)this.m_connectionDataList[0, i]);
				}
				stringBuilder.AppendLine("</SPWebPartConnections>");
				stringBuilder.AppendLine("</" + text + ":SPWebPartsConnectionBuilder>");
				string text2 = stringBuilder.ToString();
				SPWebPartsConnectionBuilder spwebPartsConnectionBuilder = null;
				try
				{
					spwebPartsConnectionBuilder = this._documentDesigner.ParseControl(text2) as SPWebPartsConnectionBuilder;
				}
				catch
				{
					flag = false;
				}
				if (flag && spwebPartsConnectionBuilder != null && spwebPartsConnectionBuilder.SPWebPartConnections.Count == num)
				{
					this.ScoopedConnections = spwebPartsConnectionBuilder.SPWebPartConnections;
				}
				else if (num == 1)
				{
					this.BrokenConnections.Add((string)this.m_connectionDataList[0, 0]);
				}
				else
				{
					for (int j = 0; j < num; j++)
					{
						flag = true;
						stringBuilder.Remove(0, stringBuilder.Length);
						stringBuilder.AppendLine(string.Concat(new object[] { "<", text, ":SPWebPartsConnectionBuilder runat=\"server\" id=\"connectionBuilder", j, "\">" }));
						stringBuilder.AppendLine("<SPWebPartConnections>");
						stringBuilder.AppendLine((string)this.m_connectionDataList[0, j]);
						stringBuilder.AppendLine("</SPWebPartConnections>");
						stringBuilder.AppendLine("</" + text + ":SPWebPartsConnectionBuilder>");
						text2 = stringBuilder.ToString();
						try
						{
							spwebPartsConnectionBuilder = this._documentDesigner.ParseControl(text2) as SPWebPartsConnectionBuilder;
						}
						catch
						{
							flag = false;
						}
						if (flag && spwebPartsConnectionBuilder != null && spwebPartsConnectionBuilder.SPWebPartConnections.Count == 1)
						{
							this.ScoopedConnections.Add(spwebPartsConnectionBuilder.SPWebPartConnections[0]);
						}
						else
						{
							this.BrokenConnections.Add((string)this.m_connectionDataList[0, j]);
						}
					}
				}
			}
			else
			{
				for (int k = 0; k < num; k++)
				{
					this.BrokenConnections.Add((string)this.m_connectionDataList[0, k]);
				}
			}
			if (this.ScoopedConnections != null && this.ScoopedConnections.Count > 0)
			{
				foreach (object obj2 in this.ScoopedConnections)
				{
					SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj2;
					this.SPDynamicConnections.Add(spwebPartConnection);
				}
			}
		}

		// Token: 0x0601D473 RID: 119923 RVA: 0x00A080B4 File Offset: 0x00A062B4
		private void LoadWebPartsIntoManager()
		{
			if (this.m_limitedWebPartManager != null && this.m_onPage && HttpContext.Current != null)
			{
				this.m_attachedProperties = this.m_limitedWebPartManager.WebPartManager.AttachedProperties;
				this.m_personalizationCount = 0;
				foreach (object obj in this.m_limitedWebPartManager.WebParts)
				{
					WebPart webPart = (WebPart)obj;
					if (base.Internals.GetZoneID(webPart) == null)
					{
						string zoneID = this.GetZoneID(webPart);
						this.SetZoneID(webPart, zoneID, false);
					}
					this.AddDynamicWebPart(webPart);
					if (SPWebPartManager.GetSPWebPartType(webPart) != WebPartType.Shared)
					{
						this.m_personalizationCount++;
					}
				}
				if (this.HasPersonalizedParts)
				{
					this.SetPersonalizationScope(PersonalizationScope.User);
					((SPWebPartPersonalization)base.Personalization).SetScope(this.m_personalizationScope);
				}
				this.LoadConnectionsState();
			}
		}

		// Token: 0x0601D474 RID: 119924 RVA: 0x00A081B0 File Offset: 0x00A063B0
		private void LoadConnectionsState()
		{
			bool flag = false;
			foreach (object obj in this.SPWebPartConnections)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
				flag = true;
				spwebPartConnection.SetWebPartManager(this);
				if (spwebPartConnection.IsCrossPage && spwebPartConnection.IsCrossPageDisabled)
				{
					this.SPIgnoredCrossPageConnections.Add(spwebPartConnection);
				}
				else
				{
					this.SPStaticConnections.Add(spwebPartConnection);
				}
			}
			if (flag)
			{
				this.SetIsWebPartConnectionsDirty(true);
			}
			foreach (object obj2 in this.SupersetWebParts)
			{
				WebPart webPart = (WebPart)obj2;
				this.LoadConnectionsState(webPart);
			}
			this.m_spConnectionsLoadedFromDB = true;
		}

		// Token: 0x0601D475 RID: 119925 RVA: 0x00A0829C File Offset: 0x00A0649C
		internal void LoadConnectionsState(WebPart webPart)
		{
			this.LoadSPDynamicConnections(webPart, PersonalizationScope.Shared);
			this.LoadSPDynamicConnections(webPart, PersonalizationScope.User);
			this.LoadDeletedSPConnections(webPart, PersonalizationScope.Shared);
			this.LoadDeletedSPConnections(webPart, PersonalizationScope.User);
		}

		// Token: 0x0601D476 RID: 119926 RVA: 0x00A082C0 File Offset: 0x00A064C0
		private void LoadSPDynamicConnections(WebPart webPart, PersonalizationScope scope)
		{
			SPAttachedProperty spattachedProperty;
			if (scope == PersonalizationScope.User)
			{
				spattachedProperty = this.AttachedProperties.Get(webPart, "SPConnectionsUser");
			}
			else
			{
				spattachedProperty = this.AttachedProperties.Get(webPart, "SPConnectionsShared");
			}
			if (spattachedProperty != null && spattachedProperty.Value != null)
			{
				SPConnectionsAttachedPropertyData spconnectionsAttachedPropertyData = spattachedProperty.Value as SPConnectionsAttachedPropertyData;
				object[] array = null;
				if (spconnectionsAttachedPropertyData != null)
				{
					array = spconnectionsAttachedPropertyData.m_spDynamicConnectionState;
				}
				if (array != null)
				{
					for (int i = 0; i < array.Length; i += 12)
					{
						string text = (string)array[i];
						string text2 = (string)array[i + 1];
						string text3 = (string)array[i + 2];
						string text4 = (string)array[i + 3];
						string text5 = (string)array[i + 4];
						SPWebPartConnection spwebPartConnection = new SPWebPartConnection();
						spwebPartConnection.ID = text;
						spwebPartConnection.ConsumerID = text2;
						spwebPartConnection.ConsumerConnectionPointID = text3;
						spwebPartConnection.ProviderID = text4;
						spwebPartConnection.ProviderConnectionPointID = text5;
						this.SetIsShared(spwebPartConnection, scope == PersonalizationScope.Shared);
						this.SetIsStatic(spwebPartConnection, false);
						Type type = array[i + 5] as Type;
						if (type != null)
						{
							object obj = array[i + 6];
							WebPartTransformer webPartTransformer = (WebPartTransformer)this.CreateObjectFromType(type);
							base.Internals.LoadConfigurationState(webPartTransformer, obj);
							this.SetTransformer(spwebPartConnection, webPartTransformer);
						}
						string text6 = (string)array[i + 7];
						string text7 = (string)array[i + 8];
						string text8 = (string)array[i + 9];
						string text9 = (string)array[i + 10];
						spwebPartConnection.CrossPageConnectionID = text6;
						spwebPartConnection.SourcePageUrl = text7;
						spwebPartConnection.TargetPageUrl = text8;
						spwebPartConnection.CrossPageSchema = text9;
						spwebPartConnection.SetWebPartManager(this);
						if (spwebPartConnection.IsCrossPage && spwebPartConnection.IsCrossPageDisabled)
						{
							this.SPIgnoredCrossPageConnections.Add(spwebPartConnection);
						}
						else
						{
							this.SPDynamicConnections.Add(spwebPartConnection);
							this.SetIsWebPartConnectionsDirty(true);
							if (this.IsPlainAspConnection(spwebPartConnection))
							{
								WebPartConnection webPartConnection = this.CreateAspConnection(spwebPartConnection);
								this.AspDynamicConnections.Add(webPartConnection);
							}
						}
					}
				}
			}
		}

		// Token: 0x0601D477 RID: 119927 RVA: 0x00A084BC File Offset: 0x00A066BC
		private void LoadDeletedSPConnections(WebPart webPart, PersonalizationScope scope)
		{
			SPAttachedProperty spattachedProperty;
			if (scope == PersonalizationScope.User)
			{
				spattachedProperty = this.AttachedProperties.Get(webPart, "DeletedConnectionsUser");
			}
			else
			{
				spattachedProperty = this.AttachedProperties.Get(webPart, "DeletedConnectionsShared");
			}
			if (spattachedProperty != null && spattachedProperty.Value != null)
			{
				string[] array = (string[])spattachedProperty.Value;
				if (array != null)
				{
					foreach (string text in array)
					{
						SPWebPartConnection spwebPartConnection = null;
						foreach (object obj in this.SPStaticConnections)
						{
							SPWebPartConnection spwebPartConnection2 = (SPWebPartConnection)obj;
							if (spwebPartConnection2.ID == text)
							{
								spwebPartConnection = spwebPartConnection2;
								break;
							}
						}
						if (spwebPartConnection == null)
						{
							foreach (object obj2 in this.SPDynamicConnections)
							{
								SPWebPartConnection spwebPartConnection3 = (SPWebPartConnection)obj2;
								if (spwebPartConnection3.ID == text)
								{
									spwebPartConnection = spwebPartConnection3;
									break;
								}
							}
						}
						if (spwebPartConnection != null)
						{
							this.DeleteSPConnection(spwebPartConnection);
							if (this.IsPlainAspConnection(spwebPartConnection))
							{
								WebPartConnection aspConnection = this.GetAspConnection(spwebPartConnection);
								this.DeleteAspConnection(aspConnection);
							}
						}
						else
						{
							this.m_hasDataChanged = true;
							((SPWebPartPersonalization)base.Personalization).SetWebPartDirty(webPart);
						}
					}
				}
			}
		}

		// Token: 0x0601D478 RID: 119928 RVA: 0x00A08638 File Offset: 0x00A06838
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override TransformerTypeCollection CreateAvailableTransformers()
		{
			TransformerTypeCollection transformerTypeCollection = base.CreateAvailableTransformers();
			ArrayList arrayList = new ArrayList(transformerTypeCollection.Count);
			foreach (object obj in transformerTypeCollection)
			{
				Type type = (Type)obj;
				if (type == typeof(RowToParametersTransformer))
				{
					arrayList.Add(typeof(SPRowToParametersTransformer));
				}
				else
				{
					arrayList.Add(type);
				}
			}
			return new TransformerTypeCollection(arrayList);
		}

		// Token: 0x0601D479 RID: 119929 RVA: 0x00A086D4 File Offset: 0x00A068D4
		internal WebPartTransformer GetTransformer(string typeName, string serializedConfig)
		{
			WebPartTransformer webPartTransformer = null;
			if (!string.IsNullOrEmpty(typeName))
			{
				Type typeFromAssembly = Utility.GetTypeFromAssembly(typeName, false, false);
				if (typeFromAssembly != null)
				{
					if (typeFromAssembly.IsSubclassOf(typeof(WebPartTransformer)))
					{
						webPartTransformer = (WebPartTransformer)this.CreateObjectFromType(typeFromAssembly);
						SPSerializationBinderBase spserializationBinderBase = new SPSerializationBinder(this);
						object obj = Utility.DeserializeStringToObject(spserializationBinderBase, serializedConfig);
						base.Internals.LoadConfigurationState(webPartTransformer, obj);
					}
					else
					{
						ULS.SendTraceTag(537687371U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Type {0} attempted to be initialized and does not inherit from WebPartTransformer", new object[] { typeName });
					}
				}
			}
			return webPartTransformer;
		}

		// Token: 0x0601D47A RID: 119930 RVA: 0x00A08760 File Offset: 0x00A06960
		internal string GetSerializedConfig(WebPartTransformer transformer)
		{
			string text = null;
			if (transformer != null)
			{
				object obj = base.Internals.SaveConfigurationState(transformer);
				if (obj != null)
				{
					SPSerializationBinderBase spserializationBinderBase = new SPSerializationBinder(this);
					text = Utility.SerializeObjectToString(spserializationBinderBase, obj);
				}
			}
			return text;
		}

		// Token: 0x0601D47B RID: 119931 RVA: 0x00A08792 File Offset: 0x00A06992
		internal void LoadConfigurationState(WebPartTransformer transformer, object savedState)
		{
			base.Internals.LoadConfigurationState(transformer, savedState);
		}

		// Token: 0x0601D47C RID: 119932 RVA: 0x00A087A1 File Offset: 0x00A069A1
		internal object SaveConfigurationState(WebPartTransformer transformer)
		{
			return base.Internals.SaveConfigurationState(transformer);
		}

		// Token: 0x0601D47D RID: 119933 RVA: 0x00A087B0 File Offset: 0x00A069B0
		internal void OpenClosedPart(WebPart webPart, WebPartZoneBase zone, int zoneIndex)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			try
			{
				this.m_openClosedPart = true;
				this.LoadWebPart(webPart, zone.ID, zoneIndex, false);
			}
			finally
			{
				this.m_openClosedPart = false;
			}
		}

		// Token: 0x0601D47E RID: 119934 RVA: 0x00A0880C File Offset: 0x00A06A0C
		internal void ClearPendingChanges()
		{
			this.m_pendingChangesList = null;
		}

		// Token: 0x0601D47F RID: 119935 RVA: 0x00A08818 File Offset: 0x00A06A18
		internal void SavePendingChanges()
		{
			foreach (object obj in this.PendingChangesList)
			{
				SPLayoutProperties splayoutProperties = (SPLayoutProperties)obj;
				this.WPSaveSomeChanges(splayoutProperties);
			}
		}

		// Token: 0x0601D480 RID: 119936 RVA: 0x00A08874 File Offset: 0x00A06A74
		internal int DetermineZoneIndexFromDroppedPartLocation(int newPartLocation, string zoneID)
		{
			IList list = this.SPGetAllWebPartsForZone(zoneID);
			int num;
			if (list == null || list.Count < 1)
			{
				num = 0;
			}
			else if (newPartLocation == list.Count)
			{
				num = ((WebPart)list[newPartLocation - 1]).ZoneIndex + 1;
			}
			else
			{
				int zoneIndex = ((WebPart)list[newPartLocation]).ZoneIndex;
				if (newPartLocation > 0)
				{
					int zoneIndex2 = ((WebPart)list[newPartLocation - 1]).ZoneIndex;
					if (zoneIndex - zoneIndex2 > 1)
					{
						num = zoneIndex - 1;
					}
					else
					{
						num = zoneIndex;
					}
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x0601D481 RID: 119937 RVA: 0x00A088FC File Offset: 0x00A06AFC
		internal int MakeSpaceForWebPart(WebPart webPartToPlace, int zoneIndex, string zoneID, bool storeInPendingChangesList)
		{
			if (string.IsNullOrEmpty(zoneID))
			{
				return 0;
			}
			IList list = this.SPGetAllWebPartsForZone(zoneID);
			if (list == null || list.Count < 1)
			{
				return 0;
			}
			int num = ((list.Count >= 4) ? 2 : 1);
			int num2;
			if (zoneIndex > ((WebPart)list[list.Count - 1]).ZoneIndex)
			{
				if (zoneIndex == ((WebPart)list[list.Count - 1]).ZoneIndex + 1)
				{
					num2 = ((WebPart)list[list.Count - 1]).ZoneIndex + num;
				}
				else
				{
					num2 = zoneIndex;
				}
			}
			else
			{
				int i = 0;
				int num3 = 0;
				num2 = zoneIndex;
				int num4 = zoneIndex;
				bool flag = false;
				bool flag2 = true;
				while (i < list.Count)
				{
					WebPart webPart = (WebPart)list[i];
					if (webPart == webPartToPlace)
					{
						flag = true;
					}
					else if (webPart.ZoneIndex >= num2)
					{
						if (webPart.ZoneIndex == num2)
						{
							if (flag)
							{
								num3++;
								num2 += num;
							}
							num4 = num2;
							break;
						}
						if (webPart.ZoneIndex > num2)
						{
							flag2 = false;
							break;
						}
					}
					i = (num3 = i + 1);
				}
				if (flag2)
				{
					for (i = num3; i < list.Count; i++)
					{
						WebPart webPart2 = (WebPart)list[i];
						if (webPart2 != webPartToPlace)
						{
							if (webPart2.ZoneIndex > num4)
							{
								break;
							}
							SPLayoutProperties splayoutProperties = new SPLayoutProperties(this, webPart2);
							num4 += num;
							splayoutProperties.ZoneIndex = num4;
							if (storeInPendingChangesList)
							{
								this.PendingChangesList.Add(splayoutProperties);
							}
							else
							{
								this.WPSaveSomeChanges(splayoutProperties);
							}
						}
					}
				}
			}
			if (num2 < 0)
			{
				num2 = ((WebPart)list[list.Count - 1]).ZoneIndex;
				if (num2 + 1 > 0)
				{
					num2++;
				}
			}
			return num2;
		}

		// Token: 0x0601D482 RID: 119938 RVA: 0x00A08A99 File Offset: 0x00A06C99
		internal Guid AddWebPartInternal(SPSupersetWebPart superset)
		{
			return this.AddWebPartInternal(superset, true);
		}

		// Token: 0x0601D483 RID: 119939 RVA: 0x00A08AA4 File Offset: 0x00A06CA4
		internal Guid AddWebPartInternal(SPSupersetWebPart superset, bool throwIfLocked)
		{
			this.OnWebPartAddingCore(superset, throwIfLocked);
			ListViewWebPart listViewWebPart = superset.WebPart as ListViewWebPart;
			XsltListViewWebPart xsltListViewWebPart = superset.WebPart as XsltListViewWebPart;
			Guid guid;
			if (listViewWebPart == null && xsltListViewWebPart == null)
			{
				guid = this.AddWebPartToStore(superset.WebPart, 0, null);
			}
			else
			{
				if (listViewWebPart != null)
				{
					listViewWebPart.Web = this.Web;
				}
				else
				{
					xsltListViewWebPart.Web = this.Web;
					xsltListViewWebPart.EnsureList();
				}
				guid = this.AddWebPartToStore(superset.WebPart, (listViewWebPart == null) ? xsltListViewWebPart.AppropriateBaseViewId : listViewWebPart.AppropriateBaseViewId, (listViewWebPart == null) ? xsltListViewWebPart.AppropriateBaseViewGuid : listViewWebPart.AppropriateBaseViewGuid);
			}
			try
			{
				this.AddWebPartInternalShared(superset.WebPart);
			}
			catch (Exception ex)
			{
				WebPartType spwebPartType = SPWebPartManager.GetSPWebPartType(superset.WebPart);
				bool flag = PersonalizationScope.User != this.Scope;
				this.Web.Request.DeleteWebPart(this.Web.Url, guid.ToString().ToUpper(CultureInfo.InvariantCulture), flag, spwebPartType == WebPartType.OnlyForMe);
				throw new WebPartPageUserException(ex.Message, ex);
			}
			return guid;
		}

		// Token: 0x0601D484 RID: 119940 RVA: 0x00A08BBC File Offset: 0x00A06DBC
		internal Guid AddWebPartInternal(SPSupersetWebPart superset, int viewId, string viewGuid, bool throwIfLocked)
		{
			ListViewWebPart listViewWebPart = superset.WebPart as ListViewWebPart;
			XsltListViewWebPart xsltListViewWebPart = superset.WebPart as XsltListViewWebPart;
			if (listViewWebPart == null && xsltListViewWebPart == null)
			{
				throw new ArgumentException("superset");
			}
			this.OnWebPartAddingCore(superset, throwIfLocked);
			Guid guid = this.AddWebPartToStore(superset.WebPart, viewId, viewGuid);
			this.AddWebPartInternalShared(superset.WebPart);
			return guid;
		}

		// Token: 0x0601D485 RID: 119941 RVA: 0x00A08C18 File Offset: 0x00A06E18
		private void AddWebPartInternalShared(WebPart webPart)
		{
			if (HttpContext.Current != null)
			{
				WebPartZone webPartZone = this.FindZoneByID(this.GetZoneID(webPart));
				if (webPartZone != null)
				{
					this.LoadWebPart(webPart, webPartZone.ID, webPart.ZoneIndex, false);
				}
			}
			WebPartEventArgs e = new WebPartEventArgs(webPart);
			this.OnWebPartAdded(e);
		}

		// Token: 0x0601D486 RID: 119942 RVA: 0x00A08C5F File Offset: 0x00A06E5F
		internal static bool UseDataView(SPList list, SPView view)
		{
			return SPWebPartManager.UseDataView(list, view, false);
		}

		// Token: 0x0601D487 RID: 119943 RVA: 0x00A08C6C File Offset: 0x00A06E6C
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\DataView")]
		internal static bool UseDataView(SPList list, SPView view, bool forCustomToolpane)
		{
			bool flag = true;
			if (flag && list != null && !list.HasExternalDataSource)
			{
				int baseTemplate = (int)list.BaseTemplate;
				if ((baseTemplate >= 200 && baseTemplate < 300) || (baseTemplate == 110 || baseTemplate == 112 || baseTemplate == 114 || baseTemplate == 116 || baseTemplate == 117 || baseTemplate == 118 || (baseTemplate == 120 && !SPUtility.IsCompatibilityLevel15Up)) || baseTemplate == 121 || (baseTemplate == 106 && forCustomToolpane))
				{
					flag = false;
				}
				else
				{
					if (view == null)
					{
						view = list.DefaultView;
					}
					if (view != null && string.IsNullOrEmpty(view.Xsl) && string.IsNullOrEmpty(view.XslLink) && string.IsNullOrEmpty(view.JS) && string.IsNullOrEmpty(view.JSLink))
					{
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x17009740 RID: 38720
		// (get) Token: 0x0601D488 RID: 119944 RVA: 0x00A08D2C File Offset: 0x00A06F2C
		private bool CanPreLoadWebParts
		{
			get
			{
				if (this.m_registeredWebParts == null && this.m_webPartDataSet.Count == 1 && this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
				{
					Guid webPartTypeID = ((WebPartResultSet)this.m_webPartDataSet).WebPartTypeID;
					if (webPartTypeID == SPWebPartReflectionHelper.GetWebPartTypeID(typeof(XsltListViewWebPart)) || webPartTypeID == SPWebPartReflectionHelper.GetWebPartTypeID(typeof(ListFormWebPart)))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0601D489 RID: 119945 RVA: 0x00A08DA0 File Offset: 0x00A06FA0
		private Guid AddWebPartToStore(WebPart webPart, int viewId, string viewGuid)
		{
			if (!SPKillSwitch.IsActivated(SPWebPartManager.WebPartAddPermCheckKillSwitch, "10/23/2015", "WebPartAddPermCheck"))
			{
				this.Web.Request.AddWebPartRightsCheck(this.Web.Url, PersonalizationScope.Shared == this.Scope);
				if (webPart != null && !SPWebPartManager.CanUserScript(this.Web))
				{
					this.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
				}
			}
			Guid guid = Guid.NewGuid();
			string text = guid.ToString().ToUpper(CultureInfo.InvariantCulture);
			Type type = webPart.GetType();
			bool flag = PersonalizationScope.User != this.Scope;
			this.SetSPWebPartType(webPart, flag ? WebPartType.Shared : WebPartType.OnlyForMe);
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				webPart2.Web = this.Web;
			}
			ClientWebPart clientWebPart = webPart as ClientWebPart;
			if (clientWebPart != null)
			{
				clientWebPart.Web = this.Web;
			}
			BinaryWebPartSerializer binaryWebPartSerializer = BinaryWebPartSerializer.CreateBinaryWebPartSerializer(this, webPart);
			IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = binaryWebPartSerializer.Serialize(SerializationMode.UserAndShared, BinaryWebPartSerializerFlag.PropertyMaskAll, new SPSerializationBinder(this));
			string[] sharedDataLinks = binaryWebPartDatabaseSerializedData.GetSharedDataLinks();
			byte[] sharedData = binaryWebPartDatabaseSerializedData.GetSharedData();
			byte[] userData = binaryWebPartDatabaseSerializedData.GetUserData();
			string webPartControlIdToSerialize = BinaryWebPartSerializer.GetWebPartControlIdToSerialize(webPart, this);
			ULS.SendTraceTag(842491000U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attemping to add webpart id {0} to web {1}.", new object[]
			{
				text,
				this.Web.Url
			});
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["WebPartId"] = text;
			ClientSideWebPart clientSideWebPart = webPart as ClientSideWebPart;
			dictionary["IsClientSideWebPart"] = clientSideWebPart != null;
			dictionary["ClientSideWebPartId"] = ((clientSideWebPart != null) ? clientSideWebPart.ClientSideWebPartId : Guid.Empty);
			SPUserEngagement.WriteLog("WebPartAdding", dictionary);
			XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
			IListWebPart listWebPart = webPart as IListWebPart;
			ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
			bool flag2 = false;
			SPList splist = null;
			if (listViewWebPart != null)
			{
				splist = listViewWebPart.List;
			}
			else if (xsltListViewWebPart != null)
			{
				splist = xsltListViewWebPart.SPList;
			}
			if (listWebPart != null && Guid.Empty != listWebPart.ListId && SPUtility.IsFormPageType(listWebPart.PageType))
			{
				flag2 = true;
			}
			if (flag2)
			{
				if (!this.ForWebPartRender)
				{
					string text2 = listWebPart.ListId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					ULS.SendTraceTag(842491187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding IListWebPart web part calling SPRequest::AddWebPartToList. Flags {0}, PageType {1}, ViewId {2}, List name {3}, web part id {4}, web {5}.", new object[]
					{
						listWebPart.ViewFlags.ToString(),
						listWebPart.PageType.ToString(),
						listWebPart.ViewId,
						text2,
						text,
						this.Web.Url
					});
					WebPartTypeInfo webPartTypeInfo = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
					this.Web.Request.AddWebPartToList(this.Web.Url, flag, text, webPartTypeInfo.TpWebPartTypeId, webPartTypeInfo.TpAssembly, webPartTypeInfo.TpClass, !webPart.IsClosed, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState), this.MapToPersistedZoneID(this.GetZoneID(webPart)), webPart.ZoneIndex, (int)listWebPart.ViewFlags, (int)listWebPart.PageType, listWebPart.ViewId, text2, ref sharedData, ref userData, webPartControlIdToSerialize, ref sharedDataLinks);
				}
			}
			else if (listViewWebPart != null || xsltListViewWebPart != null)
			{
				uint num = 0U;
				uint num2 = 0U;
				SPView spview = null;
				Guid guid2;
				string text3;
				if (listViewWebPart == null)
				{
					spview = xsltListViewWebPart.view;
					guid2 = xsltListViewWebPart.WebId;
					if (guid2 == Guid.Empty)
					{
						xsltListViewWebPart.WebId = this.Web.ID;
					}
					text3 = xsltListViewWebPart.ListName;
				}
				else
				{
					spview = listViewWebPart.View;
					guid2 = listViewWebPart.WebId;
					if (guid2 == Guid.Empty)
					{
						listViewWebPart.WebId = this.Web.ID;
					}
					text3 = listViewWebPart.ListName;
				}
				if (spview != null && SPViewCollection.StringToSPViewType(spview.Type) == SPViewCollection.SPViewType.Grid && guid2 != this.Web.ID && guid2 != Guid.Empty)
				{
					throw new SPException(WebPartPageResource.GetString("CrossWebPart"));
				}
				if (!this.ForWebPartRender)
				{
					try
					{
						ULS.SendTraceTag(842491188U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding {0} calling SPRequest::CreateListViewPart. Web part id {1}, web {2}", new object[]
						{
							(listViewWebPart != null) ? "ListViewWebPart" : "XsltListViewWebPart",
							text,
							this.Web.Url
						});
						this.Web.Request.CreateListViewPart(this.Web.Url, flag, text, WebPartTypeInfo.GetListViewPartWebPartTpTypeId(type), webPart2.IsIncluded, (byte)webPart2.ChromeState, this.MapToPersistedZoneID(webPart2.ZoneID), webPart2.PartOrder, text3, viewId, ref sharedData, ref userData, webPartControlIdToSerialize, ref sharedDataLinks, viewGuid, out num2, out num);
					}
					catch (SPException ex)
					{
						if (-2147467259 == ((COMException)ex.InnerException).ErrorCode || SPRequestErrorCodes.DISP_E_EXCEPTION == ((COMException)ex.InnerException).ErrorCode)
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("CannotAddListViewWebPart"));
						}
						throw;
					}
				}
				if (!this.ForWebPartRender)
				{
					if (listViewWebPart == null)
					{
						xsltListViewWebPart.ViewGuid = "{" + text + "}";
						splist = xsltListViewWebPart.SPList;
					}
					else
					{
						listViewWebPart.ViewGuid = "{" + text + "}";
						splist = listViewWebPart.List;
					}
					if (listWebPart != null)
					{
						listWebPart.ViewFlags = (SPViewFlags)((ulong)num2);
						listWebPart.ViewId = (int)num;
					}
					splist.SetViewsAsDirty();
					if (spview == null && xsltListViewWebPart != null)
					{
						if (!string.IsNullOrEmpty(xsltListViewWebPart.XmlDefinition))
						{
							XmlDocument xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xsltListViewWebPart.XmlDefinition)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							spview = new SPView(splist, xmlDocument);
						}
						else
						{
							spview = splist.TryGetView(guid);
						}
						if (spview != null)
						{
							if (!string.IsNullOrEmpty(spview.ListViewXml))
							{
								xsltListViewWebPart.XmlDefinition = spview.ListViewXml;
							}
							xsltListViewWebPart.view = spview;
							xsltListViewWebPart._bClientRender = null;
						}
					}
				}
			}
			else if (!this.ForWebPartRender)
			{
				ULS.SendTraceTag(842491189U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding web part calling SPRequest::AddWebPartToList.  Web part id {0}, web {1}", new object[]
				{
					text,
					this.Web.Url
				});
				WebPartTypeInfo webPartTypeInfo2 = WebPartTypeInfo.GetWebPartTypeInfo(webPart);
				this.Web.Request.AddWebPart(this.Web.Url, flag, text, webPartTypeInfo2.TpWebPartTypeId, webPartTypeInfo2.TpAssembly, webPartTypeInfo2.TpClass, webPartTypeInfo2.TpSolutionId, webPartTypeInfo2.TpSolutionWebId, !webPart.IsClosed, (byte)WebPart.ConvertToWSSFrameState(webPart.ChromeState), this.MapToPersistedZoneID(this.GetZoneID(webPart)), webPart.ZoneIndex, ref sharedData, ref userData, webPartControlIdToSerialize, ref sharedDataLinks);
			}
			this.OnPostWebPartSave(webPart);
			if (this.ForWebPartRender && !string.IsNullOrEmpty(webPart.ID))
			{
				WebPart webPart3 = webPart as WebPart;
				if (webPart3 != null)
				{
					string text4 = null;
					if (webPart3.StorageKey != Guid.Empty)
					{
						guid = webPart3.StorageKey;
					}
					else
					{
						if (xsltListViewWebPart != null)
						{
							XmlNode listViewXmlDom = xsltListViewWebPart.ListViewXmlDom;
							if (listViewXmlDom != null && listViewXmlDom.Attributes["Name"] != null)
							{
								text4 = listViewXmlDom.Attributes["Name"].Value;
								guid = new Guid(text4);
							}
						}
						if (text4 == null)
						{
							text4 = webPart.ID;
							guid = Utility.IDToStorageKey(text4);
						}
					}
				}
				else
				{
					guid = Utility.IDToStorageKey(webPart.ID);
				}
			}
			WSSProps.SetStorageKeyInternal(webPart, guid, this.AttachedProperties);
			return guid;
		}

		// Token: 0x0601D48A RID: 119946 RVA: 0x00A09558 File Offset: 0x00A07758
		internal void AddWebPartToControlCollection(WebPart webPart)
		{
			if (!this.Controls.Contains(webPart))
			{
				this.AddWebPartWithRetry(webPart);
			}
		}

		// Token: 0x0601D48B RID: 119947 RVA: 0x00A0956F File Offset: 0x00A0776F
		internal void RemoveWebPartFromControlCollection(WebPart webPart)
		{
			if (this.Controls.Contains(webPart))
			{
				base.Internals.RemoveWebPart(webPart);
			}
		}

		// Token: 0x0601D48C RID: 119948 RVA: 0x00A0958C File Offset: 0x00A0778C
		protected override void OnWebPartAdding(WebPartAddingEventArgs eventArgs)
		{
			WebPart webPart = eventArgs.WebPart;
			if (this.m_openClosedPart)
			{
				return;
			}
			SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(webPart);
			this.OnWebPartAddingCore(spsupersetWebPart, true);
			this.AddWebPartToStore(webPart, 0, null);
			base.OnWebPartAdding(eventArgs);
		}

		// Token: 0x0601D48D RID: 119949 RVA: 0x00A095CC File Offset: 0x00A077CC
		private void OnWebPartAddingCore(SPSupersetWebPart superset, bool throwIfLocked)
		{
			WebPart webPart = superset.WebPart;
			string zoneID = superset.ZoneID;
			int num = superset.ZoneIndex;
			this.RegisterWebPart(webPart, false);
			this.SetZoneID(webPart, zoneID, true);
			num = this.MakeSpaceForWebPart(webPart, num, zoneID, false);
			this.SetZoneIndex(webPart, num);
			WebPartEventArgs e = null;
			if (this.ViewMode)
			{
				bool flag = PersonalizationScope.User != this.Scope;
				this.Web.Request.AddWebPartRightsCheck(this.Web.Url, flag);
			}
			this.ProcessZoneId(webPart, throwIfLocked);
			if (this.m_spWebParts != null || this.m_limitedWebPartManager != null)
			{
				e = new WebPartEventArgs(webPart);
			}
			if (this.m_spWebParts != null)
			{
				this.m_spWebParts.OnWebPartAdding(e);
			}
			if (this.m_limitedWebPartManager != null)
			{
				this.m_limitedWebPartManager.OnWebPartAdding(e);
			}
		}

		// Token: 0x0601D48E RID: 119950 RVA: 0x00A09690 File Offset: 0x00A07890
		protected override void OnWebPartAdded(WebPartEventArgs eventArgs)
		{
			WebPart webPart = eventArgs.WebPart;
			if (this.m_openClosedPart)
			{
				return;
			}
			if (this.Scope == PersonalizationScope.User)
			{
				this.m_personalizationCount++;
			}
			if (this.m_spWebParts != null)
			{
				this.m_spWebParts.OnWebPartAdded(eventArgs);
			}
			if (this.m_limitedWebPartManager != null)
			{
				this.m_limitedWebPartManager.OnWebPartAdded(eventArgs);
			}
			base.OnWebPartAdded(eventArgs);
		}

		// Token: 0x0601D48F RID: 119951 RVA: 0x00A096F4 File Offset: 0x00A078F4
		internal void DeleteWebPartInternal(WebPart webPart)
		{
			if (this.m_onPage)
			{
				base.DeleteWebPart(webPart);
				return;
			}
			WebPartCancelEventArgs e = new WebPartCancelEventArgs(webPart);
			this.OnWebPartDeleting(e);
			if (e.Cancel)
			{
				return;
			}
			WebPartEventArgs e2 = new WebPartEventArgs(webPart);
			this.OnWebPartDeleted(e2);
		}

		// Token: 0x0601D490 RID: 119952 RVA: 0x00A09738 File Offset: 0x00A07938
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnWebPartDeleting(WebPartCancelEventArgs eventArgs)
		{
			if (eventArgs.Cancel)
			{
				return;
			}
			Guid storageKey = WSSProps.GetStorageKey(eventArgs.WebPart, this.AttachedProperties);
			WebPart webPart = this.ThrowIfInvalidStorageKey(storageKey);
			WebPartType spwebPartType = SPWebPartManager.GetSPWebPartType(webPart);
			bool flag = PersonalizationScope.User != this.Scope;
			if ((WebPartType.Shared == spwebPartType || WebPartType.Personalized == spwebPartType) && this.Scope == PersonalizationScope.User)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantDeleteAllUserPart"));
			}
			if (this.m_spWebParts != null)
			{
				this.m_spWebParts.OnWebPartDeleting(eventArgs);
			}
			if (this.m_limitedWebPartManager != null)
			{
				this.m_limitedWebPartManager.OnWebPartDeleting(eventArgs);
			}
			try
			{
				this.Web.Request.DeleteWebPart(this.Web.Url, storageKey.ToString().ToUpper(CultureInfo.InvariantCulture), flag, spwebPartType == WebPartType.OnlyForMe);
				if (webPart is ListViewWebPart)
				{
					((ListViewWebPart)webPart).ViewGuid = null;
				}
				else if (webPart is XsltListViewWebPart)
				{
					((XsltListViewWebPart)webPart).view = null;
					((XsltListViewWebPart)webPart).ViewGuid = null;
				}
				ClientWebPart clientWebPart = webPart as ClientWebPart;
				if (clientWebPart != null)
				{
					clientWebPart.Web = null;
				}
			}
			catch (Exception ex)
			{
				throw new WebPartPageUserException(ex.Message);
			}
			this.UnregisterWebPart(webPart);
			base.OnWebPartDeleting(eventArgs);
		}

		// Token: 0x0601D491 RID: 119953 RVA: 0x00A09874 File Offset: 0x00A07A74
		protected override void OnWebPartDeleted(WebPartEventArgs eventArgs)
		{
			WebPart webPart = eventArgs.WebPart;
			WebPartType spwebPartType = SPWebPartManager.GetSPWebPartType(webPart);
			if (WebPartType.Shared != spwebPartType)
			{
				this.m_personalizationCount--;
			}
			if (this.m_spWebParts != null)
			{
				this.m_spWebParts.OnWebPartDeleted(eventArgs);
			}
			if (this.m_limitedWebPartManager != null)
			{
				this.m_limitedWebPartManager.OnWebPartDeleted(eventArgs);
			}
			this.AttachedProperties.DeleteProperties(webPart);
			base.OnWebPartDeleted(eventArgs);
		}

		// Token: 0x0601D492 RID: 119954 RVA: 0x00A098DC File Offset: 0x00A07ADC
		protected override void OnWebPartClosed(WebPartEventArgs e)
		{
			base.OnWebPartClosed(e);
			if (e.WebPart.Zone == null)
			{
				ULS.SendTraceTag(1622755U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Orphaning WebPart with id {0} on Page {1}.", new object[]
				{
					e.WebPart.ID,
					(this.m_web != null) ? this.m_web.DefaultUrl : string.Empty
				});
				SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(e.WebPart, "IsOrphaned");
				if (spattachedProperty == null)
				{
					spattachedProperty = new SPAttachedProperty(true, false, PersonalizationScope.Shared);
				}
				else
				{
					spattachedProperty.Value = true;
				}
				this.AttachedProperties.Set(e.WebPart, "IsOrphaned", spattachedProperty);
			}
		}

		// Token: 0x0601D493 RID: 119955 RVA: 0x00A09998 File Offset: 0x00A07B98
		private void ResetPersonalizationStateCore(WebPart webPart)
		{
			Guid storageKey = WSSProps.GetStorageKey(webPart, this.AttachedProperties);
			this.Web.Request.DeleteWebPartPersonalization(this.Web.Url, PersonalizationScope.Shared == this.Scope, storageKey.ToString().ToUpper(CultureInfo.InvariantCulture));
			if (WebPartType.Personalized == SPWebPartManager.GetSPWebPartType(webPart))
			{
				this.SetSPWebPartType(webPart, WebPartType.Shared);
				this.m_personalizationCount--;
				if (this.m_spWebParts != null)
				{
					WebPart webPart2 = webPart as WebPart;
					if (webPart2 != null)
					{
						this.m_spWebParts.PersonalizationCount--;
					}
				}
			}
		}

		// Token: 0x0601D494 RID: 119956 RVA: 0x00A09A31 File Offset: 0x00A07C31
		internal void ResetPersonalizationState(WebPart webPart)
		{
			this.ThrowIfNotOnPage(webPart);
			this.ResetPersonalizationStateCore(webPart);
		}

		// Token: 0x0601D495 RID: 119957 RVA: 0x00A09A44 File Offset: 0x00A07C44
		internal void ResetPersonalizationState(Guid storageKey)
		{
			WebPart webPart = this.ThrowIfInvalidStorageKey(storageKey);
			this.ResetPersonalizationStateCore(webPart);
		}

		// Token: 0x0601D496 RID: 119958 RVA: 0x00A09A60 File Offset: 0x00A07C60
		internal void ResetAllPersonalizationState()
		{
			bool flag = PersonalizationScope.Shared == this.Scope;
			this.Web.Request.DeleteWebPartPagePersonalization(this.Web.Url, flag);
			this.RevertToShared();
		}

		// Token: 0x0601D497 RID: 119959 RVA: 0x00A09A9C File Offset: 0x00A07C9C
		internal bool ResetAllPersonalizationState(int userId)
		{
			bool flag;
			this.Web.Request.DeleteWebPartPagePersonalizationForAUser(this.Web.Url, PersonalizationScope.Shared == this.Scope, userId, out flag);
			if (flag)
			{
				this.RevertToShared();
			}
			return flag;
		}

		// Token: 0x0601D498 RID: 119960 RVA: 0x00A09ADC File Offset: 0x00A07CDC
		private void RevertToShared()
		{
			if (this.m_spWebParts != null)
			{
				this.m_spWebParts.RevertToShared();
			}
			if (this.m_limitedWebPartManager != null)
			{
				ArrayList arrayList = new ArrayList(5);
				foreach (object obj in this.m_limitedWebPartManager.WebParts)
				{
					WebPart webPart = (WebPart)obj;
					if (WebPartType.Personalized == SPWebPartManager.GetSPWebPartType(webPart))
					{
						this.SetSPWebPartType(webPart, WebPartType.Shared);
					}
					else if (WebPartType.OnlyForMe == SPWebPartManager.GetSPWebPartType(webPart))
					{
						arrayList.Add(webPart);
					}
				}
				foreach (object obj2 in arrayList)
				{
					WebPart webPart2 = (WebPart)obj2;
					this.m_limitedWebPartManager.WebParts.Remove(webPart2);
				}
				this.m_personalizationCount = 0;
			}
		}

		// Token: 0x0601D499 RID: 119961 RVA: 0x00A09BDC File Offset: 0x00A07DDC
		private void InitializeScope()
		{
			this.m_webPartDataSet.Index = 0;
			while (this.m_webPartDataSet.Index < this.m_webPartDataSet.Count)
			{
				if (WebPartType.Shared != this.m_webPartDataSet.WebPartType && WebPartType.Shared != this.m_webPartDataSet.WebPartType)
				{
					this.SetPersonalizationScope(PersonalizationScope.User);
					return;
				}
				this.m_webPartDataSet.Index++;
			}
		}

		// Token: 0x0601D49A RID: 119962 RVA: 0x00A09C46 File Offset: 0x00A07E46
		private void SetPersonalizationScope(PersonalizationScope personalizationScope)
		{
			this.m_personalizationScope = personalizationScope;
			if (this.m_userMode != UserMode.None)
			{
				if (personalizationScope == PersonalizationScope.User)
				{
					this.m_userMode = UserMode.Personalization;
					return;
				}
				if (PersonalizationScope.Shared == personalizationScope)
				{
					this.m_userMode = UserMode.Customization;
				}
			}
		}

		// Token: 0x0601D49B RID: 119963 RVA: 0x00A09C6D File Offset: 0x00A07E6D
		private string ExtractTypeNameFromSource(string source)
		{
			return "";
		}

		// Token: 0x0601D49C RID: 119964 RVA: 0x00A09C74 File Offset: 0x00A07E74
		private WebPart CompressUsingXmlDeserializer(SourceContent sourceContent)
		{
			WebPartTagReader webPartTagReader = new WebPartTagReader(this, this.FullUrl, sourceContent.AssemblyName, sourceContent.Namespace, sourceContent.Source, this.m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture), this.Web);
			WebPart webPart = webPartTagReader.WebPart;
			this.UnregisterWebPart(webPart);
			return webPart;
		}

		// Token: 0x0601D49D RID: 119965 RVA: 0x00A09CDC File Offset: 0x00A07EDC
		private WebPart CompressUsingMicrosoftWebDesigner(SourceContent sourceContent, string allRegisterDirectives)
		{
			WebPartMarkupDataSet webPartMarkupDataSet = this.m_webPartDataSet as WebPartMarkupDataSet;
			if (this._documentDesigner == null)
			{
				if (webPartMarkupDataSet != null)
				{
					this._documentDesigner = webPartMarkupDataSet.documentDesigner;
				}
				else
				{
					ServerWebApplication serverWebApplication = new ServerWebApplication(this.Web, null, this.FullUrl);
					this._documentDesigner = PageParser.CreateAndInitializeDocumentDesigner(this.FullUrl.AbsolutePath, this.Web, this.FullUrl.AbsolutePath, null, MarkupOption.PropertiesOnly, serverWebApplication);
				}
			}
			string text = sourceContent.Source;
			if (webPartMarkupDataSet == null && string.IsNullOrEmpty(allRegisterDirectives))
			{
				try
				{
					this._documentDesigner.AddCustomControlRegisterDirective(sourceContent.TagPrefix, sourceContent.Namespace, sourceContent.AssemblyName);
					goto IL_00A9;
				}
				catch (Exception)
				{
					goto IL_00A9;
				}
			}
			text = allRegisterDirectives + sourceContent.Source;
			IL_00A9:
			WebPart webPart = this._documentDesigner.ParseControl(text) as WebPart;
			if (webPart != null)
			{
				TagParser tagParser = new TagParser(sourceContent.Source, 0);
				webPart.ID = null;
				WSSProps.AssignIdAndStorageKey(webPart, tagParser, this.m_webPartDataSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture), this.AttachedProperties);
				bool flag = false;
				if (!(webPart is WebPart) && tagParser != null && bool.TryParse(tagParser.Attributes["__designer:IsClosed"] as string, out flag) && flag)
				{
					this.SetIsClosed(webPart, true, true);
				}
				if (webPart is WebPart)
				{
					((WebPart)webPart).PromoteStateIntoAspWebPart(this, null);
				}
			}
			return webPart;
		}

		// Token: 0x0601D49E RID: 119966 RVA: 0x00A09E54 File Offset: 0x00A08054
		private WebPart CompressInOrder(SPWebPartManager.Deserializer firstMethod, SPWebPartManager.Deserializer secondMethod, SourceContent sourceContent, string allRegisterDirectives, bool isClosed)
		{
			if (sourceContent.AssemblyName == null || sourceContent.AssemblyName.Length == 0 || sourceContent.Namespace == null || sourceContent.Namespace.Length == 0 || sourceContent.TagPrefix == null || sourceContent.TagPrefix.Length == 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownServerTag"));
			}
			Exception ex = null;
			WebPart webPart = null;
			try
			{
				if (firstMethod == SPWebPartManager.Deserializer.XmlDeserializer)
				{
					webPart = this.CompressUsingXmlDeserializer(sourceContent);
				}
				else
				{
					webPart = this.CompressUsingMicrosoftWebDesigner(sourceContent, allRegisterDirectives);
				}
			}
			catch (Exception ex2)
			{
				if (ex2 is SafeControls.UnsafeControlException)
				{
					return this.GetErrorWebPart(ex2, null, sourceContent, allRegisterDirectives, isClosed);
				}
				ex = ex2;
			}
			WebPart webPart2 = null;
			Exception ex3 = null;
			if (webPart != null)
			{
				if (SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) != ((secondMethod == SPWebPartManager.Deserializer.MicrosoftWebDesigner) ? EffectiveWebPartType.AspNet : EffectiveWebPartType.SharePoint))
				{
					return webPart;
				}
			}
			try
			{
				if (secondMethod == SPWebPartManager.Deserializer.MicrosoftWebDesigner)
				{
					webPart2 = this.CompressUsingMicrosoftWebDesigner(sourceContent, allRegisterDirectives);
				}
				else
				{
					webPart2 = this.CompressUsingXmlDeserializer(sourceContent);
				}
			}
			catch (Exception ex4)
			{
				if (ex4 is SafeControls.UnsafeControlException)
				{
					return this.GetErrorWebPart(ex4, null, sourceContent, allRegisterDirectives, isClosed);
				}
				ex3 = ex4;
			}
			if (webPart2 == null)
			{
				if (webPart != null && SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer, true) == ((secondMethod == SPWebPartManager.Deserializer.MicrosoftWebDesigner) ? EffectiveWebPartType.SharePoint : EffectiveWebPartType.AspNet))
				{
					return webPart;
				}
				if (webPart != null)
				{
					if (secondMethod == SPWebPartManager.Deserializer.MicrosoftWebDesigner)
					{
						return this.GetErrorWebPart(null, WebPartPageResource.GetString("VSAttributeMarkupShouldBeSpecfied"), sourceContent, allRegisterDirectives, isClosed);
					}
					return this.GetErrorWebPart(null, WebPartPageResource.GetString("XMLMarkupShouldBeSpecfied"), sourceContent, allRegisterDirectives, isClosed);
				}
				else
				{
					if (ex != null)
					{
						return this.GetErrorWebPart(ex, null, sourceContent, allRegisterDirectives, isClosed);
					}
					if (ex3 != null)
					{
						return this.GetErrorWebPart(ex3, null, sourceContent, allRegisterDirectives, isClosed);
					}
					return this.GetErrorWebPart(null, WebPartPageResource.GetString("UnexpectedError"), sourceContent, allRegisterDirectives, isClosed);
				}
			}
			else
			{
				webPart = webPart2;
			}
			return webPart;
		}

		// Token: 0x0601D49F RID: 119967 RVA: 0x00A0A004 File Offset: 0x00A08204
		private SourceContent GetOriginalSourceContentFromBadMarkup(SourceContent sourceContent, out string allDirectives)
		{
			BadMarkupData badMarkupData = null;
			allDirectives = null;
			try
			{
				badMarkupData = BadMarkupData.GetBadMarkupData(sourceContent.Source);
			}
			catch (Exception)
			{
			}
			if (badMarkupData != null)
			{
				StringReader stringReader = new StringReader(badMarkupData.ObtainOriginalSource());
				sourceContent = SourceContent.GetContentFromSource(stringReader);
				allDirectives = badMarkupData.AllRegisterDirectives;
			}
			return sourceContent;
		}

		// Token: 0x0601D4A0 RID: 119968 RVA: 0x00A0A058 File Offset: 0x00A08258
		private WebPart CompressWebPartNoSave(bool isClosed)
		{
			WebPart webPart = null;
			string source = this.m_webPartDataSet.Source;
			StringReader stringReader = new StringReader(source);
			string text = null;
			SourceContent sourceContent = null;
			try
			{
				SourceContent contentFromSource = SourceContent.GetContentFromSource(stringReader);
				if (this.m_webPartDataSet is WebPartMarkupDataSet)
				{
					sourceContent = contentFromSource;
					text = ((WebPartMarkupDataSet)this.m_webPartDataSet).AllRegisterDirectives;
				}
				else
				{
					if (contentFromSource.SrcType == "BADMARKUP")
					{
						try
						{
							sourceContent = this.GetOriginalSourceContentFromBadMarkup(contentFromSource, out text);
							goto IL_0094;
						}
						catch (Exception ex)
						{
							webPart = new ErrorWebPart(this, null, ex, !isClosed);
							webPart.ID = this.m_webPartDataSet.ID;
							return webPart;
						}
					}
					sourceContent = contentFromSource;
				}
				IL_0094:
				if (sourceContent.SrcType == "TAG")
				{
					if (sourceContent.AssemblyName == null || sourceContent.AssemblyName.Length == 0 || sourceContent.Namespace == null || sourceContent.Namespace.Length == 0)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownServerTag"));
					}
					webPart = this.CompressUsingXmlDeserializer(sourceContent);
				}
				else if (sourceContent.SrcType == "TAG2")
				{
					webPart = this.CompressInOrder(SPWebPartManager.Deserializer.XmlDeserializer, SPWebPartManager.Deserializer.MicrosoftWebDesigner, sourceContent, text, isClosed);
				}
				else
				{
					if (!(sourceContent.SrcType == "VSMARKUP"))
					{
						if (sourceContent.SrcType == "DWP")
						{
							using (StringReader stringReader2 = new StringReader(sourceContent.Source))
							{
								WebPartImporter webPartImporter = WebPartImporter.Import(this, new XmlTextReader(stringReader2)
								{
									DtdProcessing = DtdProcessing.Prohibit
								}, false, this.FullUrl, this.Web);
								webPart = webPartImporter.ImportedWebPart;
								if (webPart == null)
								{
									webPart = this.GetErrorWebPart(null, webPartImporter.ErrorMessage, sourceContent, null, isClosed);
								}
								goto IL_01D5;
							}
						}
						webPart = new ErrorWebPart(this, null, null, !isClosed);
						webPart.ID = this.m_webPartDataSet.ID;
						return webPart;
					}
					webPart = this.CompressInOrder(SPWebPartManager.Deserializer.MicrosoftWebDesigner, SPWebPartManager.Deserializer.XmlDeserializer, sourceContent, text, isClosed);
				}
				IL_01D5:
				if (!SPWebPartManager.IsValidMetrics(webPart.Width) || !SPWebPartManager.IsValidMetrics(webPart.Height))
				{
					webPart = null;
					throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyHeightWidthInvalidUnitType"));
				}
			}
			catch (Exception ex2)
			{
				webPart = this.GetErrorWebPart(ex2, null, sourceContent, text, isClosed);
			}
			return webPart;
		}

		// Token: 0x0601D4A1 RID: 119969 RVA: 0x00A0A2CC File Offset: 0x00A084CC
		private ErrorWebPart GetErrorWebPart(Exception e, string message, SourceContent sourceContent, string allRegisterDirectives, bool isClosed)
		{
			ErrorWebPart errorWebPart;
			if (e is WebPartPageUserException || e is SPException || e is HttpParseException)
			{
				errorWebPart = new ErrorWebPart(this, null, e, !isClosed, e.Message, sourceContent, allRegisterDirectives);
			}
			else if (message != null)
			{
				errorWebPart = new ErrorWebPart(this, null, e, !isClosed, message, sourceContent, allRegisterDirectives);
			}
			else
			{
				errorWebPart = new ErrorWebPart(this, null, e, !isClosed, WebPartPageResource.GetString("UnexpectedError"), sourceContent, allRegisterDirectives);
			}
			errorWebPart.ID = this.m_webPartDataSet.ID;
			return errorWebPart;
		}

		// Token: 0x0601D4A2 RID: 119970 RVA: 0x00A0A350 File Offset: 0x00A08550
		private void SaveCompressedWebPart(WebPart part)
		{
			bool flag = false;
			try
			{
				if (!(part is ErrorWebPart))
				{
					Type type = part.GetType();
					if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
					{
						WebPart webPart = part as WebPart;
						if (webPart != null)
						{
							webPart.WebPartManager = this;
						}
					}
					this.CompressSource(part, type);
				}
				else if (part is ErrorWebPart && this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
				{
					flag = true;
					((ErrorWebPart)part).WebPartManager = this;
					Type type = part.GetType();
					this.CompressSource(part, type);
				}
			}
			catch (Exception ex)
			{
				if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
				{
					throw;
				}
				if (ex is WebPartPageUserException || ex is SPException)
				{
					if (flag)
					{
						((ErrorWebPart)part).ErrorMessage = ex.Message;
					}
					else
					{
						part = new ErrorWebPart(this, (!(part is ErrorWebPart)) ? part.GetType() : null, ex, !part.IsClosed, ex.Message)
						{
							ID = part.ID
						};
					}
				}
				else if (flag)
				{
					((ErrorWebPart)part).ErrorMessage = WebPartPageResource.GetString("UnexpectedError");
				}
				else
				{
					part = new ErrorWebPart(this, (!(part is ErrorWebPart)) ? part.GetType() : null, ex, !part.IsClosed, WebPartPageResource.GetString("UnexpectedError"))
					{
						ID = part.ID
					};
				}
			}
		}

		// Token: 0x0601D4A3 RID: 119971 RVA: 0x00A0A4B0 File Offset: 0x00A086B0
		private void CompressSource(WebPart webPart, Type newType)
		{
			SPLayoutProperties splayoutProperties = new SPLayoutProperties(this, webPart);
			WebPartTypeInfo webPartTypeInfo = null;
			byte[] array = null;
			byte[] array2 = null;
			string[] array3 = null;
			try
			{
				this.SaveChangesCore(splayoutProperties, this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase, true, true, true, out webPartTypeInfo, ref array, ref array2, ref array3);
			}
			catch
			{
				if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromMarkup)
				{
					throw;
				}
			}
			if (this.m_webPartDataSet.DataOrigin == WebPartDataOrigin.FromDataBase)
			{
				WebPartResultSet webPartResultSet = this.m_webPartDataSet as WebPartResultSet;
				if (webPartTypeInfo != null && webPartResultSet.WebPartTypeID != webPartTypeInfo.WebPartTypeId)
				{
					webPartResultSet.WebPartTypeID = webPartTypeInfo.WebPartTypeId;
					webPartResultSet.AssemblyFullName = webPartTypeInfo.TpAssembly;
					webPartResultSet.TypeFullName = webPartTypeInfo.TpClass;
					webPartResultSet.SolutionId = (string.IsNullOrEmpty(webPartTypeInfo.TpSolutionId) ? Guid.Empty : new Guid(webPartTypeInfo.TpSolutionId));
					webPartResultSet.SolutionWebId = (string.IsNullOrEmpty(webPartTypeInfo.TpSolutionWebId) ? null : new Guid?(new Guid(webPartTypeInfo.TpSolutionWebId)));
					webPartResultSet.WebPartType = WebPartType.Shared;
				}
				webPartResultSet.AllUsersProperties = array;
				webPartResultSet.Links = array3;
				if (webPartResultSet.WebPartType == WebPartType.Shared)
				{
					webPartResultSet.PerUserProperties = array2;
				}
			}
		}

		// Token: 0x0601D4A4 RID: 119972 RVA: 0x00A0A5F8 File Offset: 0x00A087F8
		internal static void TransferNonMarkupProperties(SPWebPartManager managerSrc, WebPart partSrc, SPWebPartManager managerDest, WebPart partDest)
		{
			IPersonalizable personalizable = partSrc as IPersonalizable;
			IPersonalizable personalizable2 = partDest as IPersonalizable;
			if (personalizable != null)
			{
				try
				{
					PersonalizationDictionary personalizationDictionary = new PersonalizationDictionary(2);
					ITrackingPersonalizable trackingPersonalizable = personalizable as ITrackingPersonalizable;
					if (trackingPersonalizable != null)
					{
						trackingPersonalizable.BeginSave();
					}
					personalizable.Save(personalizationDictionary);
					if (trackingPersonalizable != null)
					{
						trackingPersonalizable.EndSave();
					}
					trackingPersonalizable = personalizable2 as ITrackingPersonalizable;
					if (trackingPersonalizable != null)
					{
						trackingPersonalizable.BeginLoad();
					}
					personalizable2.Load(personalizationDictionary);
					if (trackingPersonalizable != null)
					{
						trackingPersonalizable.EndLoad();
					}
				}
				catch
				{
				}
			}
			SPUserCodeWebPart spuserCodeWebPart = partDest as SPUserCodeWebPart;
			if (spuserCodeWebPart != null)
			{
				SPUserCodeWebPart spuserCodeWebPart2 = partSrc as SPUserCodeWebPart;
				if (spuserCodeWebPart2 != null)
				{
					spuserCodeWebPart.Properties.ApplyPropertyMetaDataFromCollection(spuserCodeWebPart2.Properties);
				}
				if (SPUserCodeWebPart.CompareAssemblyFullNames(spuserCodeWebPart2.AssemblyFullName, spuserCodeWebPart.AssemblyFullName))
				{
					spuserCodeWebPart.AssemblyFullName = spuserCodeWebPart2.AssemblyFullName;
				}
			}
			IDictionary properties = managerSrc.AttachedProperties.GetProperties(partSrc);
			foreach (object obj in properties.Keys)
			{
				string text = (string)obj;
				if (string.Compare(text, "SPConnectionsShared", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(text, "SPConnectionsUser", StringComparison.OrdinalIgnoreCase) != 0)
				{
					SPAttachedProperty spattachedProperty = (SPAttachedProperty)properties[text];
					if (spattachedProperty.IsPersonalizable)
					{
						managerDest.AttachedProperties.Set(partDest, text, spattachedProperty);
					}
					else if (text.EndsWith("Resource", StringComparison.OrdinalIgnoreCase))
					{
						managerDest.AttachedProperties.Set(partDest, text, spattachedProperty);
					}
				}
			}
		}

		// Token: 0x0601D4A5 RID: 119973 RVA: 0x00A0A780 File Offset: 0x00A08980
		private WebPart FixupListWebParts(WebPart part, Type type, bool isClosed)
		{
			WebPartResultSet webPartResultSet = this.m_webPartDataSet as WebPartResultSet;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					if (part is IListWebPart)
					{
						IListWebPart listWebPart = (IListWebPart)part;
						if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.ListInternalName) && !string.IsNullOrEmpty(webPartResultSet.ListName))
						{
							Guid empty = Guid.Empty;
							if (SPUtility.TryParseGuid(webPartResultSet.ListName, out empty))
							{
								listWebPart.ListId = empty;
							}
							else
							{
								ULS.SendTraceTag(926444849U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Failed to convert the list name {0} to a Guid. When creating an IListWebPart from markup, the ListName must be the SPList Id Guid in string format. This conversion failure will be ignored and operation will continue. This web part will not have a SPList association", new object[] { webPartResultSet.ListName });
							}
						}
						if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.FormType))
						{
							listWebPart.PageType = (PAGETYPE)Convert.ToInt32(webPartResultSet.FormType);
						}
						if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.Flags) && webPartResultSet.Flags != 0)
						{
							listWebPart.ViewFlags = (SPViewFlags)webPartResultSet.Flags;
						}
						if (!webPartResultSet.IsFieldNull(WebPartResultSet.Fields.BaseViewId) && webPartResultSet.BaseViewId != 0)
						{
							listWebPart.ViewId = webPartResultSet.BaseViewId;
						}
					}
					if (part is XsltListViewWebPart && !string.IsNullOrEmpty(webPartResultSet.ListName))
					{
						XsltListViewWebPart xsltListViewWebPart = (XsltListViewWebPart)part;
						if (webPartResultSet.FormType == 0)
						{
							xsltListViewWebPart.Default = "TRUE";
						}
						SPContext spcontext = null;
						if (this.OnPage)
						{
							spcontext = SPContext.GetContext(this.Context, webPartResultSet.StorageKey, new Guid(webPartResultSet.ListName), this.Web);
						}
						SPList splist = null;
						try
						{
							if (spcontext != null)
							{
								splist = spcontext.List;
							}
							if (splist == null)
							{
								splist = this.Web.Lists.ItemByInternalName(xsltListViewWebPart.WebId, webPartResultSet.ListName);
								if (splist != null && spcontext != null && spcontext.ListId == splist.ID)
								{
									spcontext.UpdateContextFromTarget(splist);
								}
							}
						}
						catch (ArgumentException)
						{
						}
						xsltListViewWebPart.ViewGuid = "{" + webPartResultSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
						if (string.IsNullOrEmpty(xsltListViewWebPart.Title))
						{
							xsltListViewWebPart.Title = ((splist != null) ? splist.Title : webPartResultSet.ListTitle);
						}
						if (string.IsNullOrEmpty(xsltListViewWebPart.Description))
						{
							xsltListViewWebPart.Description = ((splist != null) ? splist.Description : webPartResultSet.ListDescription);
						}
						if (string.IsNullOrEmpty(xsltListViewWebPart.TitleUrl))
						{
							xsltListViewWebPart.TitleUrl = Microsoft.SharePoint.Utilities.SPHttpUtility.UrlPathDecode(webPartResultSet.ListDefaultView, true);
						}
						if (splist != null)
						{
							splist.FullBlownView = true;
							SPView spview = splist.LightweightViews[webPartResultSet.StorageKey];
							if (spview != null)
							{
								xsltListViewWebPart.DisplayName = spview.Title;
								xsltListViewWebPart.SPList = splist;
								xsltListViewWebPart.view = spview;
								if (spcontext != null)
								{
									spcontext.ViewContext.View = spview;
								}
								string listViewXml = spview.ListViewXml;
								if (!string.IsNullOrEmpty(listViewXml))
								{
									xsltListViewWebPart.XmlDefinition = listViewXml;
								}
								xsltListViewWebPart.SetEffectiveList(spcontext);
							}
						}
					}
					else if (part is DataFormWebPart && !string.IsNullOrEmpty(webPartResultSet.ListName))
					{
						DataFormWebPart dataFormWebPart = (DataFormWebPart)part;
						if (webPartResultSet.FormType == 0)
						{
							dataFormWebPart.Default = "TRUE";
						}
						SPList splist2 = this.Web.Lists[new Guid(webPartResultSet.ListName)];
						if (splist2 != null)
						{
							SPView spview2 = splist2.TryGetView(webPartResultSet.StorageKey);
							if (spview2 != null)
							{
								dataFormWebPart.DisplayName = spview2.Title;
							}
						}
					}
					else if (part is ListViewWebPart)
					{
						ListViewWebPart listViewWebPart = (ListViewWebPart)part;
						listViewWebPart.ViewGuid = "{" + webPartResultSet.StorageKey.ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
						if (string.IsNullOrEmpty(listViewWebPart.Description))
						{
							listViewWebPart.Description = webPartResultSet.ListDescription;
						}
						if (string.IsNullOrEmpty(listViewWebPart.Title))
						{
							listViewWebPart.Title = webPartResultSet.ListTitle;
						}
						if (string.IsNullOrEmpty(listViewWebPart.TitleUrl))
						{
							listViewWebPart.TitleUrl = Microsoft.SharePoint.Utilities.SPHttpUtility.UrlPathDecode(webPartResultSet.ListDefaultView, true);
						}
					}
					else if (part is DataViewWebPart && !string.IsNullOrEmpty(webPartResultSet.ListName))
					{
						DataViewWebPart dataViewWebPart = (DataViewWebPart)part;
						if (webPartResultSet.FormType == 0)
						{
							dataViewWebPart.Default = "TRUE";
						}
						SPList splist3 = this.Web.Lists[new Guid(webPartResultSet.ListName)];
						if (splist3 != null)
						{
							SPView spview3 = splist3.TryGetView(webPartResultSet.StorageKey);
							if (spview3 != null)
							{
								dataViewWebPart.DisplayName = spview3.Title;
							}
						}
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					part = new ErrorWebPart(this, type, ex, !isClosed, SPResource.GetString("RequestAccessMessage1", new object[0]))
					{
						AuthorizationFilter = part.AuthorizationFilter,
						ID = part.ID
					};
				}
				catch (Exception ex2)
				{
					part = new ErrorWebPart(this, type, ex2, !isClosed)
					{
						AuthorizationFilter = part.AuthorizationFilter,
						ID = part.ID
					};
				}
			}
			return part;
		}

		// Token: 0x0601D4A6 RID: 119974 RVA: 0x00A0ACC8 File Offset: 0x00A08EC8
		internal void SetSPWebPartType(WebPart aspPart, WebPartType type)
		{
			base.Internals.SetIsShared(aspPart, WebPartType.OnlyForMe != type);
			base.Internals.SetHasUserData(aspPart, WebPartType.Personalized == type);
			base.Internals.SetIsStandalone(aspPart, false);
			base.Internals.SetHasSharedData(aspPart, false);
			base.Internals.SetIsStatic(aspPart, false);
		}

		// Token: 0x0601D4A7 RID: 119975 RVA: 0x00A0AD20 File Offset: 0x00A08F20
		internal static WebPartType GetSPWebPartType(WebPart aspPart)
		{
			WebPartType webPartType;
			if (aspPart.IsShared)
			{
				if (aspPart.HasUserData)
				{
					webPartType = WebPartType.Personalized;
				}
				else
				{
					webPartType = WebPartType.Shared;
				}
			}
			else if (aspPart.IsStandalone)
			{
				webPartType = WebPartType.Shared;
			}
			else
			{
				webPartType = WebPartType.OnlyForMe;
			}
			return webPartType;
		}

		// Token: 0x0601D4A8 RID: 119976 RVA: 0x00A0AD54 File Offset: 0x00A08F54
		internal bool GetIsPersonalized(WebPart aspPart)
		{
			return SPWebPartManager.GetSPWebPartType(aspPart) != WebPartType.Shared;
		}

		// Token: 0x0601D4A9 RID: 119977 RVA: 0x00A0AD62 File Offset: 0x00A08F62
		private string MapToValidZoneID(string zoneID)
		{
			return zoneID;
		}

		// Token: 0x0601D4AA RID: 119978 RVA: 0x00A0AD68 File Offset: 0x00A08F68
		internal string MapToPersistedZoneID(string zoneID)
		{
			if (base.Zones != null)
			{
				foreach (object obj in base.Zones)
				{
					WebPartZoneBase webPartZoneBase = (WebPartZoneBase)obj;
					if (webPartZoneBase.UniqueID.Equals(zoneID))
					{
						zoneID = webPartZoneBase.ID;
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(zoneID))
			{
				return zoneID;
			}
			return null;
		}

		// Token: 0x0601D4AB RID: 119979 RVA: 0x00A0ADE8 File Offset: 0x00A08FE8
		private void OnPreWebPartSave(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			ITrackingPersonalizable trackingPersonalizable = webPart as ITrackingPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginSave();
			}
		}

		// Token: 0x0601D4AC RID: 119980 RVA: 0x00A0AE14 File Offset: 0x00A09014
		internal void OnPostWebPartSave(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			WSSProps.SetIsDirty(webPart, EffectedProperties.None, this.AttachedProperties);
			ITrackingPersonalizable trackingPersonalizable = webPart as ITrackingPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.EndSave();
			}
		}

		// Token: 0x0601D4AD RID: 119981 RVA: 0x00A0AE4C File Offset: 0x00A0904C
		internal IList SPGetAllWebPartsForZone(string zoneID)
		{
			if (zoneID == null)
			{
				throw new ArgumentNullException("zoneID");
			}
			SortedList sortedList = new SortedList(new SPWebPartManager.WebPartOrderComparer());
			foreach (object obj in this.SupersetWebParts)
			{
				WebPart webPart = (WebPart)obj;
				if (!webPart.IsClosed)
				{
					string text = base.Internals.GetZoneID(webPart);
					text = this.MapToPersistedZoneID(text);
					if (text != null && text.Length > 0 && text.Equals(zoneID))
					{
						try
						{
							sortedList.Add(webPart, null);
						}
						catch (ArgumentException)
						{
						}
					}
				}
			}
			return sortedList.GetKeyList();
		}

		// Token: 0x0601D4AE RID: 119982 RVA: 0x00A0AF0C File Offset: 0x00A0910C
		internal static bool SupportsAttributeMarkup(Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(SupportsAttributeMarkupAttribute), true);
			return customAttributes.Length != 0 && ((SupportsAttributeMarkupAttribute)customAttributes[0]).SupportsAttributeMarkup;
		}

		// Token: 0x0601D4AF RID: 119983 RVA: 0x00A0AF3F File Offset: 0x00A0913F
		internal static EffectiveWebPartType GetEffectiveWebPartType(Type aspWebPartType, SerializationTarget serializationTarget)
		{
			return SPWebPartManager.GetEffectiveWebPartType(aspWebPartType, serializationTarget, false);
		}

		// Token: 0x0601D4B0 RID: 119984 RVA: 0x00A0AF4C File Offset: 0x00A0914C
		internal static EffectiveWebPartType GetEffectiveWebPartType(Type webPartType, SerializationTarget serializationTarget, bool ignoreSupportsAttributeMarkup)
		{
			EffectiveWebPartType effectiveWebPartType = EffectiveWebPartType.AspNet;
			if (!webPartType.IsSubclassOf(typeof(WebPart)))
			{
				return effectiveWebPartType;
			}
			if (SerializationTarget.Designer == serializationTarget && !ignoreSupportsAttributeMarkup && SPWebPartManager.SupportsAttributeMarkup(webPartType))
			{
				return EffectiveWebPartType.AspNet;
			}
			return SPWebPartReflectionHelper.GetEffectiveWebPartType(webPartType);
		}

		// Token: 0x0601D4B1 RID: 119985 RVA: 0x00A0AF88 File Offset: 0x00A09188
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override WebPart ImportWebPart(XmlReader reader, out string errorMessage)
		{
			WebPart webPart = null;
			errorMessage = null;
			try
			{
				if (reader == null)
				{
					throw new ArgumentNullException("reader");
				}
				this.Web.Request.AddWebPartRightsCheck(this.Web.Url, PersonalizationScope.Shared == this.Scope);
				WebPartImporter webPartImporter = WebPartImporter.Import(this, reader, true, this.Web);
				webPart = webPartImporter.ImportedWebPart;
				errorMessage = webPartImporter.ErrorMessage;
				this.m_importedZoneId = webPartImporter.ZoneID;
				if (!SPWebPartManager.CanUserScript(this.Web))
				{
					this.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
				}
			}
			catch (Exception ex)
			{
				if (string.IsNullOrEmpty(errorMessage))
				{
					errorMessage = ex.Message;
				}
				throw;
			}
			return webPart;
		}

		// Token: 0x0601D4B2 RID: 119986 RVA: 0x00A0B038 File Offset: 0x00A09238
		internal WebPart ImportWebPartBase(XmlReader reader, string importErrorMessage)
		{
			SPSerializationBinderBase spserializationBinderBase = new SPSerializationBinder(this);
			WebPart webPart = ImportWebPartFile.Import(spserializationBinderBase, reader);
			if (importErrorMessage != null)
			{
				webPart.ImportErrorMessage = importErrorMessage;
			}
			this.RegisterWebPart(webPart, false);
			return webPart;
		}

		// Token: 0x0601D4B3 RID: 119987 RVA: 0x00A0B06C File Offset: 0x00A0926C
		internal void ExportWebPartInternal(WebPart webPart, XmlWriter writer)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			bool flag = this.Controls.Contains(webPart);
			if (!flag)
			{
				this.AddWebPartWithRetry(webPart);
			}
			ITrackingPersonalizable trackingPersonalizable = webPart as ITrackingPersonalizable;
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.BeginSave();
			}
			base.ExportWebPart(webPart, writer);
			if (trackingPersonalizable != null)
			{
				trackingPersonalizable.EndSave();
			}
			if (!flag)
			{
				base.Internals.RemoveWebPart(webPart);
			}
		}

		// Token: 0x0601D4B4 RID: 119988 RVA: 0x00A0B0DC File Offset: 0x00A092DC
		internal string GetWebPartXml(WebPart webPart, bool shouldUTF8Encode)
		{
			return this.GetWebPartXml(webPart, shouldUTF8Encode, true, true);
		}

		// Token: 0x0601D4B5 RID: 119989 RVA: 0x00A0B0E8 File Offset: 0x00A092E8
		internal string GetWebPartXml(WebPart webPart, bool shouldUTF8Encode, bool shouldExcludeSpecialProperties, bool export)
		{
			string text = null;
			bool flag = false;
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (PersonalizationScope.Shared == this.Scope && shouldExcludeSpecialProperties)
			{
				if (this.CanCustomizePages)
				{
					shouldExcludeSpecialProperties = false;
				}
				else if (!this.m_onPage)
				{
					flag = true;
				}
			}
			WebPartExportMode exportMode = webPart.ExportMode;
			if (shouldExcludeSpecialProperties)
			{
				webPart.ExportMode = WebPartExportMode.NonSensitiveData;
			}
			else
			{
				webPart.ExportMode = WebPartExportMode.All;
			}
			try
			{
				if (flag)
				{
					this.SetPersonalizationScope(PersonalizationScope.User);
					((SPWebPartPersonalization)base.Personalization).SetScope(this.m_personalizationScope);
				}
				if (SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Export) == EffectiveWebPartType.AspNet)
				{
					if (shouldUTF8Encode)
					{
						MemoryStream memoryStream = new MemoryStream();
						StreamWriter streamWriter = new StreamWriter(memoryStream);
						XmlTextWriter xmlTextWriter = new XmlTextWriter(streamWriter);
						xmlTextWriter.Formatting = Formatting.Indented;
						this.ExportWebPartInternal(webPart, xmlTextWriter);
						xmlTextWriter.Flush();
						UTF8Encoding utf8Encoding = new UTF8Encoding(true);
						char[] chars = utf8Encoding.GetChars((streamWriter.BaseStream as MemoryStream).ToArray());
						text = new string(chars);
					}
					else
					{
						StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
						XmlTextWriter xmlTextWriter2 = new XmlTextWriter(stringWriter);
						xmlTextWriter2.Formatting = Formatting.Indented;
						this.ExportWebPartInternal(webPart, xmlTextWriter2);
						xmlTextWriter2.Flush();
						text = stringWriter.ToString();
					}
				}
				else
				{
					WebPart webPart2 = webPart as WebPart;
					XmlDocument xmlDocument = new XmlDocument();
					XmlElement xmlElement = xmlDocument.CreateElement("Assembly", "http://schemas.microsoft.com/WebPart/v2");
					xmlElement.InnerText = webPart2.GetType().Assembly.FullName.ToString();
					webPart2.UnknownXmlElements.Add(xmlElement);
					XmlElement xmlElement2 = xmlDocument.CreateElement("TypeName", "http://schemas.microsoft.com/WebPart/v2");
					xmlElement2.InnerText = webPart2.GetType().ToString();
					webPart2.UnknownXmlElements.Add(xmlElement2);
					webPart2.IsExporting = export;
					text = (shouldUTF8Encode ? webPart2.WriteXmlAsUtf8(shouldExcludeSpecialProperties) : webPart2.WriteXml(shouldExcludeSpecialProperties));
				}
			}
			finally
			{
				if (flag)
				{
					this.SetPersonalizationScope(PersonalizationScope.Shared);
					((SPWebPartPersonalization)base.Personalization).SetScope(this.m_personalizationScope);
				}
				webPart.ExportMode = exportMode;
			}
			return text;
		}

		// Token: 0x0601D4B6 RID: 119990 RVA: 0x00A0B2F8 File Offset: 0x00A094F8
		private static bool IsValidMetrics(Unit unitValue)
		{
			bool flag;
			switch (unitValue.Type)
			{
			case UnitType.Pixel:
			case UnitType.Point:
			case UnitType.Pica:
			case UnitType.Inch:
			case UnitType.Mm:
			case UnitType.Cm:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return flag;
		}

		// Token: 0x17009741 RID: 38721
		// (get) Token: 0x0601D4B7 RID: 119991 RVA: 0x00A0B338 File Offset: 0x00A09538
		internal static ArrayList RuntimeFilterStrings
		{
			get
			{
				if (SPWebPartManager.RuntimeFilter == null)
				{
					return null;
				}
				ArrayList arrayList = (ArrayList)SPWebPartManager.__runtimeFilterStringsHashtable[CultureInfo.CurrentUICulture.LCID];
				if (arrayList != null)
				{
					return arrayList;
				}
				try
				{
					arrayList = SPWebPartManager.RuntimeFilter.InitializeStrings(CultureInfo.CurrentUICulture);
				}
				catch
				{
				}
				if (!(SPWebPartManager.RuntimeFilter is IRuntimeFilter2))
				{
					if (arrayList == null || arrayList.Count != 4 || arrayList[0] == null || arrayList[1] == null || arrayList[2] == null || arrayList[3] == null)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidInitializeStrings"));
					}
				}
				else if (arrayList == null || arrayList.Count != 1 || arrayList[0] == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidInitializeStrings"));
				}
				SPWebPartManager.__runtimeFilterStringsHashtable[CultureInfo.CurrentUICulture.LCID] = arrayList;
				return arrayList;
			}
		}

		// Token: 0x0601D4B8 RID: 119992 RVA: 0x00A0B424 File Offset: 0x00A09624
		public static void SetIsIncludedFilter(WebPart part, string value)
		{
			if (SPWebPartManager.RuntimeFilter != null)
			{
				try
				{
					value = SPWebPartManager.RuntimeFilter.ValidateIsIncludedFilter(value);
				}
				catch
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("IsIncludedFilterValidationFailure", new object[] { SPWebPartManager.RuntimeFilterStrings[0] }));
				}
			}
			WebPart webPart = part as WebPart;
			if (webPart == null)
			{
				part.AuthorizationFilter = value;
				return;
			}
			webPart.AuthorizationFilterBase = value;
		}

		// Token: 0x0601D4B9 RID: 119993 RVA: 0x00A0B498 File Offset: 0x00A09698
		internal static bool GetAllowEditingInPersonalView(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			try
			{
				WebPartZone webPartZone = webPart.Zone as WebPartZone;
				if (webPartZone != null)
				{
					return webPartZone.AllowPersonalization;
				}
			}
			catch (NullReferenceException)
			{
			}
			return true;
		}

		// Token: 0x0601D4BA RID: 119994 RVA: 0x00A0B4E4 File Offset: 0x00A096E4
		internal static bool GetAllowLayoutChange(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			try
			{
				WebPartZoneBase zone = webPart.Zone;
				if (zone != null)
				{
					return zone.AllowLayoutChange;
				}
			}
			catch (NullReferenceException)
			{
			}
			return true;
		}

		// Token: 0x0601D4BB RID: 119995 RVA: 0x00A0B52C File Offset: 0x00A0972C
		internal bool GetAllowDelete(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (!this.IsWebPartOnPage(webPart))
			{
				return false;
			}
			bool flag = false;
			if (SPWebPartManager.GetAllowLayoutChange(webPart) || this.IsWikiWebpartZone(webPart.Zone))
			{
				flag = this.GetPermissions(webPart) == Permissions.AllProperties;
			}
			return flag;
		}

		// Token: 0x0601D4BC RID: 119996 RVA: 0x00A0B578 File Offset: 0x00A09778
		internal bool? GetSafeAgainstScriptAttachedProperty(WebPart webPart)
		{
			SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(webPart, "SafeAgainstScript");
			if (spattachedProperty != null)
			{
				return new bool?((bool)spattachedProperty.Value);
			}
			return null;
		}

		// Token: 0x0601D4BD RID: 119997 RVA: 0x00A0B5B4 File Offset: 0x00A097B4
		public Permissions GetPermissions(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (this.CustomToolPaneShowing)
			{
				return Permissions.AllProperties;
			}
			WebPart webPart2 = webPart as WebPart;
			if (!this.IsWebPartOnPage(webPart) || (webPart2 != null && webPart2.InAfterDeserialize))
			{
				return Permissions.None;
			}
			SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(webPart, "Permissions");
			if (spattachedProperty == null)
			{
				bool flag = true;
				bool flag2 = true;
				bool flag3 = true;
				if (this.m_onPage)
				{
					flag3 = webPart.AllowEdit;
					WebPartZone webPartZone = webPart.Zone as WebPartZone;
					if (webPartZone != null)
					{
						flag = webPartZone.AllowPersonalization;
						flag2 = webPartZone.AllowCustomization;
					}
				}
				Permissions permissions;
				if (!this.CustomizationMode && this.CanPersonalizeWebParts && flag)
				{
					if (SPWebPartManager.GetSPWebPartType(webPart) == WebPartType.OnlyForMe)
					{
						permissions = Permissions.AllProperties;
					}
					else if (flag3)
					{
						permissions = Permissions.PersonalProperties;
					}
					else
					{
						permissions = Permissions.None;
					}
				}
				else if (((this.CustomizationMode && this.CanCustomizePages) || this.ForWebPartRender) && flag2)
				{
					permissions = Permissions.AllProperties;
				}
				else
				{
					permissions = Permissions.None;
				}
				spattachedProperty = new SPAttachedProperty(permissions, false, PersonalizationScope.Shared);
				this.AttachedProperties.Set(webPart, "Permissions", spattachedProperty);
			}
			return (Permissions)spattachedProperty.Value;
		}

		// Token: 0x17009742 RID: 38722
		// (get) Token: 0x0601D4BE RID: 119998 RVA: 0x00A0B6C4 File Offset: 0x00A098C4
		internal bool CustomToolPaneShowing
		{
			get
			{
				return this.toolPane != null && this.toolPane.InCustomToolPane;
			}
		}

		// Token: 0x0601D4BF RID: 119999 RVA: 0x00A0B6E9 File Offset: 0x00A098E9
		protected override WebPart CopyWebPart(WebPart webPart)
		{
			return webPart;
		}

		// Token: 0x0601D4C0 RID: 120000 RVA: 0x00A0B6EC File Offset: 0x00A098EC
		internal void CacheWriteInternal(Guid storageKey, byte[] cacheData, Storage storage, bool omCall)
		{
			if (cacheData != null && (cacheData.Length < 0 || cacheData.Length > 2147483647))
			{
				throw new ArgumentOutOfRangeException();
			}
			WebPart webPart = this.ThrowIfInvalidStorageKey(storageKey);
			if (storage == Storage.None)
			{
				storage = ((WebPartType.Shared == SPWebPartManager.GetSPWebPartType(webPart)) ? Storage.Shared : Storage.Personal);
			}
			if (Storage.Personal != storage || this.CanPersonalizeWebParts)
			{
				if (PersonalizationScope.Shared != this.m_personalizationScope || Storage.Shared != storage)
				{
					if (this.m_personalizationScope != PersonalizationScope.User)
					{
						return;
					}
				}
				try
				{
					if (this.m_personalizationScope == PersonalizationScope.User && Storage.Personal == storage)
					{
						this.ThrowIfCantModifyZone(this.GetZoneID(webPart), false);
					}
				}
				catch
				{
					return;
				}
				this.Web.Request.UpdateWebPartCache(this.Web.Url, storage == Storage.Shared, storageKey.ToString().ToUpper(CultureInfo.InvariantCulture), ref cacheData, omCall);
			}
		}

		// Token: 0x0601D4C1 RID: 120001 RVA: 0x00A0B7B8 File Offset: 0x00A099B8
		internal void CacheWriteInternal(Guid storageKey, byte[] cacheData, Storage storage)
		{
			this.CacheWriteInternal(storageKey, cacheData, storage, false);
		}

		// Token: 0x0601D4C2 RID: 120002 RVA: 0x00A0B7C4 File Offset: 0x00A099C4
		internal void CacheWrite(Guid storageKey, byte[] cacheData, Storage storage)
		{
			this.CacheWriteInternal(storageKey, cacheData, storage, true);
		}

		// Token: 0x0601D4C3 RID: 120003 RVA: 0x00A0B7D0 File Offset: 0x00A099D0
		internal bool CanEditWebPartProperties(WebPart part)
		{
			return part != null && part.Zone != null && this.GetPermissions(part) != Permissions.None && !(part is ErrorWebPart) && (!(part is TitleBarWebPart) || this.CustomizationMode);
		}

		// Token: 0x0601D4C4 RID: 120004 RVA: 0x00A0B808 File Offset: 0x00A09A08
		internal void InitWebPartMobileRenderingAdapters(HttpBrowserCapabilities browser)
		{
			if (browser == null)
			{
				throw new ArgumentNullException("browser");
			}
			if (this.m_webPartMobileAdapters == null && browser.Adapters != null)
			{
				Type typeFromHandle = typeof(WebPart);
				this.m_webPartMobileAdapters = new Dictionary<string, string>();
				foreach (object obj in browser.Adapters.Keys)
				{
					string text = (string)obj;
					Type type = Type.GetType(text);
					if (type.IsSubclassOf(typeFromHandle))
					{
						string text2 = browser.Adapters[text] as string;
						this.m_webPartMobileAdapters.Add(text, text2);
					}
				}
			}
		}

		// Token: 0x0601D4C5 RID: 120005 RVA: 0x00A0B8D0 File Offset: 0x00A09AD0
		internal bool HasMobileRenderingAdapter(WebPart aspWebPart)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException("aspWebPart");
			}
			bool flag = false;
			HttpRequest httpRequest = (this.IsContextCurrentValid ? HttpContext.Current.Request : null);
			if (httpRequest != null && httpRequest.Browser != null)
			{
				this.InitWebPartMobileRenderingAdapters(httpRequest.Browser);
				Type type = aspWebPart.GetType();
				if (null != type)
				{
					flag = this.m_webPartMobileAdapters.ContainsKey(type.AssemblyQualifiedName);
				}
			}
			return flag;
		}

		// Token: 0x0601D4C6 RID: 120006 RVA: 0x00A0B940 File Offset: 0x00A09B40
		internal void SetMobileIsClosed(WebPart aspWebPart, bool isClosed)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException("aspWebPart");
			}
			string mobileIsClosedProperty = WebPartMobileUtility.MobileIsClosedProperty;
			SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(aspWebPart, mobileIsClosedProperty);
			if (spattachedProperty == null && isClosed)
			{
				spattachedProperty = new SPAttachedProperty(true, true, PersonalizationScope.Shared);
				this.AttachedProperties.Set(aspWebPart, mobileIsClosedProperty, spattachedProperty);
				return;
			}
			if (spattachedProperty != null && !isClosed)
			{
				this.AttachedProperties.Remove(aspWebPart, mobileIsClosedProperty);
			}
		}

		// Token: 0x0601D4C7 RID: 120007 RVA: 0x00A0B9A8 File Offset: 0x00A09BA8
		internal void SetMobileZoneIndex(WebPart aspWebPart, uint zoneIndex)
		{
			if (aspWebPart == null)
			{
				throw new ArgumentNullException();
			}
			string mobileZoneIndexProperty = WebPartMobileUtility.MobileZoneIndexProperty;
			SPAttachedProperty spattachedProperty = new SPAttachedProperty(zoneIndex, true, PersonalizationScope.Shared);
			this.AttachedProperties.Set(aspWebPart, mobileZoneIndexProperty, spattachedProperty);
		}

		// Token: 0x0601D4C8 RID: 120008 RVA: 0x00A0B9E0 File Offset: 0x00A09BE0
		internal void InitWebPartsInMobilePage()
		{
			if (this.m_webPartsInMobilePage != null || this.m_closedWebPartsInMobilePage != null)
			{
				return;
			}
			int num = ((this.WebPartZoneIds != null) ? this.WebPartZoneIds.Length : (-1));
			if (num == -1)
			{
				return;
			}
			this.m_webPartsInMobilePage = new List<WebPart>[num + 1];
			this.m_closedWebPartsInMobilePage = new List<WebPart>[num + 1];
			foreach (object obj in this.SupersetWebParts)
			{
				WebPart webPart = (WebPart)obj;
				if (webPart != null && !webPart.IsClosed && this.HasMobileRenderingAdapter(webPart) && (!(webPart is XsltListViewWebPart) || WebPartMobileUtility.IsMobileEnabledXsltLvwp(webPart)) && (!(webPart is ListViewWebPart) || WebPartMobileUtility.IsMobileEnabledLvwp(webPart)))
				{
					SPAttachedProperty spattachedProperty = this.AttachedProperties.Get(webPart, WebPartMobileUtility.MobileIsClosedProperty);
					SPAttachedProperty spattachedProperty2 = this.AttachedProperties.Get(webPart, WebPartMobileUtility.ZoneIdProperty);
					if (!this.m_useMobileZoneIndexSort)
					{
						SPAttachedProperty spattachedProperty3 = this.AttachedProperties.Get(webPart, WebPartMobileUtility.MobileZoneIndexProperty);
						if (spattachedProperty3 != null)
						{
							this.m_useMobileZoneIndexSort = true;
						}
					}
					int num2 = Array.IndexOf<object>(this.WebPartZoneIds, spattachedProperty2.Value);
					if (-1 == num2)
					{
						num2 = num;
					}
					if (spattachedProperty == null)
					{
						if (this.m_webPartsInMobilePage[num2] == null)
						{
							this.m_webPartsInMobilePage[num2] = new List<WebPart>();
						}
						this.m_webPartsInMobilePage[num2].Add(webPart);
					}
					else
					{
						if (this.m_closedWebPartsInMobilePage[num2] == null)
						{
							this.m_closedWebPartsInMobilePage[num2] = new List<WebPart>();
						}
						this.m_closedWebPartsInMobilePage[num2].Add(webPart);
					}
				}
			}
		}

		// Token: 0x0601D4C9 RID: 120009 RVA: 0x00A0BB90 File Offset: 0x00A09D90
		internal string GetDisplayTitleInMobilePage(WebPart webPart, bool includeClosedWebParts)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (!this._allowCreateDisplayTitles)
			{
				return string.Empty;
			}
			if (this._displayTitles == null)
			{
				this.InitWebPartsInMobilePage();
				if (includeClosedWebParts)
				{
					this._displayTitles = SPWebPartManager.CreateDisplayTitles(this.AllWebPartsInMobilePage, true);
				}
				else
				{
					this._displayTitles = SPWebPartManager.CreateDisplayTitles(this.WebPartsInMobilePage, true);
				}
			}
			return (string)this._displayTitles[webPart];
		}

		// Token: 0x17009743 RID: 38723
		// (get) Token: 0x0601D4CA RID: 120010 RVA: 0x00A0BC04 File Offset: 0x00A09E04
		internal IList<WebPart> WebPartsInMobilePage
		{
			get
			{
				List<WebPart> list = null;
				if (this.m_webPartsInMobilePage != null)
				{
					list = new List<WebPart>();
					foreach (List<WebPart> list2 in this.m_webPartsInMobilePage)
					{
						if (list2 != null && list2.Count != 0)
						{
							if (!this.m_useMobileZoneIndexSort)
							{
								list2.Sort(new WebPartZoneIndexComparer());
							}
							list.AddRange(list2);
						}
					}
				}
				if (this.m_useMobileZoneIndexSort)
				{
					WebPartMobileZoneIndexComparer webPartMobileZoneIndexComparer = new WebPartMobileZoneIndexComparer((uint)list.Count, this.AttachedProperties);
					list.Sort(webPartMobileZoneIndexComparer);
				}
				return list;
			}
		}

		// Token: 0x17009744 RID: 38724
		// (get) Token: 0x0601D4CB RID: 120011 RVA: 0x00A0BC88 File Offset: 0x00A09E88
		internal IList<WebPart> AllWebPartsInMobilePage
		{
			get
			{
				List<WebPart> list = null;
				if (this.m_AllWebPartsInMobilePage == null)
				{
					if (this.m_webPartsInMobilePage != null && this.m_closedWebPartsInMobilePage != null)
					{
						list = new List<WebPart>();
						foreach (List<WebPart> list2 in this.m_webPartsInMobilePage)
						{
							if (list2 != null && list2.Count != 0)
							{
								list.AddRange(list2);
							}
						}
						foreach (List<WebPart> list3 in this.m_closedWebPartsInMobilePage)
						{
							if (list3 != null && list3.Count != 0)
							{
								list.AddRange(list3);
							}
						}
					}
					this.m_AllWebPartsInMobilePage = list;
				}
				return this.m_AllWebPartsInMobilePage;
			}
		}

		// Token: 0x17009745 RID: 38725
		// (get) Token: 0x0601D4CC RID: 120012 RVA: 0x00A0BD28 File Offset: 0x00A09F28
		internal IList<WebPart> ClosedWebPartsInMobilePage
		{
			get
			{
				List<WebPart> list = null;
				if (this.m_closedWebPartsInMobilePage != null)
				{
					list = new List<WebPart>();
					foreach (List<WebPart> list2 in this.m_closedWebPartsInMobilePage)
					{
						if (list2 != null && list2.Count != 0)
						{
							list2.Sort(new WebPartZoneIndexComparer());
							list.AddRange(list2);
						}
					}
				}
				return list;
			}
		}

		// Token: 0x0601D4CD RID: 120013 RVA: 0x00A0BD7C File Offset: 0x00A09F7C
		public static WebPart CreateWebPartFromList(SPList list)
		{
			return SPWebPartManager.CreateWebPartFromList(list, false);
		}

		// Token: 0x0601D4CE RID: 120014 RVA: 0x00A0BD88 File Offset: 0x00A09F88
		public static WebPart CreateWebPartFromList(SPList list, bool forCustomToolpane)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			WebPart webPart;
			if (SPWebPartManager.UseDataView(list, null, forCustomToolpane))
			{
				XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
				xsltListViewWebPart.ListName = list.InternalName;
				if (SPContext.Current != null && SPContext.Current.Web != null && list.ParentWeb.ID != SPContext.Current.Web.ID)
				{
					xsltListViewWebPart.WebId = list.ParentWeb.ID;
				}
				webPart = xsltListViewWebPart;
			}
			else
			{
				ListViewWebPart listViewWebPart = new ListViewWebPart();
				listViewWebPart.ListName = list.InternalName;
				if (SPContext.Current != null && SPContext.Current.Web != null && list.ParentWeb.ID != SPContext.Current.Web.ID)
				{
					listViewWebPart.WebId = list.ParentWeb.ID;
				}
				webPart = listViewWebPart;
			}
			webPart.Title = list.Title;
			webPart.Description = list.Description;
			webPart.CatalogIconImageUrl = list.ImageUrl;
			if (!string.IsNullOrEmpty(list.DefaultViewUrl))
			{
				webPart.TitleUrl = list.DefaultViewUrl;
			}
			SPWeb spweb = null;
			if (webPart != null && webPart.Web != null)
			{
				spweb = webPart.Web;
			}
			else if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				spweb = SPContext.Current.Web;
			}
			string text;
			if (spweb != null && !SPWebPartManager.CanUserScript(spweb) && webPart != null && spweb.SafeControls != null && !spweb.SafeControls.SafeAgainstScript(webPart.GetType(), out text))
			{
				throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text));
			}
			return webPart;
		}

		// Token: 0x0601D4CF RID: 120015 RVA: 0x00A0BF0C File Offset: 0x00A0A10C
		private void WriteWebPartManagerEngagementEvent(string eventName)
		{
			int num = 0;
			if (SPContext.IsCurrentContextInitialized && SPContext.Current.Web != null)
			{
				SPWeb web = SPContext.Current.Web;
				num = web.WebTemplateId;
			}
			SPUserEngagement.WriteLog(eventName, new Dictionary<string, object> { { "WebTemplateId", num } });
		}

		// Token: 0x04018858 RID: 100440
		private const string WebPartPageScriptKey = "WebPartPageScript";

		// Token: 0x04018859 RID: 100441
		private const string WPSCScriptBlock = "WPSCScriptBlock";

		// Token: 0x0401885A RID: 100442
		private const string DdscConnectionXml = "DdscConnectionXml";

		// Token: 0x0401885B RID: 100443
		internal const string DisplayCommunicationError = "MSO_DisplayCommError";

		// Token: 0x0401885C RID: 100444
		private const string OldPartLabel = "oldpart";

		// Token: 0x0401885D RID: 100445
		private const string OldPartIdLabel = "oldpartID";

		// Token: 0x0401885E RID: 100446
		internal const string WikiZone_ID = "wpz";

		// Token: 0x0401885F RID: 100447
		internal const string WikiZoneWebPartStorageIdFieldName = "_wpcmWpid";

		// Token: 0x04018860 RID: 100448
		internal const string Javascript = "javascript:";

		// Token: 0x04018861 RID: 100449
		internal const string JavascriptLayoutQualifier = "javascript:MSOLayout_";

		// Token: 0x04018862 RID: 100450
		internal const string WebPartPageQualifier = "MSOWebPartPage_";

		// Token: 0x04018863 RID: 100451
		internal const string SPWebPartManagerQualifier = "MSOSPWebPartManager_";

		// Token: 0x04018864 RID: 100452
		internal const string LayoutQualifier = "MSOLayout_";

		// Token: 0x04018865 RID: 100453
		internal const string OpenMenuFunctionName = "OpenWebPartMenu";

		// Token: 0x04018866 RID: 100454
		internal const string OpenMenuFromChildLinkFunctionName = "OpenWebPartMenuFromLink";

		// Token: 0x04018867 RID: 100455
		internal const string SetModeFunctionName = "MSOMode_SetMode";

		// Token: 0x04018868 RID: 100456
		internal const string MinimizeRestoreFunctionName = "MSOLayout_MinimizeRestore";

		// Token: 0x04018869 RID: 100457
		internal const string MinimizeRestoreToolPartFunctionName = "javascript:MSOLayout_MinimizeRestoreToolPart";

		// Token: 0x0401886A RID: 100458
		internal const string RemoveFunctionName = "MSOLayout_RemoveWebPart";

		// Token: 0x0401886B RID: 100459
		internal const string DownLevelSuffix = "DownLevel";

		// Token: 0x0401886C RID: 100460
		internal const string ToggleLayoutFunctionName = "MSOLayout_ToggleLayoutMode";

		// Token: 0x0401886D RID: 100461
		internal const string DesignViewFieldName = "MSOLayout_InDesignMode";

		// Token: 0x0401886E RID: 100462
		internal const string _layoutChangesFieldName = "MSOLayout_LayoutChanges";

		// Token: 0x0401886F RID: 100463
		internal const string _displayModeFieldName = "MSOSPWebPartManager_DisplayModeName";

		// Token: 0x04018870 RID: 100464
		internal const string _oldDisplayModeFieldName = "MSOSPWebPartManager_OldDisplayModeName";

		// Token: 0x04018871 RID: 100465
		internal const string _oldSelectedStorageKeyFieldName = "MSOSPWebPartManager_OldSelectedStorageKeyName";

		// Token: 0x04018872 RID: 100466
		private const string _displayModeURLParam = "DisplayMode";

		// Token: 0x04018873 RID: 100467
		internal const string _startWebPartEditingFieldName = "MSOSPWebPartManager_StartWebPartEditingName";

		// Token: 0x04018874 RID: 100468
		internal const string _endWebPartEditingFieldName = "MSOSPWebPartManager_EndWebPartEditing";

		// Token: 0x04018875 RID: 100469
		private const string _exitingDesignModeFieldName = "MSOSPWebPartManager_ExitingDesignMode";

		// Token: 0x04018876 RID: 100470
		private const string ToolPaneViewParam = "ToolPaneView";

		// Token: 0x04018877 RID: 100471
		private const string _restoreDefaultsFieldName = "MSOWebPartPage_RestorePageDefault";

		// Token: 0x04018878 RID: 100472
		internal const string WebPartDataOriginKey = "WebPartDataOrigin";

		// Token: 0x04018879 RID: 100473
		internal const string RemoveOnClickPrefix = "javascript:MSOLayout_RemoveWebPart(";

		// Token: 0x0401887A RID: 100474
		internal const string RemoveOnClickDownLevelPrefix = "javascript:MSOLayout_RemoveWebPartDownLevel(";

		// Token: 0x0401887B RID: 100475
		internal const string RemoveOnClickSuffix = ")";

		// Token: 0x0401887C RID: 100476
		internal const string ShowErrorDetails = "javascript:MSOLayout_ShowErrorDetails()";

		// Token: 0x0401887D RID: 100477
		internal const string HideErrorDetails = "javascript:MSOLayout_HideErrorDetails()";

		// Token: 0x0401887E RID: 100478
		private const string WebPartComponentsVarName = "_spWebPartComponents";

		// Token: 0x0401887F RID: 100479
		private static Guid refactorRegisterRibbonTabsKillSwitch = new Guid("{47933329-1C90-4C07-A785-B07994C1BF46}");

		// Token: 0x04018880 RID: 100480
		private SPWebPartConnectionCollection m_spStaticConnections;

		// Token: 0x04018881 RID: 100481
		private SPWebPartConnectionCollection m_spDynamicConnections;

		// Token: 0x04018882 RID: 100482
		private SPWebPartConnectionCollection m_spWebPartConnections;

		// Token: 0x04018883 RID: 100483
		private IDictionary m_providerConnectionPointsCache;

		// Token: 0x04018884 RID: 100484
		private IDictionary m_consumerConnectionPointsCache;

		// Token: 0x04018885 RID: 100485
		private string m_clientConnectionXml;

		// Token: 0x04018886 RID: 100486
		private bool m_hasDataChanged;

		// Token: 0x04018887 RID: 100487
		private SPWeb m_web;

		// Token: 0x04018888 RID: 100488
		private int _wpid;

		// Token: 0x04018889 RID: 100489
		[ThreadStatic]
		private static Hashtable temp = null;

		// Token: 0x0401888A RID: 100490
		private SPWeb _rootWeb;

		// Token: 0x0401888B RID: 100491
		private bool _rootWebAccessDenied;

		// Token: 0x0401888C RID: 100492
		private SharePointDataProvider _dataProvider;

		// Token: 0x0401888D RID: 100493
		private IDictionary m_outsideZoneWebPartsHash;

		// Token: 0x0401888E RID: 100494
		private ArrayList m_insideAndOutsideZoneWebParts;

		// Token: 0x0401888F RID: 100495
		private ArrayList m_connectionWebParts;

		// Token: 0x04018890 RID: 100496
		private IDictionary _webPartInterfaceGroups;

		// Token: 0x04018891 RID: 100497
		internal ArrayList _webPartZones;

		// Token: 0x04018892 RID: 100498
		private string _connectionError = string.Empty;

		// Token: 0x04018893 RID: 100499
		internal ConnectionDesigner ConnectionDesigner;

		// Token: 0x04018894 RID: 100500
		private bool _hasInZoneConnectibleParts;

		// Token: 0x04018895 RID: 100501
		private bool _validZonesForSettings;

		// Token: 0x04018896 RID: 100502
		private bool _validZonesAvailableAdd;

		// Token: 0x04018897 RID: 100503
		private bool _validZonesAvailableLayout;

		// Token: 0x04018898 RID: 100504
		private bool _validZonesAvailableEdit;

		// Token: 0x04018899 RID: 100505
		private bool _validSwitchModes;

		// Token: 0x0401889A RID: 100506
		private bool _zonePropertiesChecked;

		// Token: 0x0401889B RID: 100507
		private bool _allowGlobalCatalogSet;

		// Token: 0x0401889C RID: 100508
		private bool _allowGlobalCatalog;

		// Token: 0x0401889D RID: 100509
		private ConnectionRuntime _connectionsRuntime;

		// Token: 0x0401889E RID: 100510
		private ArrayList _v2Connections;

		// Token: 0x0401889F RID: 100511
		private bool _v2ConnectionsLoaded;

		// Token: 0x040188A0 RID: 100512
		private bool _forWpRender;

		// Token: 0x040188A1 RID: 100513
		internal static string PostbackSourceFieldName = "MSOWebPartPage_PostbackSource";

		// Token: 0x040188A2 RID: 100514
		private static AssemblyName[] SharepointAssemblyNames = new AssemblyName[]
		{
			new AssemblyName("Microsoft.SharePoint, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"),
			new AssemblyName("Microsoft.SharePoint, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"),
			new AssemblyName("Microsoft.SharePoint, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"),
			new AssemblyName("Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")
		};

		// Token: 0x040188A3 RID: 100515
		internal static string _sharedFieldName = "MSOWebPartPage_Shared";

		// Token: 0x040188A4 RID: 100516
		internal string ErrorMessage = string.Empty;

		// Token: 0x040188A5 RID: 100517
		internal bool WebPartMenuRendered;

		// Token: 0x040188A6 RID: 100518
		internal bool HeaderPartMenuRendered;

		// Token: 0x040188A7 RID: 100519
		private BoolTriState _isContextCurrentValid;

		// Token: 0x040188A8 RID: 100520
		private bool _disableMenus;

		// Token: 0x040188A9 RID: 100521
		private bool _downLevelRender;

		// Token: 0x040188AA RID: 100522
		private BrowserType _currentBrowser = BrowserType.None;

		// Token: 0x040188AB RID: 100523
		private bool _isIEBrowser;

		// Token: 0x040188AC RID: 100524
		private Guid _explicitStorageKey = Guid.Empty;

		// Token: 0x040188AD RID: 100525
		private BoolTriState _inDesignModeFormField;

		// Token: 0x040188AE RID: 100526
		internal static IRuntimeFilter RuntimeFilter;

		// Token: 0x040188AF RID: 100527
		private static string s_runtimeFilterInitErrorString;

		// Token: 0x040188B0 RID: 100528
		private SafeForScriptingManager m_safeForScriptingManager;

		// Token: 0x040188B1 RID: 100529
		private SPWebPartManager m_rawWebPartManager;

		// Token: 0x040188B2 RID: 100530
		private IDictionary _displayTitles;

		// Token: 0x040188B3 RID: 100531
		private IDictionary _displayTitlesForToolTip;

		// Token: 0x040188B4 RID: 100532
		private bool _allowCreateDisplayTitles;

		// Token: 0x040188B5 RID: 100533
		private bool _pageInitComplete;

		// Token: 0x040188B6 RID: 100534
		private SPAttachedProperties m_attachedProperties;

		// Token: 0x040188B7 RID: 100535
		internal SPWebPartCollectionInitialState m_initialState;

		// Token: 0x040188B8 RID: 100536
		private string m_requestedFileHash;

		// Token: 0x040188B9 RID: 100537
		private SPFileLevel m_fileLevel;

		// Token: 0x040188BA RID: 100538
		private Guid m_docId;

		// Token: 0x040188BB RID: 100539
		private WebPartDataSet m_webPartDataSet;

		// Token: 0x040188BC RID: 100540
		private object[,] m_connectionDataList;

		// Token: 0x040188BD RID: 100541
		private IServerDocumentDesigner _documentDesigner;

		// Token: 0x040188BE RID: 100542
		private List<SPWebPartManager.CompressedWebPart> m_compressedWebPartsToSave;

		// Token: 0x040188BF RID: 100543
		private int m_personalizationCount;

		// Token: 0x040188C0 RID: 100544
		private Uri m_fullUrl;

		// Token: 0x040188C1 RID: 100545
		private PersonalizationScope m_personalizationScope;

		// Token: 0x040188C2 RID: 100546
		private UserMode m_userMode;

		// Token: 0x040188C3 RID: 100547
		private WebPart.SaveWebPartCallback m_saveWebPartCallback;

		// Token: 0x040188C4 RID: 100548
		private SPLimitedWebPartManager m_limitedWebPartManager;

		// Token: 0x040188C5 RID: 100549
		private static SPWebPartManager m_staticWebPartManager;

		// Token: 0x040188C6 RID: 100550
		private bool m_onPage;

		// Token: 0x040188C7 RID: 100551
		private bool m_partsCreated;

		// Token: 0x040188C8 RID: 100552
		private bool m_isValid;

		// Token: 0x040188C9 RID: 100553
		private HybridDictionary m_registeredWebParts;

		// Token: 0x040188CA RID: 100554
		private HybridDictionary m_registeredWebPartIds;

		// Token: 0x040188CB RID: 100555
		private ArrayList m_closedWebParts;

		// Token: 0x040188CC RID: 100556
		private int m_closedWebPartCount;

		// Token: 0x040188CD RID: 100557
		private bool m_uninitalizedClosedWebParts;

		// Token: 0x040188CE RID: 100558
		private IList m_unauthorizedWebParts;

		// Token: 0x040188CF RID: 100559
		private bool m_authorizationFilterRun;

		// Token: 0x040188D0 RID: 100560
		private SPLimitedWebPartManager m_wpm;

		// Token: 0x040188D1 RID: 100561
		private StringBuilder m_textBlocks;

		// Token: 0x040188D2 RID: 100562
		private string[] m_webPartZoneIds;

		// Token: 0x040188D3 RID: 100563
		private static WebPartDisplayMode m_gallerySearchDisplayMode = new GallerySearchToolPaneDisplayMode();

		// Token: 0x040188D4 RID: 100564
		private static WebPartDisplayMode m_importDisplayMode = new ImportToolPaneDisplayMode();

		// Token: 0x040188D5 RID: 100565
		private static WebPartDisplayMode m_navigationDisplayMode = new NavigationToolPaneDisplayMode();

		// Token: 0x040188D6 RID: 100566
		private static WebPartDisplayMode m_downLevelWebPartMenuDisplayMode = new DownLevelWebPartMenuToolPaneDisplayMode();

		// Token: 0x040188D7 RID: 100567
		private static WebPartDisplayMode m_toolPaneErrorDisplayMode = new ToolPaneErrorToolPaneDisplayMode();

		// Token: 0x040188D8 RID: 100568
		private static WebPartDisplayMode m_extensibleViewDisplayMode = new ExtensibleViewToolPaneDisplayMode();

		// Token: 0x040188D9 RID: 100569
		private static Hashtable __runtimeFilterStringsHashtable;

		// Token: 0x040188DA RID: 100570
		private bool m_disableSafeControlsCheck;

		// Token: 0x040188DB RID: 100571
		internal ToolPane toolPane;

		// Token: 0x040188DC RID: 100572
		private SPWebPartConnectionCollection scoopedConnections;

		// Token: 0x040188DD RID: 100573
		private List<string> brokenConnections;

		// Token: 0x040188DE RID: 100574
		private bool m_spConnectionsLoadedFromDB;

		// Token: 0x040188DF RID: 100575
		private string m_importedZoneId;

		// Token: 0x040188E0 RID: 100576
		internal WebPartDisplayMode m_pageDisplayMode;

		// Token: 0x040188E1 RID: 100577
		internal bool IsBasicPage;

		// Token: 0x040188E2 RID: 100578
		private ArrayList m_pendingChangesList;

		// Token: 0x040188E3 RID: 100579
		private WebPartDisplayMode _oldDisplayMode;

		// Token: 0x040188E4 RID: 100580
		private bool m_ignoreHiddenFieldDisplayModeValue;

		// Token: 0x040188E5 RID: 100581
		private Microsoft.SharePoint.WebPartPages.Menu _defaultWebPartMenu;

		// Token: 0x040188E6 RID: 100582
		private SPWebPartCollection m_spWebParts;

		// Token: 0x040188E7 RID: 100583
		private Dictionary<WebPart, SPWebPartManager.WebPartContextualInfoEx> m_contextualInfos;

		// Token: 0x040188E8 RID: 100584
		private Guid? _oldSelectedStorageKey;

		// Token: 0x040188E9 RID: 100585
		private bool? _startWebPartEditingHiddenFieldValue = null;

		// Token: 0x040188EA RID: 100586
		private bool? _endWebPartEditingHiddenFieldValue = null;

		// Token: 0x040188EB RID: 100587
		private bool? _exitingDesignModeHiddenFieldValue = null;

		// Token: 0x040188EC RID: 100588
		private SPWebPartConnectionCollection _spIgnoredCrossPageConnections;

		// Token: 0x040188ED RID: 100589
		private bool m_isSPWebPartConnectionsDirty;

		// Token: 0x040188EE RID: 100590
		private bool m_openClosedPart;

		// Token: 0x040188EF RID: 100591
		internal static string dataViewKey = SPUtilityInternal.VKEY_FPSEVer + "\\DataView";

		// Token: 0x040188F0 RID: 100592
		private static Guid WebPartAddPermCheckKillSwitch = new Guid("c3e74644-5c63-489d-8fe2-76d461feec65");

		// Token: 0x040188F1 RID: 100593
		private Dictionary<string, string> m_webPartMobileAdapters;

		// Token: 0x040188F2 RID: 100594
		private bool m_useMobileZoneIndexSort;

		// Token: 0x040188F3 RID: 100595
		private List<WebPart>[] m_webPartsInMobilePage;

		// Token: 0x040188F4 RID: 100596
		private List<WebPart> m_AllWebPartsInMobilePage;

		// Token: 0x040188F5 RID: 100597
		private List<WebPart>[] m_closedWebPartsInMobilePage;

		// Token: 0x02002F30 RID: 12080
		internal class ClosedWebPartsEnumerator : IEnumerator, IEnumerable
		{
			// Token: 0x0601D4D0 RID: 120016 RVA: 0x00A0BF5E File Offset: 0x00A0A15E
			internal ClosedWebPartsEnumerator(SPWebPartManager webPartManager)
			{
				if (webPartManager == null)
				{
					throw new ArgumentNullException();
				}
				this.m_webPartManager = webPartManager;
				this.m_webParts = webPartManager.WebParts;
				this.m_index = -1;
			}

			// Token: 0x17009746 RID: 38726
			// (get) Token: 0x0601D4D1 RID: 120017 RVA: 0x00A0BF89 File Offset: 0x00A0A189
			object IEnumerator.Current
			{
				get
				{
					return this.m_webParts[this.m_index];
				}
			}

			// Token: 0x0601D4D2 RID: 120018 RVA: 0x00A0BF9C File Offset: 0x00A0A19C
			bool IEnumerator.MoveNext()
			{
				for (int i = this.m_index + 1; i < this.m_webParts.Count; i++)
				{
					if (this.m_webParts[i].IsClosed)
					{
						this.m_index = i;
						return true;
					}
				}
				return false;
			}

			// Token: 0x0601D4D3 RID: 120019 RVA: 0x00A0BFE3 File Offset: 0x00A0A1E3
			void IEnumerator.Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x0601D4D4 RID: 120020 RVA: 0x00A0BFEC File Offset: 0x00A0A1EC
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new SPWebPartManager.ClosedWebPartsEnumerator(this.m_webPartManager);
			}

			// Token: 0x040188F6 RID: 100598
			private SPWebPartManager m_webPartManager;

			// Token: 0x040188F7 RID: 100599
			private WebPartCollection m_webParts;

			// Token: 0x040188F8 RID: 100600
			private int m_index;
		}

		// Token: 0x02002F31 RID: 12081
		internal struct CompressedWebPart
		{
			// Token: 0x0601D4D5 RID: 120021 RVA: 0x00A0BFF9 File Offset: 0x00A0A1F9
			public CompressedWebPart(WebPart part, int index)
			{
				this.m_part = part;
				this.m_index = index;
			}

			// Token: 0x040188F9 RID: 100601
			public WebPart m_part;

			// Token: 0x040188FA RID: 100602
			public int m_index;
		}

		// Token: 0x02002F32 RID: 12082
		internal class WebPartContextualInfoEx
		{
			// Token: 0x17009747 RID: 38727
			// (get) Token: 0x0601D4D6 RID: 120022 RVA: 0x00A0C009 File Offset: 0x00A0A209
			// (set) Token: 0x0601D4D7 RID: 120023 RVA: 0x00A0C011 File Offset: 0x00A0A211
			public WebPartContextualInfo WebPartContextualInfo { get; set; }

			// Token: 0x17009748 RID: 38728
			// (get) Token: 0x0601D4D8 RID: 120024 RVA: 0x00A0C01A File Offset: 0x00A0A21A
			// (set) Token: 0x0601D4D9 RID: 120025 RVA: 0x00A0C022 File Offset: 0x00A0A222
			public bool InitiallyVisible { get; set; }
		}

		// Token: 0x02002F33 RID: 12083
		internal class WebPartOrderComparer : IComparer
		{
			// Token: 0x0601D4DB RID: 120027 RVA: 0x00A0C033 File Offset: 0x00A0A233
			public int Compare(object x, object y)
			{
				return ((WebPart)x).ZoneIndex - ((WebPart)y).ZoneIndex;
			}
		}

		// Token: 0x02002F34 RID: 12084
		internal enum Deserializer
		{
			// Token: 0x040188FE RID: 100606
			XmlDeserializer,
			// Token: 0x040188FF RID: 100607
			MicrosoftWebDesigner
		}

		// Token: 0x02002F35 RID: 12085
		internal class BaseWebPart : WebPart
		{
		}
	}
}
