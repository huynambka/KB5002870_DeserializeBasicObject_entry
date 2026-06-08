using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200131C RID: 4892
	[ClientCallableType(Name = "RequestContext", ServerTypeId = "{3747ADCD-A3C3-41b9-BFAB-4A64DD2F1E0A}", Internal = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPContext
	{
		// Token: 0x17003A5A RID: 14938
		// (get) Token: 0x0600C2FF RID: 49919 RVA: 0x004EDEDC File Offset: 0x004EC0DC
		[ClientCallable]
		public static SPContext Current
		{
			get
			{
				SPContext spcontext = null;
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx))
					{
						ULS.SendTraceTag(6926747U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Calling SPContext.Current");
					}
					try
					{
						if (SPControl.GetContextWeb(httpContext) == null)
						{
							return null;
						}
					}
					catch (InvalidOperationException)
					{
						return null;
					}
					try
					{
						spcontext = SPContext.GetContext(httpContext);
					}
					catch (FileNotFoundException)
					{
					}
					catch (InvalidOperationException)
					{
					}
					return spcontext;
				}
				return spcontext;
			}
		}

		// Token: 0x17003A5B RID: 14939
		// (get) Token: 0x0600C300 RID: 49920 RVA: 0x004EDF6C File Offset: 0x004EC16C
		public static bool IsCurrentContextInitialized
		{
			get
			{
				bool flag = false;
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					ULS.SendTraceTag(4486045U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HttpContext is missing.");
					return flag;
				}
				if (httpContext.Items == null)
				{
					ULS.SendTraceTag(4486046U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "HttpContext is corrupt.");
					return flag;
				}
				try
				{
					if (SPControl.TryGetContextWeb(httpContext) == null)
					{
						return false;
					}
				}
				catch (InvalidOperationException)
				{
					return false;
				}
				object obj = httpContext.Items["DefaultSPContext"];
				if (obj == null)
				{
					ULS.SendTraceTag(4486047U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext is not initialized.");
					flag = false;
				}
				else if (!(obj is SPContext))
				{
					ULS.SendTraceTag(4486048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Non SPContext stored in HttpContext.");
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(4486049U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext is initialized.");
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17003A5C RID: 14940
		// (get) Token: 0x0600C301 RID: 49921 RVA: 0x004EE04C File Offset: 0x004EC24C
		internal HttpContext HttpRequestContext
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x17003A5D RID: 14941
		// (get) Token: 0x0600C302 RID: 49922 RVA: 0x004EE054 File Offset: 0x004EC254
		public bool HasRemoteContext
		{
			get
			{
				return this.GetRemoteContext() != null;
			}
		}

		// Token: 0x17003A5E RID: 14942
		// (get) Token: 0x0600C303 RID: 49923 RVA: 0x004EE062 File Offset: 0x004EC262
		internal bool IsGroupRemoteContext
		{
			get
			{
				return this.m_isGroupRemoteContext;
			}
		}

		// Token: 0x0600C304 RID: 49924 RVA: 0x004EE06C File Offset: 0x004EC26C
		[ClientCallableMethod]
		public SPContext GetRemoteContext()
		{
			SPContext spcontext = null;
			if (HttpContext.Current.Items.Contains("remoteContextEntry"))
			{
				return HttpContext.Current.Items["remoteContextEntry"] as SPContext;
			}
			string text = null;
			Guid empty = Guid.Empty;
			SPSite spsite = null;
			SPWeb spweb = null;
			bool flag = false;
			bool flag2 = false;
			Exception ex = null;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			try
			{
				flag = SPUtility.TryParseMountPointQueryStringParametersCheckSecurity(out empty2, out empty3, out empty4, true);
				if (!flag)
				{
					flag2 = SPUtility.TryParseGroupDocLibQueryStringParametersCheckSecurity(out text, out empty, false);
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			string text2 = ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query);
			if (flag || flag2 || ex != null)
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPContext.GetRemoteContext", TaggingUtilities.ReserveTag(6046301U), TaggingUtilities.ReserveTag(6046302U), TaggingUtilities.ReserveTag(6046303U), SPLogType.Engagement, null))
				{
					try
					{
						if (ex != null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046304U), ex, null);
						}
						else if (flag)
						{
							spcontext = this.CreateRemoteContextForMountedFolder(empty2, empty3, empty4, out spsite, out spweb, spreliabilityMonitor, text2);
						}
					}
					catch (Exception ex3)
					{
						string text3 = string.Format(CultureInfo.InvariantCulture, "SPContext.GetRemoteContext: exception thrown. Parameters:({0}). e:({1})", new object[] { text2, ex3 });
						spreliabilityMonitor.UnexpectedFailure(text3, null);
					}
				}
				if (spcontext != null)
				{
					this.RegisterForDisposal(spweb);
					this.RegisterForDisposal(spsite);
				}
				else
				{
					if (spweb != null)
					{
						spweb.Dispose();
					}
					if (spsite != null)
					{
						spsite.Dispose();
					}
				}
			}
			HttpContext.Current.Items.Add("remoteContextEntry", spcontext);
			return spcontext;
		}

		// Token: 0x0600C305 RID: 49925 RVA: 0x004EE24C File Offset: 0x004EC44C
		private SPContext CreateRemoteContextForMountedFolder(Guid remoteSiteId, Guid remoteWebId, Guid remoteFolderId, out SPSite site, out SPWeb web, SPReliabilityMonitor monitor, string paramsString)
		{
			SPContext spcontext = null;
			site = new SPSite(remoteSiteId);
			web = site.OpenWeb(remoteWebId);
			if (remoteFolderId == Guid.Empty)
			{
				spcontext = new SPContext(HttpContext.Current, 0, Guid.Empty, web);
				monitor.Success(null);
			}
			else
			{
				SPFolder folder = web.GetFolder(remoteFolderId);
				if (folder != null && folder.Exists)
				{
					spcontext = this.CreateRemoteContextInFolder(web, folder, monitor, paramsString);
				}
				else
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPContext.GetRemoteContext: remote folder does not exist. Parameters:({0})", new object[] { paramsString });
					monitor.ExpectedFailure(TaggingUtilities.ReserveTag(6046306U), text, null);
				}
			}
			return spcontext;
		}

		// Token: 0x0600C306 RID: 49926 RVA: 0x004EE2F4 File Offset: 0x004EC4F4
		private SPContext CreateRemoteContextInFolder(SPWeb web, SPFolder folder, SPReliabilityMonitor monitor, string paramsString)
		{
			SPContext spcontext = null;
			SPList documentLibrary = folder.DocumentLibrary;
			if (documentLibrary != null)
			{
				SPContextPageInfo spcontextPageInfo = new SPContextPageInfo();
				spcontextPageInfo.ItemId = 0;
				spcontextPageInfo.ListId = documentLibrary.ID;
				spcontext = new SPContext(HttpContext.Current, folder.Item, web);
				spcontext.m_list = documentLibrary;
				spcontext.ViewContext.View = documentLibrary.DefaultView;
				spcontext.ContextPageInfo = spcontextPageInfo;
				if (folder.Item == null)
				{
					spcontext.m_forceInvalidItemId = true;
				}
				monitor.Success(null);
			}
			else
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPContext.GetRemoteContext: remote folder is not in a document library. Parameters:({0})", new object[] { paramsString });
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046305U), text, null);
			}
			return spcontext;
		}

		// Token: 0x17003A5F RID: 14943
		// (get) Token: 0x0600C307 RID: 49927 RVA: 0x004EE3A2 File Offset: 0x004EC5A2
		// (set) Token: 0x0600C308 RID: 49928 RVA: 0x004EE3AA File Offset: 0x004EC5AA
		internal SiteMapNode SiteMapNode
		{
			get
			{
				return this.m_siteMapNode;
			}
			set
			{
				this.m_siteMapNode = value;
			}
		}

		// Token: 0x17003A60 RID: 14944
		// (get) Token: 0x0600C309 RID: 49929 RVA: 0x004EE3B3 File Offset: 0x004EC5B3
		internal HashSet<string> SetFields
		{
			get
			{
				return this.m_setFields;
			}
		}

		// Token: 0x17003A61 RID: 14945
		// (get) Token: 0x0600C30A RID: 49930 RVA: 0x004EE3BB File Offset: 0x004EC5BB
		public bool IsDesignTime
		{
			get
			{
				return this.m_isDesignTime;
			}
		}

		// Token: 0x17003A62 RID: 14946
		// (get) Token: 0x0600C30B RID: 49931 RVA: 0x004EE3C3 File Offset: 0x004EC5C3
		public bool IsRemoteAuthoringTime
		{
			get
			{
				return this.m_isRemoteAuthoringTime;
			}
		}

		// Token: 0x17003A63 RID: 14947
		// (get) Token: 0x0600C30C RID: 49932 RVA: 0x004EE3CB File Offset: 0x004EC5CB
		// (set) Token: 0x0600C30D RID: 49933 RVA: 0x004EE3D3 File Offset: 0x004EC5D3
		internal bool IsInsideDataView
		{
			get
			{
				return this.m_isInsideDataView;
			}
			set
			{
				this.m_isInsideDataView = value;
			}
		}

		// Token: 0x17003A64 RID: 14948
		// (get) Token: 0x0600C30E RID: 49934 RVA: 0x004EE3DC File Offset: 0x004EC5DC
		public bool HasDesignTimeContentType
		{
			get
			{
				return this.m_hasDesignTimeContentType;
			}
		}

		// Token: 0x17003A65 RID: 14949
		// (get) Token: 0x0600C30F RID: 49935 RVA: 0x004EE3E4 File Offset: 0x004EC5E4
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "Web")]
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = SPControl.GetContextWeb(this.m_context);
				}
				return this.m_web;
			}
		}

		// Token: 0x17003A66 RID: 14950
		// (get) Token: 0x0600C310 RID: 49936 RVA: 0x004EE405 File Offset: 0x004EC605
		// (set) Token: 0x0600C311 RID: 49937 RVA: 0x004EE40D File Offset: 0x004EC60D
		internal SPGroup DelegatedAdmins
		{
			get
			{
				return this.m_delegatedAdmins;
			}
			set
			{
				this.m_delegatedAdmins = value;
			}
		}

		// Token: 0x17003A67 RID: 14951
		// (get) Token: 0x0600C312 RID: 49938 RVA: 0x004EE416 File Offset: 0x004EC616
		public SPRegionalSettings RegionalSettings
		{
			get
			{
				if (this.Web.CurrentUser != null && this.Web.CurrentUser.RegionalSettings != null)
				{
					return this.Web.CurrentUser.RegionalSettings;
				}
				return this.Web.RegionalSettings;
			}
		}

		// Token: 0x17003A68 RID: 14952
		// (get) Token: 0x0600C313 RID: 49939 RVA: 0x004EE453 File Offset: 0x004EC653
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "Site")]
		public SPSite Site
		{
			get
			{
				if (this.Web != null)
				{
					return this.Web.Site;
				}
				return null;
			}
		}

		// Token: 0x17003A69 RID: 14953
		// (get) Token: 0x0600C314 RID: 49940 RVA: 0x004EE46A File Offset: 0x004EC66A
		internal bool IsReadOnly
		{
			get
			{
				return this.Site != null && this.Site.ReadOnly;
			}
		}

		// Token: 0x17003A6A RID: 14954
		// (get) Token: 0x0600C315 RID: 49941 RVA: 0x004EE481 File Offset: 0x004EC681
		public SPSiteSubscription SiteSubscription
		{
			get
			{
				if (!this.m_siteSubscriptionInitialized)
				{
					this.m_siteSubscription = this.Site.SiteSubscription;
					this.m_siteSubscriptionInitialized = true;
				}
				return this.m_siteSubscription;
			}
		}

		// Token: 0x17003A6B RID: 14955
		// (get) Token: 0x0600C316 RID: 49942 RVA: 0x004EE4A9 File Offset: 0x004EC6A9
		public SPFeatureCollection WebFeatures
		{
			get
			{
				return this.Web.Features;
			}
		}

		// Token: 0x17003A6C RID: 14956
		// (get) Token: 0x0600C317 RID: 49943 RVA: 0x004EE4B6 File Offset: 0x004EC6B6
		public SPFeatureCollection SiteFeatures
		{
			get
			{
				return this.Site.Features;
			}
		}

		// Token: 0x17003A6D RID: 14957
		// (get) Token: 0x0600C318 RID: 49944 RVA: 0x004EE4C3 File Offset: 0x004EC6C3
		internal Guid FeatureId
		{
			get
			{
				return SPRequestParameterUtility.GetValue<Guid>(this.m_context.Request, "FeatureId");
			}
		}

		// Token: 0x17003A6E RID: 14958
		// (get) Token: 0x0600C319 RID: 49945 RVA: 0x004EE4DA File Offset: 0x004EC6DA
		public bool IsPopUI
		{
			get
			{
				return SPRequestParameterUtility.HasParameter(this.m_context.Request, "IsDlg");
			}
		}

		// Token: 0x17003A6F RID: 14959
		// (get) Token: 0x0600C31A RID: 49946 RVA: 0x004EE4F1 File Offset: 0x004EC6F1
		internal string OpenMenuKeyAccessibleString
		{
			get
			{
				if (string.IsNullOrEmpty(this.accessibleString))
				{
					this.accessibleString = SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,OpenMenuKeyAccessible;", null, (uint)Thread.CurrentThread.CurrentUICulture.LCID));
				}
				return this.accessibleString;
			}
		}

		// Token: 0x17003A70 RID: 14960
		// (get) Token: 0x0600C31B RID: 49947 RVA: 0x004EE52C File Offset: 0x004EC72C
		internal SPListTemplateType ListTemplate
		{
			get
			{
				if (!this.m_isListTemplateSet)
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "ListTemplate");
					int num;
					if (!string.IsNullOrEmpty(value) && int.TryParse(value, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out num))
					{
						this.m_listTemplate = (SPListTemplateType)num;
					}
					else if (this.List != null)
					{
						this.m_listTemplate = this.List.BaseTemplate;
					}
					else
					{
						this.m_listTemplate = SPListTemplateType.InvalidType;
					}
					this.m_isListTemplateSet = true;
				}
				return this.m_listTemplate;
			}
		}

		// Token: 0x17003A71 RID: 14961
		// (get) Token: 0x0600C31C RID: 49948 RVA: 0x004EE5A7 File Offset: 0x004EC7A7
		internal bool IsListIdSet
		{
			get
			{
				return this.m_isListIdSet;
			}
		}

		// Token: 0x17003A72 RID: 14962
		// (get) Token: 0x0600C31D RID: 49949 RVA: 0x004EE5B0 File Offset: 0x004EC7B0
		public Guid ListId
		{
			get
			{
				if (!this.m_isListIdSet)
				{
					this.m_listId = SPRequestParameterUtility.TryGetValue<Guid>(this.m_context.Request, "List");
					if (this.m_listId == Guid.Empty)
					{
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							try
							{
								if (!this.Web.Request.GetPageListId(SPAlternateUrl.ContextUri.ToString(), out this.m_listId))
								{
									this.m_listId = Guid.Empty;
								}
							}
							catch
							{
								this.m_listId = Guid.Empty;
							}
						}
					}
					if (this.m_listId == Guid.Empty)
					{
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							if (this.Web.WebTemplateId == 21 && !SPUtility.IsUserAnonymous && !SPRequestParameterUtility.TryGetValue<bool>(this.m_context.Request, "isMySiteQuickLaunchOrTopLinkItem"))
							{
								try
								{
									this.m_list = this.Web.DefaultDocumentLibrary();
									this.m_listId = this.m_list.ID;
								}
								catch
								{
									ULS.SendTraceTag(24384521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Default document library for MySite is not found or inaccessible.");
								}
							}
						}
					}
					this.m_isListIdSet = true;
				}
				return this.m_listId;
			}
		}

		// Token: 0x17003A73 RID: 14963
		// (get) Token: 0x0600C31E RID: 49950 RVA: 0x004EE714 File Offset: 0x004EC914
		internal string ListIdForUrlKeyValue
		{
			get
			{
				return this.List.IdForUrlKeyValue;
			}
		}

		// Token: 0x17003A74 RID: 14964
		// (get) Token: 0x0600C31F RID: 49951 RVA: 0x004EE724 File Offset: 0x004EC924
		[ClientCallable(Name = "List")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPList List
		{
			get
			{
				if (!this.m_listInited && this.m_list == null)
				{
					Guid listId = this.ListId;
					if (listId != Guid.Empty)
					{
						SPContext spcontext = SPContext.Current;
						if (spcontext != null && this != spcontext && listId == spcontext.ListId)
						{
							SPList list = spcontext.List;
							if (list != null)
							{
								SPSecurity.ValidateSecurityOnOperation(SPSecurity.SPOperationCode.OpenObject, list);
							}
							this.m_list = list;
						}
						else
						{
							using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
							{
								try
								{
									this.m_list = this.Web.Lists[listId];
								}
								catch (ArgumentException)
								{
								}
								catch (UnauthorizedAccessException)
								{
								}
								catch (SPException)
								{
								}
							}
						}
					}
					this.m_listInited = true;
					if (this.m_list != null && this.m_list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && !this.m_list.IncludedInMyFilesScope)
					{
						ULS.SendTraceTag(18374733U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContext.List: IncludedInMyFilesScope is false for personal site document library.");
					}
				}
				return this.m_list;
			}
		}

		// Token: 0x17003A75 RID: 14965
		// (get) Token: 0x0600C320 RID: 49952 RVA: 0x004EE844 File Offset: 0x004ECA44
		[PoundPercentUnsafe(ID = "5c740c12-cd59-4fdd-b520-e3e5f59b6d6a", AlternateNotImplemented = true)]
		internal string PeekRootFolderUrl
		{
			get
			{
				string text = string.Empty;
				if (string.IsNullOrEmpty(this.m_rootFolderUrl))
				{
					string queryStringRootFolderUrl = this.QueryStringRootFolderUrl;
					if (this.m_list != null && this.m_listInited && !string.IsNullOrEmpty(queryStringRootFolderUrl))
					{
						text = this.RootFolderUrl;
					}
				}
				else
				{
					text = this.m_rootFolderUrl;
				}
				return text;
			}
		}

		// Token: 0x17003A76 RID: 14966
		// (get) Token: 0x0600C321 RID: 49953 RVA: 0x004EE894 File Offset: 0x004ECA94
		internal string PeekListTitle
		{
			get
			{
				if (this.m_list != null)
				{
					return this.m_list.PeekTitle;
				}
				return null;
			}
		}

		// Token: 0x17003A77 RID: 14967
		// (get) Token: 0x0600C322 RID: 49954 RVA: 0x004EE8AC File Offset: 0x004ECAAC
		// (set) Token: 0x0600C323 RID: 49955 RVA: 0x004EEB48 File Offset: 0x004ECD48
		public int ItemId
		{
			get
			{
				if (this.m_itemId == null)
				{
					if (this.m_forceInvalidItemId)
					{
						this.m_itemId = new int?(0);
					}
					else
					{
						if (this.FormContext.FormMode == SPControlMode.New)
						{
							this.ItemId = 0;
						}
						else if (this.m_strItemId != null)
						{
							int num;
							bool flag = int.TryParse(this.m_strItemId, out num);
							if (flag)
							{
								this.ItemId = num;
							}
							else
							{
								this.ItemId = 0;
							}
						}
						else if (this.m_item != null)
						{
							this.ItemId = this.m_item.ID;
						}
						else
						{
							string text = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "ID");
							if (string.IsNullOrEmpty(text) && this.List != null)
							{
								string value = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "Title");
								if (!string.IsNullOrEmpty(value) && (this.FormContext.FormMode == SPControlMode.Display || this.FormContext.FormMode == SPControlMode.Edit))
								{
									SPListItemCollection itemsByTitle = this.List.GetItemsByTitle(value, 1U, this.QueryStringRootFolderUrl, false);
									if (itemsByTitle.Count >= 1)
									{
										SPListItem splistItem = itemsByTitle[0];
										text = Convert.ToString(splistItem.ID, CultureInfo.InvariantCulture);
									}
								}
							}
							if (!string.IsNullOrEmpty(text))
							{
								this.m_bInstanceitem = SPUtility.IsInstanceID(text);
								if (this.m_bInstanceitem)
								{
									this.m_InstanceitemId = SPUtility.GetID(text, SPUtility.SPItemIdType.RecurrenceInstanceId);
								}
								this.m_bExceptionitem = SPUtility.IsExceptionID(text);
								if (this.m_bExceptionitem)
								{
									this.m_InstanceitemId = text;
								}
								try
								{
									text = SPUtility.GetID(text);
								}
								catch (ArgumentException)
								{
									this.ItemId = 0;
								}
								int num2 = 0;
								if (int.TryParse(text, out num2))
								{
									this.ItemId = num2;
								}
								else
								{
									this.ItemId = 0;
								}
							}
						}
						if (this.m_itemId == null && this.ListId != Guid.Empty && this.List is SPDocumentLibrary)
						{
							if (this.m_isPageItemIdSet)
							{
								this.ItemId = this.m_pageItemId;
							}
							else
							{
								try
								{
									this.m_item = this.Web.GetItem(SPUtility.GetPageUrlPath(this.m_context), true, this.FormContext.FormMode == SPControlMode.Display, false, new string[0]);
								}
								catch (SPException)
								{
									this.m_item = null;
								}
								int num3 = ((this.m_item != null) ? this.m_item.ID : 0);
								this.ItemId = num3;
								this.PageItemId = num3;
							}
						}
						if (this.m_itemId == null)
						{
							this.ItemId = 0;
						}
					}
				}
				return this.m_itemId.Value;
			}
			set
			{
				if (value <= 0 || this.FormContext.FormMode == SPControlMode.New)
				{
					this.m_itemId = new int?(0);
				}
				else
				{
					this.m_itemId = new int?(value);
				}
				this.m_strItemId = null;
			}
		}

		// Token: 0x17003A78 RID: 14968
		// (get) Token: 0x0600C324 RID: 49956 RVA: 0x004EEB7D File Offset: 0x004ECD7D
		// (set) Token: 0x0600C325 RID: 49957 RVA: 0x004EEB85 File Offset: 0x004ECD85
		public string ItemIdAsString
		{
			get
			{
				return this.m_strItemId;
			}
			set
			{
				this.m_strItemId = value;
				this.m_itemId = null;
			}
		}

		// Token: 0x17003A79 RID: 14969
		// (get) Token: 0x0600C326 RID: 49958 RVA: 0x004EEB9A File Offset: 0x004ECD9A
		internal string PeekDisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
		}

		// Token: 0x17003A7A RID: 14970
		// (get) Token: 0x0600C327 RID: 49959 RVA: 0x004EEBA4 File Offset: 0x004ECDA4
		// (set) Token: 0x0600C328 RID: 49960 RVA: 0x004EEBE7 File Offset: 0x004ECDE7
		public string ListItemDisplayName
		{
			get
			{
				if (this.m_DisplayName == null)
				{
					SPListItem splistItem = this.Item as SPListItem;
					if (splistItem != null)
					{
						this.m_DisplayName = splistItem.DisplayName;
					}
					else
					{
						this.m_DisplayName = string.Empty;
					}
				}
				return this.m_DisplayName;
			}
			set
			{
				this.m_DisplayName = value;
			}
		}

		// Token: 0x17003A7B RID: 14971
		// (get) Token: 0x0600C329 RID: 49961 RVA: 0x004EEBF0 File Offset: 0x004ECDF0
		// (set) Token: 0x0600C32A RID: 49962 RVA: 0x004EEC38 File Offset: 0x004ECE38
		[PoundPercentUnsafe(ID = "3bc1c7e2-0ef8-448f-a6e4-96a7ff8bc507", AlternateNotImplemented = true)]
		public string ListItemServerRelativeUrl
		{
			get
			{
				if (this.m_ListItemServerRelativeUrl == null)
				{
					if (this.ListItem == null)
					{
						return null;
					}
					object value = this.ListItem.GetValue("FileRef", false);
					if (value == null)
					{
						return null;
					}
					this.m_ListItemServerRelativeUrl = value.ToString();
				}
				return this.m_ListItemServerRelativeUrl;
			}
			set
			{
				this.m_ListItemServerRelativeUrl = value;
			}
		}

		// Token: 0x17003A7C RID: 14972
		// (get) Token: 0x0600C32C RID: 49964 RVA: 0x004EEC51 File Offset: 0x004ECE51
		// (set) Token: 0x0600C32B RID: 49963 RVA: 0x004EEC41 File Offset: 0x004ECE41
		internal int PageItemId
		{
			get
			{
				return this.m_pageItemId;
			}
			set
			{
				this.m_pageItemId = value;
				this.m_isPageItemIdSet = true;
			}
		}

		// Token: 0x17003A7D RID: 14973
		// (get) Token: 0x0600C32D RID: 49965 RVA: 0x004EEC5C File Offset: 0x004ECE5C
		internal SPBasePermissions? PageBasePermissions
		{
			get
			{
				if (this.ContextPageInfo == null)
				{
					return null;
				}
				return this.ContextPageInfo.BasePermissions;
			}
		}

		// Token: 0x17003A7E RID: 14974
		// (get) Token: 0x0600C32E RID: 49966 RVA: 0x004EEC86 File Offset: 0x004ECE86
		// (set) Token: 0x0600C32F RID: 49967 RVA: 0x004EEC8E File Offset: 0x004ECE8E
		public SPContextPageInfo ContextPageInfo { get; internal set; }

		// Token: 0x17003A7F RID: 14975
		// (get) Token: 0x0600C330 RID: 49968 RVA: 0x004EEC98 File Offset: 0x004ECE98
		internal int ItemVersion
		{
			get
			{
				if (!this.m_isItemVersionSet)
				{
					if (this.FormContext.FormMode != SPControlMode.New)
					{
						string text;
						if (this.FormContext.FormMode != SPControlMode.Invalid)
						{
							text = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "VersionNo");
							if (string.IsNullOrEmpty(text))
							{
								text = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "PageVersion");
							}
						}
						else
						{
							text = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "PageVersion");
						}
						int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out this.m_itemVersion);
						if (this.m_itemVersion <= 0)
						{
							this.m_itemVersion = 0;
						}
					}
					this.m_isItemVersionSet = true;
				}
				return this.m_itemVersion;
			}
		}

		// Token: 0x17003A80 RID: 14976
		// (get) Token: 0x0600C331 RID: 49969 RVA: 0x004EED48 File Offset: 0x004ECF48
		internal bool IsCurrentItemVersion
		{
			get
			{
				if (!this.m_isCurrentItemVersionSet)
				{
					this.m_isCurrentItemVersion = this.ListItem == null || this.ItemVersion == 0 || (int)this.ListItem["_UIVersion"] == this.ItemVersion;
					this.m_isCurrentItemVersionSet = true;
				}
				return this.m_isCurrentItemVersion;
			}
		}

		// Token: 0x17003A81 RID: 14977
		// (get) Token: 0x0600C332 RID: 49970 RVA: 0x004EEDA0 File Offset: 0x004ECFA0
		public SPFileLevel FileLevel
		{
			get
			{
				if (!this.m_bFileLevelSet)
				{
					if (this.IsSPContextCurrent && this.m_context != null)
					{
						SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(this.m_context, false);
						if (requestData != null && requestData.RequestedFile != null)
						{
							this.m_currentFileLevel = requestData.RequestedFile.Level;
						}
					}
					this.m_bFileLevelSet = true;
				}
				return this.m_currentFileLevel;
			}
		}

		// Token: 0x0600C333 RID: 49971 RVA: 0x004EEDFC File Offset: 0x004ECFFC
		private int BasicCssComparison(CssRegistrationRecord x, CssRegistrationRecord y)
		{
			string text = x.CssReference;
			int num = text.LastIndexOf('/');
			if (num >= 0)
			{
				text = text.Substring(num + 1);
			}
			string text2 = y.CssReference;
			num = text2.LastIndexOf('/');
			if (num >= 0)
			{
				text2 = text2.Substring(num + 1);
			}
			return string.Compare(text, text2, StringComparison.InvariantCulture);
		}

		// Token: 0x0600C334 RID: 49972 RVA: 0x004EEE88 File Offset: 0x004ED088
		private int OrderedCssComparison(CssRegistrationRecord x, CssRegistrationRecord y)
		{
			if (Array.Exists<string>(x.After, (string afterReference) => string.Compare(afterReference, y.CssReference, StringComparison.InvariantCulture) == 0))
			{
				return 1;
			}
			if (Array.Exists<string>(y.After, (string afterReference) => string.Compare(afterReference, x.CssReference, StringComparison.InvariantCulture) == 0))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0600C335 RID: 49973 RVA: 0x004EEF00 File Offset: 0x004ED100
		internal void RegisterCssReference(Control ctrl, CssRegistrationRecord cssRef)
		{
			if (!string.IsNullOrEmpty(cssRef.CssReference))
			{
				if (cssRef.CssReference == "default")
				{
					cssRef.EnableTheming = new bool?(false);
				}
				List<CssRegistrationRecord> list;
				if (cssRef.After != null)
				{
					if (this.m_orderedCss == null)
					{
						this.m_orderedCss = new List<CssRegistrationRecord>(1);
					}
					list = this.m_orderedCss;
				}
				else
				{
					if (this.m_css == null)
					{
						this.m_css = new List<CssRegistrationRecord>(1);
					}
					list = this.m_css;
				}
				if (this.Web.UIVersion == 4 && cssRef.CssReference.ToUpperInvariant() == "CORE.CSS")
				{
					cssRef = new CssRegistrationRecord(ctrl, "corev4.css");
				}
				CssRegistrationRecord cssRegistrationRecord = list.Find((CssRegistrationRecord rec) => rec.Equals(cssRef));
				if (cssRegistrationRecord == null)
				{
					list.Add(cssRef);
					return;
				}
				if (!cssRef.bDelayLoad && cssRegistrationRecord.bDelayLoad)
				{
					cssRegistrationRecord.bDelayLoad = false;
				}
			}
		}

		// Token: 0x17003A82 RID: 14978
		// (get) Token: 0x0600C336 RID: 49974 RVA: 0x004EF01F File Offset: 0x004ED21F
		// (set) Token: 0x0600C337 RID: 49975 RVA: 0x004EF027 File Offset: 0x004ED227
		internal SPPageComponent CurrentPageComponent
		{
			get
			{
				return this.m_cpc;
			}
			set
			{
				if (this.m_cpc != null)
				{
					this.m_cpcNumber++;
				}
				this.m_cpc = value;
				this.m_cpc.RenderContext = this;
			}
		}

		// Token: 0x0600C338 RID: 49976 RVA: 0x004EF054 File Offset: 0x004ED254
		internal bool IsValidFormPageForRelationships(bool bNewFormIsValid)
		{
			bool flag = true;
			if (this.List == null || (this.List != null && this.FormContext == null) || (this.List != null && this.FormContext != null && ((!bNewFormIsValid && this.FormContext.FormMode == SPControlMode.New) || this.FormContext.FormMode == SPControlMode.Invalid || this.PageItemId > 0)))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600C339 RID: 49977 RVA: 0x004EF0B8 File Offset: 0x004ED2B8
		internal bool ShouldRegisterRelationshipsPageComponentOnPage(Page page)
		{
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
			bool flag = this.IsValidFormPageForRelationships(false);
			return this.Web != null && this.Web.UIVersion >= 4 && spwebPartManager != null && spwebPartManager.InDesignMode && flag;
		}

		// Token: 0x0600C33A RID: 49978 RVA: 0x004EF100 File Offset: 0x004ED300
		internal bool ShowRibbon(Page page)
		{
			bool flag = true;
			bool flag2 = true;
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
			if (this.List != null && ((this.List.BaseTemplate == SPListTemplateType.PictureLibrary && this.Web.UIVersion < 15) || (this.List.BaseTemplate == SPListTemplateType.Survey && (spwebPartManager == null || !spwebPartManager.InDesignMode))))
			{
				flag2 = false;
			}
			return this.Web != null && this.Web.UIVersion >= 4 && page is WebPartPage && flag && (flag2 || this.List == null);
		}

		// Token: 0x17003A83 RID: 14979
		// (get) Token: 0x0600C33B RID: 49979 RVA: 0x004EF190 File Offset: 0x004ED390
		internal static bool IsPageDoclibItem
		{
			get
			{
				SPContext spcontext = SPContext.Current;
				return spcontext != null && spcontext.PageItemId != 0;
			}
		}

		// Token: 0x17003A84 RID: 14980
		// (get) Token: 0x0600C33C RID: 49980 RVA: 0x004EF1B4 File Offset: 0x004ED3B4
		internal static bool IsListViewOrListFormPageApproximately
		{
			get
			{
				SPContext spcontext = null;
				if (SPContext.Current != null)
				{
					spcontext = (SPContext.Current.HasRemoteContext ? SPContext.Current.GetRemoteContext() : SPContext.Current);
				}
				return spcontext != null && spcontext.IsListViewOrListFormPage;
			}
		}

		// Token: 0x17003A85 RID: 14981
		// (get) Token: 0x0600C33D RID: 49981 RVA: 0x004EF1F4 File Offset: 0x004ED3F4
		private bool IsListViewOrListFormPage
		{
			get
			{
				if (this.m_isListViewOrListFormPage == null)
				{
					bool flag = false;
					try
					{
						if (this.ContextPageInfo != null && this.ContextPageInfo.ItemId == 0 && this.ContextPageInfo.ListId != Guid.Empty && (this.FormContext.FormMode != SPControlMode.Invalid || this.ViewContext.View != null))
						{
							flag = true;
						}
					}
					catch (ArgumentException)
					{
					}
					this.m_isListViewOrListFormPage = new bool?(flag);
				}
				return this.m_isListViewOrListFormPage.Value;
			}
		}

		// Token: 0x17003A86 RID: 14982
		// (get) Token: 0x0600C33E RID: 49982 RVA: 0x004EF284 File Offset: 0x004ED484
		internal ICollection<CssRegistrationRecord> CssReferences
		{
			get
			{
				List<CssRegistrationRecord> list = null;
				if (this.m_css != null)
				{
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						this.m_css.Sort(new Comparison<CssRegistrationRecord>(this.BasicCssComparison));
					}
					if (list == null)
					{
						list = new List<CssRegistrationRecord>(this.m_css.Count);
					}
					list.AddRange(this.m_css);
				}
				if (this.m_orderedCss != null)
				{
					this.m_orderedCss = SPUtility.OrderCss(this.m_orderedCss);
					if (list == null)
					{
						list = new List<CssRegistrationRecord>(this.m_orderedCss.Count);
					}
					list.AddRange(this.m_orderedCss);
				}
				return list;
			}
		}

		// Token: 0x17003A87 RID: 14983
		// (get) Token: 0x0600C33F RID: 49983 RVA: 0x004EF313 File Offset: 0x004ED513
		public string RecurrenceID
		{
			get
			{
				if (this.m_itemId != null || this.m_bInstanceitem || this.m_bExceptionitem)
				{
					return this.m_InstanceitemId;
				}
				int itemId = this.ItemId;
				return this.m_InstanceitemId;
			}
		}

		// Token: 0x17003A88 RID: 14984
		// (get) Token: 0x0600C340 RID: 49984 RVA: 0x004EF348 File Offset: 0x004ED548
		public SPItem Item
		{
			get
			{
				if (this.m_item == null && this.List != null)
				{
					this.currentItemRenderedFromCurrentMetainfo = false;
					bool flag = this.FormContext.FormMode == SPControlMode.New || (this.m_isDesignTime && this.ItemId == 0) || (this.FormContext.FormMode != SPControlMode.Invalid && this.ItemId == 0);
					if (this.List.HasExternalDataSource)
					{
						string text = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "ID");
						if (!string.IsNullOrEmpty(text))
						{
							text = SPHttpUtility.UrlKeyValueDecode(text);
							SPListItemCollection items = this.List.GetItems(SPQuery.TrivialQueryExternalList);
							SPListItem listItemByBdcIdentity = this.List.DataSource.GetListItemByBdcIdentity(items, text);
							this.m_item = listItemByBdcIdentity;
						}
						else if (flag)
						{
							this.m_item = this.List.AddItem();
						}
					}
					else if (flag)
					{
						SPListItemCollection items2 = this.List.GetItems(SPQuery.TrivialQuery);
						SPFileSystemObjectType spfileSystemObjectType = ((this.FormContext.IsFolder || this.FormContext.FormMode != SPControlMode.New) ? SPFileSystemObjectType.Folder : SPFileSystemObjectType.File);
						this.m_item = items2.Add(SPResourcePath.FromDecodedUrlUnsafe(this.RootFolderUrl, false), spfileSystemObjectType, null);
					}
					else
					{
						if (this.ItemId == 0)
						{
							return null;
						}
						if (this.m_item == null)
						{
							if (this.m_bInstanceitem || this.m_bExceptionitem)
							{
								this.m_item = CalendarInstanceQuery.Retrieve(this.List, this.m_InstanceitemId);
							}
							else if (this.m_file == null)
							{
								try
								{
									this.GettingItemFromContextItem = true;
									this.m_item = this.List.GetItemById(this.ItemId.ToString(CultureInfo.InvariantCulture), this.ItemId, this.QueryStringRootFolderUrl, this.FormContext.FormMode == SPControlMode.Display || this.FormContext.FormMode == SPControlMode.Edit, this.RenderingFromMetainfo ? this.List.Fields.GetViewFieldsForContextualListItem() : null, false, new bool?(true));
									this.currentItemRenderedFromCurrentMetainfo = this.RenderingFromMetainfo;
									SPListItem splistItem = this.m_item as SPListItem;
									if (splistItem != null)
									{
										splistItem.IsItemFromContext = true;
									}
								}
								catch (ArgumentException ex)
								{
									if (SPContext.Current != null && SPContext.Current.IsDesignTime)
									{
										return null;
									}
									if (this.List.ID == this.Web.UserInfoListId)
									{
										throw new SPException(SPResource.GetString("CannotFindUser", new object[0]), ex);
									}
									string text2 = SPAlternateUrl.ContextUri.ToString();
									throw new SPException(SPResource.GetString("ItemAtUrlDoesNotExist", new object[] { text2 }), ex);
								}
								finally
								{
									this.GettingItemFromContextItem = false;
								}
							}
						}
					}
				}
				return this.m_item;
			}
		}

		// Token: 0x17003A89 RID: 14985
		// (get) Token: 0x0600C341 RID: 49985 RVA: 0x004EF634 File Offset: 0x004ED834
		public SPListItem ListItem
		{
			get
			{
				SPListItem splistItem = this.Item as SPListItem;
				if (splistItem != null)
				{
					return splistItem;
				}
				return null;
			}
		}

		// Token: 0x17003A8A RID: 14986
		// (get) Token: 0x0600C342 RID: 49986 RVA: 0x004EF654 File Offset: 0x004ED854
		public SPListItemVersion ListItemVersion
		{
			get
			{
				if (this.m_listItemVersion == null && this.List != null && this.Item is SPListItem && this.ItemVersion > 0)
				{
					this.m_listItemVersion = this.ListItem.Versions.GetVersionFromID(this.ItemVersion);
				}
				return this.m_listItemVersion;
			}
		}

		// Token: 0x17003A8B RID: 14987
		// (get) Token: 0x0600C343 RID: 49987 RVA: 0x004EF6A9 File Offset: 0x004ED8A9
		public SPFile File
		{
			get
			{
				if (this.ListItem != null && this.m_file == null)
				{
					this.m_file = this.ListItem.File;
				}
				return this.m_file;
			}
		}

		// Token: 0x0600C344 RID: 49988 RVA: 0x004EF6D4 File Offset: 0x004ED8D4
		private static void AddContentType(IList<SPContentType> ctsResult, SPContentType ctToAdd)
		{
			bool flag = false;
			foreach (SPContentType spcontentType in ctsResult)
			{
				if (spcontentType.Id == ctToAdd.Id)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ctsResult.Add(ctToAdd);
			}
		}

		// Token: 0x17003A8C RID: 14988
		// (get) Token: 0x0600C345 RID: 49989 RVA: 0x004EF738 File Offset: 0x004ED938
		internal IList<SPContentType> ContentTypes
		{
			get
			{
				if (this.m_contentTypes == null)
				{
					IList<SPContentType> list = new List<SPContentType>();
					SPFolder folder = this.Web.GetFolder(this.FormContext.RootFolderUrl);
					if (folder.ParentListId != Guid.Empty)
					{
						IList<SPContentType> contentTypeOrder = folder.ContentTypeOrder;
						if (this.FormContext.IsFolder)
						{
							foreach (SPContentType spcontentType in contentTypeOrder)
							{
								if (spcontentType.Id.IsFolder)
								{
									list.Add(spcontentType);
								}
							}
							using (IEnumerator enumerator2 = this.List.ContentTypes.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj = enumerator2.Current;
									SPContentType spcontentType2 = (SPContentType)obj;
									if (spcontentType2.Id.Parent == SPBuiltInContentTypeId.Folder)
									{
										list.Add(spcontentType2);
										break;
									}
								}
								goto IL_0141;
							}
						}
						foreach (SPContentType spcontentType3 in contentTypeOrder)
						{
							if (!spcontentType3.Id.IsFolder)
							{
								list.Add(spcontentType3);
							}
						}
					}
					IL_0141:
					if (this.OldContentType != null && (this.FormContext.FormMode == SPControlMode.Edit || this.FormContext.FormMode == SPControlMode.Display))
					{
						SPContext.AddContentType(list, this.OldContentType);
					}
					SPContentType contentTypeThroughQueryString = this.GetContentTypeThroughQueryString(null);
					if (contentTypeThroughQueryString != null)
					{
						SPContext.AddContentType(list, contentTypeThroughQueryString);
					}
					this.m_contentTypes = list;
				}
				return this.m_contentTypes;
			}
		}

		// Token: 0x17003A8D RID: 14989
		// (get) Token: 0x0600C346 RID: 49990 RVA: 0x004EF900 File Offset: 0x004EDB00
		private SPContentType OldContentType
		{
			get
			{
				if (this.m_oldCt != null)
				{
					return this.m_oldCt;
				}
				if (this.FormContext.FormMode != SPControlMode.Edit && this.FormContext.FormMode != SPControlMode.Display)
				{
					return null;
				}
				if (this.Item is SPListItem)
				{
					object obj = null;
					try
					{
						if (this.IsCurrentItemVersion)
						{
							obj = this.ListItem.GetValue("ContentTypeId", false);
						}
						else if (this.ListItemVersion != null)
						{
							obj = this.ListItemVersion["ContentTypeId"];
						}
					}
					catch (ArgumentException)
					{
					}
					if (obj != null)
					{
						SPContentTypeId spcontentTypeId = (SPContentTypeId)obj;
						this.m_oldCt = this.List.ContentTypes[spcontentTypeId];
					}
				}
				return this.m_oldCt;
			}
		}

		// Token: 0x0600C347 RID: 49991 RVA: 0x004EF9BC File Offset: 0x004EDBBC
		internal SPContentType GetContentTypeThroughQueryString(string strIdx)
		{
			if (strIdx == null)
			{
				strIdx = SPRequestParameterUtility.GetValue<string>(this.m_context.Request, "ContentTypeId");
			}
			if (strIdx == null)
			{
				return null;
			}
			try
			{
				if (!strIdx.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
				{
					int num = int.Parse(strIdx, SPCodeReader.FormatProvider);
					return this.List.ContentTypes[num];
				}
				SPContentTypeId spcontentTypeId = new SPContentTypeId(strIdx);
				SPContentType spcontentType = this.List.ContentTypes[spcontentTypeId];
				if (spcontentType != null)
				{
					return spcontentType;
				}
				return this.List.ContentTypes[this.List.ContentTypes.BestMatch(spcontentTypeId)];
			}
			catch (ArgumentException)
			{
			}
			catch (SPException)
			{
			}
			return null;
		}

		// Token: 0x17003A8E RID: 14990
		// (get) Token: 0x0600C348 RID: 49992 RVA: 0x004EFA80 File Offset: 0x004EDC80
		// (set) Token: 0x0600C349 RID: 49993 RVA: 0x004EFA88 File Offset: 0x004EDC88
		public bool ContentTypeSetInQueryString
		{
			get
			{
				return this.m_contentTypeSetInQueryString;
			}
			set
			{
				this.m_contentTypeSetInQueryString = value;
			}
		}

		// Token: 0x17003A8F RID: 14991
		// (get) Token: 0x0600C34A RID: 49994 RVA: 0x004EFA91 File Offset: 0x004EDC91
		internal SPContentType ContentType
		{
			get
			{
				return this.ContentTypeInternal(null);
			}
		}

		// Token: 0x0600C34B RID: 49995 RVA: 0x004EFA9C File Offset: 0x004EDC9C
		internal SPContentType ContentTypeInternal(string contentTypeId)
		{
			if (this.m_ct != null)
			{
				return this.m_ct;
			}
			if (this.Item is SPListItem)
			{
				if (this.FormContext.FormMode == SPControlMode.Display)
				{
					this.m_ct = this.OldContentType;
				}
				else
				{
					this.m_ct = this.GetContentTypeThroughQueryString(contentTypeId);
					if (this.m_ct != null)
					{
						this.m_contentTypeSetInQueryString = true;
					}
					else if (this.FormContext.FormMode == SPControlMode.Edit)
					{
						this.m_ct = this.OldContentType;
					}
					else if (this.FormContext.IsFolder)
					{
						foreach (SPContentType spcontentType in this.ContentTypes)
						{
							if (spcontentType.Id.Parent == SPBuiltInContentTypeId.Folder)
							{
								this.m_ct = spcontentType;
								break;
							}
						}
						if (this.m_ct == null)
						{
							foreach (SPContentType spcontentType2 in this.ContentTypes)
							{
								if (spcontentType2.Id.IsFolder)
								{
									this.m_ct = spcontentType2;
									break;
								}
							}
						}
					}
				}
			}
			if (this.m_ct == null && this.ContentTypes.Count > 0)
			{
				this.m_ct = this.ContentTypes[0];
			}
			return this.m_ct;
		}

		// Token: 0x17003A90 RID: 14992
		// (get) Token: 0x0600C34C RID: 49996 RVA: 0x004EFC20 File Offset: 0x004EDE20
		internal bool IsContentTypeCached
		{
			get
			{
				return this.m_ct != null;
			}
		}

		// Token: 0x17003A91 RID: 14993
		// (get) Token: 0x0600C34D RID: 49997 RVA: 0x004EFC30 File Offset: 0x004EDE30
		internal bool IsListItemCached
		{
			get
			{
				SPListItem splistItem = this.m_item as SPListItem;
				return splistItem != null && !splistItem.IsItemDirty;
			}
		}

		// Token: 0x17003A92 RID: 14994
		// (get) Token: 0x0600C34E RID: 49998 RVA: 0x004EFC58 File Offset: 0x004EDE58
		public SPFieldCollection Fields
		{
			get
			{
				if (this.Item != null && !(this.Item is SPListItem) && !this.m_isDesignTime && !this.m_hasDesignTimeContentType)
				{
					return this.Item.Fields;
				}
				SPContentType spcontentType = null;
				if (this.m_bLoadContentTypes || (this.m_isDesignTime && this.m_hasDesignTimeContentType))
				{
					spcontentType = this.ContentType;
				}
				if (spcontentType != null)
				{
					return spcontentType.Fields;
				}
				if (this.Item != null)
				{
					return this.Item.Fields;
				}
				return null;
			}
		}

		// Token: 0x17003A93 RID: 14995
		// (get) Token: 0x0600C34F RID: 49999 RVA: 0x004EFCD6 File Offset: 0x004EDED6
		// (set) Token: 0x0600C350 RID: 50000 RVA: 0x004EFCDE File Offset: 0x004EDEDE
		public bool LoadContentTypes
		{
			get
			{
				return this.m_bLoadContentTypes;
			}
			set
			{
				this.m_bLoadContentTypes = value;
			}
		}

		// Token: 0x17003A94 RID: 14996
		// (get) Token: 0x0600C351 RID: 50001 RVA: 0x004EFCE7 File Offset: 0x004EDEE7
		internal string QueryStringIdUrl
		{
			get
			{
				return SPRequestParameterUtility.GetValue<string>(this.HttpRequestContext.Request, "id");
			}
		}

		// Token: 0x17003A95 RID: 14997
		// (get) Token: 0x0600C352 RID: 50002 RVA: 0x004EFCFE File Offset: 0x004EDEFE
		// (set) Token: 0x0600C353 RID: 50003 RVA: 0x004EFD1F File Offset: 0x004EDF1F
		[PoundPercentUnsafe(ID = "6c8a13aa-3755-4381-9241-02d009a462dd", AlternateNotImplemented = true)]
		internal string QueryStringRootFolderUrl
		{
			get
			{
				if (this.m_queryRootFolderUrl == null)
				{
					this.m_queryRootFolderUrl = SPContext.GetRootFolderUrlFromContext(this.HttpRequestContext);
				}
				return this.m_queryRootFolderUrl;
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && (value.StartsWith("/") || SPUtility.IsAbsoluteUrl(value)))
				{
					this.m_queryRootFolderUrl = value;
					return;
				}
				this.m_queryRootFolderUrl = string.Empty;
			}
		}

		// Token: 0x0600C354 RID: 50004 RVA: 0x004EFD54 File Offset: 0x004EDF54
		internal static string GetRootFolderUrlFromContext(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				text = SPRequestParameterUtility.GetValue<string>(context.Request, "RootFolder");
			}
			if (!string.IsNullOrEmpty(text) && (text.StartsWith("/") || SPUtility.IsAbsoluteUrl(text)))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x17003A96 RID: 14998
		// (get) Token: 0x0600C355 RID: 50005 RVA: 0x004EFD9B File Offset: 0x004EDF9B
		[PoundPercentUnsafe(ID = "1a4ba7ef-e024-42c9-a14b-b687421067c6", AlternateNotImplemented = true)]
		internal string AbsolutePageUrl
		{
			get
			{
				return this.m_pageUrl;
			}
		}

		// Token: 0x17003A97 RID: 14999
		// (get) Token: 0x0600C356 RID: 50006 RVA: 0x004EFDA3 File Offset: 0x004EDFA3
		// (set) Token: 0x0600C357 RID: 50007 RVA: 0x004EFDAB File Offset: 0x004EDFAB
		internal bool ForceUpdateViews { get; set; }

		// Token: 0x17003A98 RID: 15000
		// (get) Token: 0x0600C358 RID: 50008 RVA: 0x004EFDB4 File Offset: 0x004EDFB4
		// (set) Token: 0x0600C359 RID: 50009 RVA: 0x004EFDBC File Offset: 0x004EDFBC
		internal bool InSavePostBack
		{
			get
			{
				return this.m_bInSavePostBack;
			}
			set
			{
				this.m_bInSavePostBack = value;
			}
		}

		// Token: 0x17003A99 RID: 15001
		// (get) Token: 0x0600C35A RID: 50010 RVA: 0x004EFDC5 File Offset: 0x004EDFC5
		// (set) Token: 0x0600C35B RID: 50011 RVA: 0x004EFDCD File Offset: 0x004EDFCD
		internal string FormTemplate
		{
			get
			{
				return this.m_formTemplate;
			}
			set
			{
				this.m_formTemplate = value;
			}
		}

		// Token: 0x17003A9A RID: 15002
		// (get) Token: 0x0600C35C RID: 50012 RVA: 0x004EFDD8 File Offset: 0x004EDFD8
		[PoundPercentUnsafe(ID = "22b2eb0f-e7c2-4cdd-883e-009263f179e6", AlternateNotImplemented = false)]
		public string RootFolderUrl
		{
			get
			{
				if (!this.m_rootFolderUrlInitialized)
				{
					this.m_rootFolderUrl = this.QueryStringRootFolderUrl;
					if (this.List != null)
					{
						if (string.IsNullOrEmpty(this.m_rootFolderUrl))
						{
							if (HttpContext.Current != null)
							{
								this.m_rootFolderUrl = (string)HttpContext.Current.Items["mws-rootfolder-" + this.List.ID.ToString("D")];
							}
							if (string.IsNullOrEmpty(this.m_rootFolderUrl))
							{
								this.m_rootFolderUrl = this.List.RootFolderUrl;
							}
						}
						else
						{
							string text = this.m_rootFolderUrl;
							if (SPUtility.IsAbsoluteUrl(this.m_rootFolderUrl))
							{
								try
								{
									Uri uri = new Uri(this.m_rootFolderUrl);
									text = SPHttpUtility.UrlPathDecode(uri.AbsolutePath, true);
								}
								catch
								{
								}
							}
							if (!text.StartsWith(this.List.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
							{
								this.m_rootFolderUrl = this.List.RootFolderUrl;
							}
							else
							{
								this.m_rootFolderUrl = text;
							}
						}
					}
					this.m_rootFolderUrlInitialized = true;
				}
				return this.m_rootFolderUrl;
			}
		}

		// Token: 0x17003A9B RID: 15003
		// (get) Token: 0x0600C35D RID: 50013 RVA: 0x004EFEF4 File Offset: 0x004EE0F4
		internal SPResourcePath RootFolderPath
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPContext.s_guidUseSPResourcePath, "09/08/2016", "SPContext.UseSPResourcePath"))
				{
					return SPResourcePath.FromNonCanonicalUrl(this.RootFolderUrl);
				}
				return SPResourcePath.FromDecodedUrlUnsafe(this.RootFolderUrl, false);
			}
		}

		// Token: 0x17003A9C RID: 15004
		// (get) Token: 0x0600C35E RID: 50014 RVA: 0x004EFF24 File Offset: 0x004EE124
		public SPViewContext ViewContext
		{
			get
			{
				if (this.m_viewContext == null)
				{
					this.m_viewContext = new SPViewContext(this);
				}
				return this.m_viewContext;
			}
		}

		// Token: 0x17003A9D RID: 15005
		// (get) Token: 0x0600C35F RID: 50015 RVA: 0x004EFF40 File Offset: 0x004EE140
		public SPFormContext FormContext
		{
			get
			{
				if (this.m_formContext == null)
				{
					this.m_formContext = new SPFormContext(this);
				}
				return this.m_formContext;
			}
		}

		// Token: 0x17003A9E RID: 15006
		// (get) Token: 0x0600C360 RID: 50016 RVA: 0x004EFF5C File Offset: 0x004EE15C
		public SPMobileContext MobileContext
		{
			get
			{
				if (this.m_mobileContext == null)
				{
					this.m_mobileContext = new SPMobileContext(this);
				}
				return this.m_mobileContext;
			}
		}

		// Token: 0x17003A9F RID: 15007
		// (get) Token: 0x0600C361 RID: 50017 RVA: 0x004EFF78 File Offset: 0x004EE178
		internal bool IsWebWelcomePage
		{
			get
			{
				return this.ContextPageInfo != null && this.ContextPageInfo.IsWebWelcomePage;
			}
		}

		// Token: 0x17003AA0 RID: 15008
		// (get) Token: 0x0600C362 RID: 50018 RVA: 0x004EFF8F File Offset: 0x004EE18F
		// (set) Token: 0x0600C363 RID: 50019 RVA: 0x004EFF97 File Offset: 0x004EE197
		internal HashSet<SPDemotedFieldKey> CTFieldRefs
		{
			get
			{
				return this.m_ctFieldRefs;
			}
			set
			{
				this.m_ctFieldRefs = value;
			}
		}

		// Token: 0x17003AA1 RID: 15009
		// (get) Token: 0x0600C364 RID: 50020 RVA: 0x004EFFA0 File Offset: 0x004EE1A0
		internal IDictionary<string, SPWeb> ScopeWebs
		{
			get
			{
				if (this.m_dictScopeWebs == null)
				{
					this.m_dictScopeWebs = new Dictionary<string, SPWeb>();
				}
				return this.m_dictScopeWebs;
			}
		}

		// Token: 0x17003AA2 RID: 15010
		// (get) Token: 0x0600C365 RID: 50021 RVA: 0x004EFFBB File Offset: 0x004EE1BB
		internal IDictionary<SPDemotedFieldKey, object> ItemFromPage
		{
			get
			{
				if (this.m_dictItemFromPage == null)
				{
					this.m_dictItemFromPage = new Dictionary<SPDemotedFieldKey, object>();
				}
				return this.m_dictItemFromPage;
			}
		}

		// Token: 0x0600C366 RID: 50022 RVA: 0x004EFFD8 File Offset: 0x004EE1D8
		public bool GetValueFromPageData(string strKey, out object objValue)
		{
			SPDemotedFieldKey spdemotedFieldKey = new SPDemotedFieldKey(strKey);
			if (this.CTFieldRefs == null || !this.CTFieldRefs.Contains(spdemotedFieldKey))
			{
				objValue = null;
				return false;
			}
			this.ItemFromPage.TryGetValue(spdemotedFieldKey, out objValue);
			return true;
		}

		// Token: 0x17003AA3 RID: 15011
		// (get) Token: 0x0600C367 RID: 50023 RVA: 0x004F0016 File Offset: 0x004EE216
		// (set) Token: 0x0600C368 RID: 50024 RVA: 0x004F001E File Offset: 0x004EE21E
		private bool RenderingFromMetainfo
		{
			get
			{
				return this.m_RenderingFromMetainfo;
			}
			set
			{
				this.m_RenderingFromMetainfo = value;
			}
		}

		// Token: 0x17003AA4 RID: 15012
		// (get) Token: 0x0600C369 RID: 50025 RVA: 0x004F0028 File Offset: 0x004EE228
		// (set) Token: 0x0600C36A RID: 50026 RVA: 0x004F0074 File Offset: 0x004EE274
		public static bool RenderingFromCurrentMetainfo
		{
			get
			{
				bool flag;
				try
				{
					if (SPSecurity.ImpersonatingSelf || SPSecurity.RunAsUserInProgress)
					{
						flag = false;
					}
					else
					{
						flag = SPContext.Current != null && SPContext.Current.RenderingFromMetainfo;
					}
				}
				catch
				{
					flag = false;
				}
				return flag;
			}
			set
			{
				try
				{
					if (SPContext.Current != null)
					{
						SPContext.Current.RenderingFromMetainfo = value;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x17003AA5 RID: 15013
		// (get) Token: 0x0600C36B RID: 50027 RVA: 0x004F00A8 File Offset: 0x004EE2A8
		internal static bool CurrentItemRenderedFromCurrentMetainfo
		{
			get
			{
				if (SPContext.Current == null)
				{
					return false;
				}
				if (SPContext.Current.m_item == null)
				{
					return SPContext.RenderingFromCurrentMetainfo;
				}
				return SPContext.Current.currentItemRenderedFromCurrentMetainfo;
			}
		}

		// Token: 0x17003AA6 RID: 15014
		// (get) Token: 0x0600C36C RID: 50028 RVA: 0x004F00CF File Offset: 0x004EE2CF
		// (set) Token: 0x0600C36D RID: 50029 RVA: 0x004F00D7 File Offset: 0x004EE2D7
		private bool GettingItemFromContextItem
		{
			get
			{
				return this.m_GettingItemFromContextItem;
			}
			set
			{
				this.m_GettingItemFromContextItem = value;
			}
		}

		// Token: 0x17003AA7 RID: 15015
		// (get) Token: 0x0600C36E RID: 50030 RVA: 0x004F00E0 File Offset: 0x004EE2E0
		// (set) Token: 0x0600C36F RID: 50031 RVA: 0x004F012C File Offset: 0x004EE32C
		internal static bool GettingItemFromCurrentContextItem
		{
			get
			{
				bool flag;
				try
				{
					if (SPSecurity.ImpersonatingSelf || SPSecurity.RunAsUserInProgress)
					{
						flag = false;
					}
					else
					{
						SPContext spcontext = SPContext.Current;
						flag = spcontext != null && spcontext.GettingItemFromContextItem;
					}
				}
				catch
				{
					flag = false;
				}
				return flag;
			}
			set
			{
				try
				{
					SPContext spcontext = SPContext.Current;
					if (spcontext != null)
					{
						spcontext.GettingItemFromContextItem = value;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600C370 RID: 50032 RVA: 0x004F0160 File Offset: 0x004EE360
		internal SPContext(HttpContext context, int itemId, Guid listId, SPWeb web)
		{
			this.m_web = web;
			this.m_context = context;
			if (itemId != 0)
			{
				this.ItemId = itemId;
			}
			this.m_listId = listId;
			if (this.m_listId != Guid.Empty)
			{
				this.m_isListIdSet = true;
			}
		}

		// Token: 0x0600C371 RID: 50033 RVA: 0x004F01F0 File Offset: 0x004EE3F0
		internal SPContext(HttpContext context, string strItemId, Guid listId, SPWeb web)
		{
			this.m_web = web;
			this.m_context = context;
			this.ItemIdAsString = strItemId;
			this.m_listId = listId;
			if (this.m_listId != Guid.Empty)
			{
				this.m_isListIdSet = true;
			}
		}

		// Token: 0x0600C372 RID: 50034 RVA: 0x004F027C File Offset: 0x004EE47C
		private SPContext(HttpContext context, Guid viewId, Guid listId, SPWeb web)
		{
			this.m_context = context;
			this.m_listId = listId;
			if (this.m_listId != Guid.Empty)
			{
				this.m_isListIdSet = true;
			}
			this.m_viewContext = new SPViewContext(this);
			this.m_viewContext.ViewId = viewId;
			this.m_web = web;
		}

		// Token: 0x0600C373 RID: 50035 RVA: 0x004F0318 File Offset: 0x004EE518
		private SPContext(HttpContext context, SPItem item, SPWeb web)
		{
			this.m_context = context;
			this.m_item = item;
			this.m_web = web;
		}

		// Token: 0x0600C374 RID: 50036 RVA: 0x004F0384 File Offset: 0x004EE584
		public static SPContext GetContext(HttpContext context)
		{
			if (context == null)
			{
				throw SPUtility.GetStandardArgumentNullException("context");
			}
			SPContext spcontext = (SPContext)context.Items["DefaultSPContext"];
			if (spcontext == null)
			{
				spcontext = new SPContext(context, 0, Guid.Empty, null);
				context.Items["DefaultSPContext"] = spcontext;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceWithCallStackTag(23967772U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext.GetContext: Creating new SPContext");
				}
				else
				{
					ULS.SendTraceTag(23967773U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext.GetContext: Creating new SPContext. Enable Verbose to get callstack");
				}
				string text = SPContext.DefaultKey(context, null);
				context.Items[text] = spcontext;
			}
			return spcontext;
		}

		// Token: 0x0600C375 RID: 50037 RVA: 0x004F042C File Offset: 0x004EE62C
		public static SPContext GetContext(HttpContext context, int itemId, Guid listId, SPWeb web)
		{
			if (context == null)
			{
				throw SPUtility.GetStandardArgumentNullException("context");
			}
			string text = SPContext.DefaultKey(context, web);
			string text2 = text;
			if (itemId != 0)
			{
				text2 += itemId.ToString(CultureInfo.InvariantCulture);
			}
			if (listId != Guid.Empty)
			{
				text2 += listId.ToString();
			}
			SPContext spcontext = (SPContext)context.Items[text2];
			if (spcontext != null)
			{
				return spcontext;
			}
			spcontext = SPContext.GetContext(context);
			if (spcontext != null && spcontext.List != null && (itemId == 0 || itemId == spcontext.ItemId) && (listId == Guid.Empty || listId == spcontext.ListId))
			{
				context.Items[text2] = spcontext;
				return spcontext;
			}
			spcontext = new SPContext(context, itemId, listId, web);
			context.Items[text2] = spcontext;
			return spcontext;
		}

		// Token: 0x0600C376 RID: 50038 RVA: 0x004F0500 File Offset: 0x004EE700
		public static SPContext GetContext(HttpContext context, string itemId, Guid listId, SPWeb web)
		{
			if (context == null)
			{
				throw SPUtility.GetStandardArgumentNullException("context");
			}
			string text = SPContext.DefaultKey(context, web);
			string text2 = text;
			if (!string.IsNullOrEmpty(itemId))
			{
				text2 += itemId;
			}
			if (listId != Guid.Empty)
			{
				text2 += listId.ToString();
			}
			SPContext spcontext = (SPContext)context.Items[text2];
			if (spcontext != null)
			{
				return spcontext;
			}
			spcontext = SPContext.GetContext(context);
			if (spcontext != null && spcontext.List != null && (itemId == 0.ToString(CultureInfo.InvariantCulture) || itemId == spcontext.ItemId.ToString(CultureInfo.InvariantCulture) || itemId == spcontext.ItemIdAsString) && (listId == Guid.Empty || listId == spcontext.ListId))
			{
				context.Items[text2] = spcontext;
				return spcontext;
			}
			spcontext = new SPContext(context, itemId, listId, web);
			context.Items[text2] = spcontext;
			return spcontext;
		}

		// Token: 0x0600C377 RID: 50039 RVA: 0x004F0604 File Offset: 0x004EE804
		public static SPContext GetContext(HttpContext context, Guid viewId, Guid listId, SPWeb web)
		{
			if (context == null)
			{
				throw SPUtility.GetStandardArgumentNullException("context");
			}
			string text = SPContext.DefaultKey(context, web);
			string text2 = text;
			if (viewId != Guid.Empty)
			{
				text2 += viewId.ToString();
			}
			if (listId != Guid.Empty)
			{
				text2 += listId.ToString();
			}
			SPContext spcontext = (SPContext)context.Items[text2];
			if (spcontext != null)
			{
				return spcontext;
			}
			spcontext = new SPContext(context, viewId, listId, web);
			context.Items[text2] = spcontext;
			return spcontext;
		}

		// Token: 0x0600C378 RID: 50040 RVA: 0x004F069C File Offset: 0x004EE89C
		public static SPContext GetContext(HttpContext context, SPItem item, SPWeb web)
		{
			if (context == null || item == null)
			{
				throw SPUtility.GetStandardArgumentNullException("context,item");
			}
			if (item is SPListItem)
			{
				throw new ArgumentException(SPResource.GetString("UsedMethodNotAllowSPListItem", new object[0]));
			}
			string text = SPContext.DefaultKey(context, web);
			if (item.ID != 0)
			{
				text += item.ID.ToString(CultureInfo.InvariantCulture);
			}
			if (!(item is SPListItem))
			{
				text += item.GetType().ToString();
				SPSimpleItem spsimpleItem = item as SPSimpleItem;
				if (spsimpleItem != null)
				{
					text += spsimpleItem.RequestUniqueId;
				}
			}
			SPContext spcontext = (SPContext)context.Items[text];
			if (spcontext == null)
			{
				spcontext = new SPContext(context, item, web);
				context.Items[text] = spcontext;
			}
			return spcontext;
		}

		// Token: 0x0600C379 RID: 50041 RVA: 0x004F0760 File Offset: 0x004EE960
		public static SPContext GetContext(HttpContext context, int itemId, Type itemType)
		{
			if (context == null)
			{
				throw SPUtility.GetStandardArgumentNullException("context");
			}
			if (itemType == typeof(SPListItem))
			{
				throw new ArgumentException(SPResource.GetString("UsedMethodNotAllowSPListItem", new object[0]));
			}
			string text = SPContext.DefaultKey(context, null);
			if (itemId != 0)
			{
				text += itemId.ToString(CultureInfo.InvariantCulture);
			}
			text += itemType.ToString();
			return (SPContext)context.Items[text];
		}

		// Token: 0x0600C37A RID: 50042 RVA: 0x004F07E0 File Offset: 0x004EE9E0
		public static SPContext GetContext(SPWeb web)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			if (web.Context != null)
			{
				return web.Context;
			}
			if (HttpContext.Current != null)
			{
				SPContext spcontext = SPContext.GetContext(HttpContext.Current);
				if (spcontext.Web != null && spcontext.Web.ID == web.ID && spcontext.Web.CurrentUser != null && spcontext.Web.CurrentUser.ID == web.CurrentUser.ID)
				{
					return spcontext;
				}
			}
			if (web.Context == null)
			{
				SPContext spcontext = new SPContext(null, 0, Guid.Empty, web);
				web.Context = spcontext;
			}
			return web.Context;
		}

		// Token: 0x0600C37B RID: 50043 RVA: 0x004F0890 File Offset: 0x004EEA90
		public void CacheWeb(string key, SPWeb web)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			IDictionary<string, SPWeb> dictionary = this.m_context.Items["SPWebCacheKey"] as IDictionary<string, SPWeb>;
			if (dictionary == null)
			{
				dictionary = (this.m_context.Items["SPWebCacheKey"] = new Dictionary<string, SPWeb>());
			}
			SPWeb spweb;
			if (dictionary.TryGetValue(key, out spweb))
			{
				throw new InvalidOperationException("Cannot cache an spweb on a key where there is currently one");
			}
			dictionary[key] = web;
			if (dictionary.Count > 10)
			{
				ULS.SendTraceTag(1708500U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.High, "Tried to cache an excessive number ({0}) of SPWebs on one request.", new object[] { dictionary.Count });
				return;
			}
		}

		// Token: 0x0600C37C RID: 50044 RVA: 0x004F0950 File Offset: 0x004EEB50
		public bool ClearCachedWeb(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			IDictionary<string, SPWeb> dictionary = this.m_context.Items["SPWebCacheKey"] as IDictionary<string, SPWeb>;
			return dictionary != null && dictionary.Remove(key);
		}

		// Token: 0x0600C37D RID: 50045 RVA: 0x004F0998 File Offset: 0x004EEB98
		public SPWeb GetCachedWeb(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			IDictionary<string, SPWeb> dictionary = this.m_context.Items["SPWebCacheKey"] as IDictionary<string, SPWeb>;
			SPWeb spweb;
			if (dictionary == null || !dictionary.TryGetValue(key, out spweb))
			{
				return null;
			}
			return spweb;
		}

		// Token: 0x0600C37E RID: 50046 RVA: 0x004F09E4 File Offset: 0x004EEBE4
		internal static bool TryFreeCachedWebs(HttpContext context)
		{
			bool flag = false;
			IDictionary<string, SPWeb> dictionary = context.Items["SPWebCacheKey"] as IDictionary<string, SPWeb>;
			if (dictionary != null)
			{
				flag = true;
				context.Items.Remove("SPWebCacheKey");
				foreach (KeyValuePair<string, SPWeb> keyValuePair in dictionary)
				{
					string key = keyValuePair.Key;
					SPWeb value = keyValuePair.Value;
					ULS.SendTraceTag(1708501U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Releasing SPRequest with key {0} at the end of the HttpRequest as expected.", new object[] { key });
					value.Close();
				}
			}
			return flag;
		}

		// Token: 0x0600C37F RID: 50047 RVA: 0x004F0A98 File Offset: 0x004EEC98
		public static bool IsSiteInContextSubscription(string url)
		{
			if (!SPContext.IsCurrentContextInitialized)
			{
				throw new InvalidOperationException();
			}
			bool flag2;
			try
			{
				SPSite site = SPContext.Current.Site;
				bool flag = false;
				if (site != null)
				{
					Guid guid = SPSite.LookupSubscriptionId(url);
					Guid safeSubScriptionId = site.SafeSubScriptionId;
					flag = safeSubScriptionId == guid;
					if (!flag)
					{
						ULS.SendTraceTag(538849555U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, string.Format("Site [Url={0}, Subscription={1}], Context [Subscription={2}]", url, guid, safeSubScriptionId));
					}
				}
				flag2 = flag;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(538981443U, ULSCat.msoulscat_WSS_SiteSubscription, ex);
				throw;
			}
			return flag2;
		}

		// Token: 0x0600C380 RID: 50048 RVA: 0x004F0B30 File Offset: 0x004EED30
		internal void RegisterForDisposal(IDisposable obj)
		{
			IList<IDisposable> list = this.m_context.Items["strDisposalQueue"] as IList<IDisposable>;
			if (list == null)
			{
				list = (this.m_context.Items["strDisposalQueue"] = new List<IDisposable>());
			}
			list.Add(obj);
		}

		// Token: 0x0600C381 RID: 50049 RVA: 0x004F0B80 File Offset: 0x004EED80
		internal static bool DisposeDisposableObjects(HttpContext context)
		{
			IList<IDisposable> list = context.Items["strDisposalQueue"] as IList<IDisposable>;
			bool flag = false;
			if (list != null)
			{
				foreach (IDisposable disposable in list)
				{
					try
					{
						disposable.Dispose();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6046307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DisposeDisposableObjects threw an exception disposing of an object: {0}", new object[] { ex });
					}
					flag = true;
				}
				list.Clear();
				context.Items["strDisposalQueue"] = null;
			}
			return flag;
		}

		// Token: 0x17003AA8 RID: 15016
		// (get) Token: 0x0600C382 RID: 50050 RVA: 0x004F0C38 File Offset: 0x004EEE38
		// (set) Token: 0x0600C383 RID: 50051 RVA: 0x004F0C40 File Offset: 0x004EEE40
		public SPContext.GetCachedField FieldControlCacheGetCallback
		{
			get
			{
				return this.m_cachedFieldGet;
			}
			set
			{
				this.m_cachedFieldGet = value;
			}
		}

		// Token: 0x17003AA9 RID: 15017
		// (get) Token: 0x0600C384 RID: 50052 RVA: 0x004F0C49 File Offset: 0x004EEE49
		// (set) Token: 0x0600C385 RID: 50053 RVA: 0x004F0C51 File Offset: 0x004EEE51
		public SPContext.SetCachedField FieldControlCacheSetCallback
		{
			get
			{
				return this.m_cachedFieldSet;
			}
			set
			{
				this.m_cachedFieldSet = value;
			}
		}

		// Token: 0x17003AAA RID: 15018
		// (get) Token: 0x0600C386 RID: 50054 RVA: 0x004F0C5A File Offset: 0x004EEE5A
		// (set) Token: 0x0600C387 RID: 50055 RVA: 0x004F0C67 File Offset: 0x004EEE67
		public bool UseDefaultCachePolicy
		{
			get
			{
				return SPRequestModule.IsUsingDefaultCachePolicy(this.m_context);
			}
			set
			{
				SPRequestModule.SetUseDefaultCachePolicy(this.m_context, value);
			}
		}

		// Token: 0x0600C388 RID: 50056 RVA: 0x004F0C75 File Offset: 0x004EEE75
		public void SetDesignTimeOnContext()
		{
			this.SetDesignTimeContext(this.Web, null, false);
		}

		// Token: 0x0600C389 RID: 50057 RVA: 0x004F0C88 File Offset: 0x004EEE88
		public static void UpdateAfterUrlRewrite()
		{
			if (HttpContext.Current == null)
			{
				throw new InvalidOperationException(SPResource.GetString("UpdateAfterUrlRewriteNoContext", new object[0]));
			}
			if (HttpContext.Current.CurrentNotification == RequestNotification.AuthenticateRequest || HttpContext.Current.CurrentNotification == RequestNotification.AuthorizeRequest)
			{
				SPAlternateUrl.ResetContextUri();
				return;
			}
			throw new InvalidOperationException(SPResource.GetString("UpdateAfterUrlRewriteIncorrectStage", new object[] { HttpContext.Current.CurrentNotification }));
		}

		// Token: 0x0600C38A RID: 50058 RVA: 0x004F0CFB File Offset: 0x004EEEFB
		internal void SetDesignTimeContext(SPWeb web, string pageUrl)
		{
			this.SetDesignTimeContext(web, pageUrl, false);
		}

		// Token: 0x0600C38B RID: 50059 RVA: 0x004F0D08 File Offset: 0x004EEF08
		internal void SetDesignTimeContext(SPWeb web, string pageUrl, bool isRemoteAuthoringTime)
		{
			this.m_isDesignTime = true;
			if (isRemoteAuthoringTime)
			{
				this.m_isRemoteAuthoringTime = true;
			}
			this.m_web = web;
			if (!string.IsNullOrEmpty(pageUrl) && !SPUtility.StsCompareStrings(pageUrl, this.m_pageUrl))
			{
				int num = -1;
				int num2 = 59;
				SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(pageUrl);
				int num3;
				object obj;
				this.m_web.GetMetadataForUrl(pageUrl, spresourcePath, num2, out this.m_listId, out num3, out num, out obj);
				this.ItemId = num3;
				this.m_pageUrl = pageUrl;
				this.m_item = null;
				this.m_listInited = false;
				this.m_list = null;
			}
			SPListItem listItem = this.ListItem;
			if (listItem != null)
			{
				object obj2 = null;
				try
				{
					obj2 = this.ListItem.GetValue("PublishingAssociatedContentType", false);
				}
				catch (ArgumentException)
				{
				}
				if (obj2 != null)
				{
					string text = obj2.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = ";#";
						int num4 = text.IndexOf(text2);
						int num5 = -1;
						if (num4 >= 0)
						{
							num5 = text.IndexOf(text2, num4 + text2.Length);
						}
						string text3 = null;
						if (num5 >= 0)
						{
							text3 = text.Substring(num4 + text2.Length, num5 - num4 - text2.Length);
						}
						if (!string.IsNullOrEmpty(text3))
						{
							this.m_oldCt = this.Site.RootWeb.ContentTypes[text3];
							if (this.m_oldCt != null)
							{
								this.m_hasDesignTimeContentType = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600C38C RID: 50060 RVA: 0x004F0E70 File Offset: 0x004EF070
		internal void UnSetDesignTimeContext()
		{
			this.m_isDesignTime = false;
			this.m_isRemoteAuthoringTime = false;
			this.m_hasDesignTimeContentType = false;
		}

		// Token: 0x0600C38D RID: 50061 RVA: 0x004F0E88 File Offset: 0x004EF088
		internal void UpdateContextFromTarget(SPSecurableObject pageTarget)
		{
			if (pageTarget is SPListItem)
			{
				SPListItem splistItem = (SPListItem)pageTarget;
				this.m_item = splistItem;
				this.ItemId = this.m_item.ID;
				this.m_list = splistItem.ParentList;
				this.m_listId = this.m_list.ID;
				this.m_isListIdSet = true;
				this.m_listInited = true;
				return;
			}
			if (pageTarget is SPList)
			{
				this.m_list = (SPList)pageTarget;
				this.m_listId = this.m_list.ID;
				this.m_isListIdSet = true;
				this.ItemId = 0;
				return;
			}
			if (pageTarget is SPWeb)
			{
				this.m_web = (SPWeb)pageTarget;
				this.ItemId = 0;
				if (!this.m_isListIdSet)
				{
					this.m_listId = Guid.Empty;
					this.m_isListIdSet = true;
				}
			}
		}

		// Token: 0x0600C38E RID: 50062 RVA: 0x004F0F54 File Offset: 0x004EF154
		public void ResetItem()
		{
			this.m_item = null;
			this.m_file = null;
			this.m_bFileLevelSet = false;
			this.m_ct = null;
			this.m_listItemVersion = null;
			this.m_DisplayName = null;
			this.m_isCurrentItemVersion = false;
			this.m_isCurrentItemVersionSet = false;
			this.m_isItemVersionSet = false;
			this.m_oldCt = null;
		}

		// Token: 0x0600C38F RID: 50063 RVA: 0x004F0FA8 File Offset: 0x004EF1A8
		private static string DefaultKey(HttpContext context, SPWeb web)
		{
			if (web == null)
			{
				web = SPControl.GetContextWeb(context);
			}
			return "HttpHandlerSPListItem" + SPUtility.GetPageUrlPath(context) + ((web != null) ? web.ID.ToString() : string.Empty);
		}

		// Token: 0x17003AAB RID: 15019
		// (get) Token: 0x0600C390 RID: 50064 RVA: 0x004F0FEE File Offset: 0x004EF1EE
		private bool IsSPContextCurrent
		{
			get
			{
				return this.m_context != null && this == this.m_context.Items["DefaultSPContext"];
			}
		}

		// Token: 0x0600C391 RID: 50065 RVA: 0x004F1012 File Offset: 0x004EF212
		internal SPSiteMapNode GetCurrentNode(SiteMapProvider provider, SPWeb navigationWeb)
		{
			if (!this.m_bCurrentNodeInited)
			{
				this.m_currentNode = navigationWeb.CachedNavigation.GetCurrentNodeByUrl(provider, this.HttpRequestContext.Request.RawUrl);
				this.m_bCurrentNodeInited = true;
			}
			return this.m_currentNode;
		}

		// Token: 0x0600C392 RID: 50066 RVA: 0x004F104B File Offset: 0x004EF24B
		internal static void SetShouldInitThreadCultureWhenContextWebIsInited(HttpContext context)
		{
			if (context != null)
			{
				context.Items["ShouldInitThreadCultureWhenContextWebIsInited"] = true;
			}
		}

		// Token: 0x0600C393 RID: 50067 RVA: 0x004F1068 File Offset: 0x004EF268
		internal static bool GetShouldInitThreadCultureWhenContextWebIsInited(HttpContext context)
		{
			if (context != null)
			{
				object obj = context.Items["ShouldInitThreadCultureWhenContextWebIsInited"];
				if (obj is bool)
				{
					return (bool)obj;
				}
			}
			return false;
		}

		// Token: 0x04007275 RID: 29301
		internal const string strRemoteContextEntry = "remoteContextEntry";

		// Token: 0x04007276 RID: 29302
		internal const string strDefaultSPContext = "DefaultSPContext";

		// Token: 0x04007277 RID: 29303
		private const string strSPWebCacheKey = "SPWebCacheKey";

		// Token: 0x04007278 RID: 29304
		private const int intMaxSPWebCacheSize = 10;

		// Token: 0x04007279 RID: 29305
		private const string strDisposalQueue = "strDisposalQueue";

		// Token: 0x0400727A RID: 29306
		private const string ShouldInitThreadCultureWhenContextWebIsInited = "ShouldInitThreadCultureWhenContextWebIsInited";

		// Token: 0x0400727B RID: 29307
		private HttpContext m_context;

		// Token: 0x0400727C RID: 29308
		private bool m_forceInvalidItemId;

		// Token: 0x0400727D RID: 29309
		private bool m_isGroupRemoteContext;

		// Token: 0x0400727E RID: 29310
		private SiteMapNode m_siteMapNode;

		// Token: 0x0400727F RID: 29311
		private HashSet<string> m_setFields = new HashSet<string>();

		// Token: 0x04007280 RID: 29312
		private bool m_isRemoteAuthoringTime;

		// Token: 0x04007281 RID: 29313
		private bool m_isDesignTime;

		// Token: 0x04007282 RID: 29314
		private bool m_isInsideDataView;

		// Token: 0x04007283 RID: 29315
		private bool m_hasDesignTimeContentType;

		// Token: 0x04007284 RID: 29316
		private SPWeb m_web;

		// Token: 0x04007285 RID: 29317
		private SPGroup m_delegatedAdmins;

		// Token: 0x04007286 RID: 29318
		private SPSiteSubscription m_siteSubscription;

		// Token: 0x04007287 RID: 29319
		private bool m_siteSubscriptionInitialized;

		// Token: 0x04007288 RID: 29320
		private string accessibleString = string.Empty;

		// Token: 0x04007289 RID: 29321
		private bool m_isListTemplateSet;

		// Token: 0x0400728A RID: 29322
		private SPListTemplateType m_listTemplate = SPListTemplateType.InvalidType;

		// Token: 0x0400728B RID: 29323
		private bool m_isListIdSet;

		// Token: 0x0400728C RID: 29324
		private Guid m_listId = Guid.Empty;

		// Token: 0x0400728D RID: 29325
		private SPList m_list;

		// Token: 0x0400728E RID: 29326
		private bool m_listInited;

		// Token: 0x0400728F RID: 29327
		private int? m_itemId;

		// Token: 0x04007290 RID: 29328
		private string m_strItemId;

		// Token: 0x04007291 RID: 29329
		private int m_pageItemId;

		// Token: 0x04007292 RID: 29330
		private bool m_isPageItemIdSet;

		// Token: 0x04007293 RID: 29331
		private bool m_bInstanceitem;

		// Token: 0x04007294 RID: 29332
		private bool m_bExceptionitem;

		// Token: 0x04007295 RID: 29333
		private string m_InstanceitemId;

		// Token: 0x04007296 RID: 29334
		private string m_DisplayName;

		// Token: 0x04007297 RID: 29335
		private string m_ListItemServerRelativeUrl;

		// Token: 0x04007298 RID: 29336
		private bool m_isItemVersionSet;

		// Token: 0x04007299 RID: 29337
		private int m_itemVersion;

		// Token: 0x0400729A RID: 29338
		private bool m_isCurrentItemVersionSet;

		// Token: 0x0400729B RID: 29339
		private bool m_isCurrentItemVersion;

		// Token: 0x0400729C RID: 29340
		private bool m_bFileLevelSet;

		// Token: 0x0400729D RID: 29341
		private SPFileLevel m_currentFileLevel = SPFileLevel.Published;

		// Token: 0x0400729E RID: 29342
		private List<CssRegistrationRecord> m_css;

		// Token: 0x0400729F RID: 29343
		private List<CssRegistrationRecord> m_orderedCss;

		// Token: 0x040072A0 RID: 29344
		private SPPageComponent m_cpc;

		// Token: 0x040072A1 RID: 29345
		private int m_cpcNumber;

		// Token: 0x040072A2 RID: 29346
		private bool? m_isListViewOrListFormPage;

		// Token: 0x040072A3 RID: 29347
		private SPItem m_item;

		// Token: 0x040072A4 RID: 29348
		private SPListItemVersion m_listItemVersion;

		// Token: 0x040072A5 RID: 29349
		private SPFile m_file;

		// Token: 0x040072A6 RID: 29350
		private IList<SPContentType> m_contentTypes;

		// Token: 0x040072A7 RID: 29351
		private SPContentType m_oldCt;

		// Token: 0x040072A8 RID: 29352
		private bool m_contentTypeSetInQueryString;

		// Token: 0x040072A9 RID: 29353
		private SPContentType m_ct;

		// Token: 0x040072AA RID: 29354
		private bool m_bLoadContentTypes = true;

		// Token: 0x040072AB RID: 29355
		private string m_queryRootFolderUrl;

		// Token: 0x040072AC RID: 29356
		private string m_pageUrl;

		// Token: 0x040072AD RID: 29357
		private bool m_bInSavePostBack;

		// Token: 0x040072AE RID: 29358
		private string m_formTemplate;

		// Token: 0x040072AF RID: 29359
		private string m_rootFolderUrl;

		// Token: 0x040072B0 RID: 29360
		private bool m_rootFolderUrlInitialized;

		// Token: 0x040072B1 RID: 29361
		private static Guid s_guidUseSPResourcePath = new Guid("{b519c810-7ffd-4af8-b032-2f0c1a70e8a1}");

		// Token: 0x040072B2 RID: 29362
		private SPViewContext m_viewContext;

		// Token: 0x040072B3 RID: 29363
		private SPFormContext m_formContext;

		// Token: 0x040072B4 RID: 29364
		private SPMobileContext m_mobileContext;

		// Token: 0x040072B5 RID: 29365
		private HashSet<SPDemotedFieldKey> m_ctFieldRefs = new HashSet<SPDemotedFieldKey>();

		// Token: 0x040072B6 RID: 29366
		private IDictionary<string, SPWeb> m_dictScopeWebs;

		// Token: 0x040072B7 RID: 29367
		private IDictionary<SPDemotedFieldKey, object> m_dictItemFromPage;

		// Token: 0x040072B8 RID: 29368
		private bool m_RenderingFromMetainfo;

		// Token: 0x040072B9 RID: 29369
		private bool currentItemRenderedFromCurrentMetainfo;

		// Token: 0x040072BA RID: 29370
		private bool m_GettingItemFromContextItem;

		// Token: 0x040072BB RID: 29371
		private SPContext.GetCachedField m_cachedFieldGet;

		// Token: 0x040072BC RID: 29372
		private SPContext.SetCachedField m_cachedFieldSet;

		// Token: 0x040072BD RID: 29373
		private SPSiteMapNode m_currentNode;

		// Token: 0x040072BE RID: 29374
		private bool m_bCurrentNodeInited;

		// Token: 0x0200131D RID: 4893
		// (Invoke) Token: 0x0600C396 RID: 50070
		public delegate bool GetCachedField(string fieldName, out string cachedFieldValue);

		// Token: 0x0200131E RID: 4894
		// (Invoke) Token: 0x0600C39A RID: 50074
		public delegate void SetCachedField(string fieldName, string cachedFieldValue);
	}
}
