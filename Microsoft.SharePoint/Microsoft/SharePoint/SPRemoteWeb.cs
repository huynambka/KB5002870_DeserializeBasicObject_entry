using System;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015EB RID: 5611
	[ClientCallableType(Name = "RemoteWeb", ServerTypeId = "{E31F488B-8615-4434-87A8-381B3AF1EE3B}", IsBeta = true)]
	public class SPRemoteWeb
	{
		// Token: 0x0600E4E2 RID: 58594 RVA: 0x0059F0D4 File Offset: 0x0059D2D4
		[ClientCallableMethod]
		public SPRemoteWeb(string requestUrl)
			: this(requestUrl, false)
		{
		}

		// Token: 0x0600E4E3 RID: 58595 RVA: 0x0059F0E0 File Offset: 0x0059D2E0
		private SPRemoteWeb(string requestUrl, bool bypassNoScriptCheck)
		{
			SPSite spsite = null;
			SPWeb spweb = null;
			bool flag = false;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPRemoteWeb.Constructor", TaggingUtilities.ReserveTag(6046336U), TaggingUtilities.ReserveTag(6046337U), TaggingUtilities.ReserveTag(6046338U), SPLogType.Engagement, null))
			{
				try
				{
					if (string.IsNullOrEmpty(requestUrl))
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046339U), "SPRemoteWeb.Constructor:NullOrEmptyUrl", null);
						throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "requestUrl" }), "requestUrl");
					}
					if (SPContext.Current == null)
					{
						throw new SPException("SPRemoteWeb error: SPContext.Current is null");
					}
					if (HttpContext.Current != null)
					{
						object obj = HttpContext.Current.Items["RemoteWebId"];
						if (obj is Guid && SPContext.Current.Web != null && SPContext.Current.Web.ID.Equals(obj))
						{
							if (!SPKillSwitch.IsActivated(SPRemoteWeb.UseSiteIdHintKillSwitch, "11/25/2017", "STS_UseSiteIdHintWhenGettingSPRemoteWeb"))
							{
								object obj2 = HttpContext.Current.Items["RemoteSiteId"];
								if (!(obj2 is Guid) || SPContext.Current.Site.ID.Equals(obj2))
								{
									this.m_web = SPContext.Current.Web;
									spreliabilityMonitor.Success(null);
									flag = true;
								}
							}
							else
							{
								this.m_web = SPContext.Current.Web;
								spreliabilityMonitor.Success(null);
								flag = true;
							}
						}
					}
					if (!flag && ((SPContext.Current.Web != null && SPContext.Current.Web.SiteSubscriptionSettingsCache.NoScriptPolicySet) || SPUtility.CheckSPMountPointSecurity(true, bypassNoScriptCheck)))
					{
						string text = SPRemoteWeb.GenerateCacheKey(requestUrl);
						this.m_web = SPContext.Current.GetCachedWeb(text);
						if (this.m_web == null)
						{
							spsite = new SPSite(requestUrl);
							if (SPContext.Current.Site != null)
							{
								SPSiteSubscription.AreSubscriptionsCompatible(SPContext.Current.Site, spsite, true);
							}
							spweb = spsite.OpenWeb();
							SPContext.Current.CacheWeb(text, spweb);
							SPContext.Current.RegisterForDisposal(spsite);
							this.m_web = spweb;
						}
						spreliabilityMonitor.Success(null);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				finally
				{
					if (!flag)
					{
						this.m_web = null;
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
			}
		}

		// Token: 0x0600E4E4 RID: 58596 RVA: 0x0059F3A8 File Offset: 0x0059D5A8
		internal static SPRemoteWeb CreateUnsafeRemoteWeb(string requestUrl)
		{
			return new SPRemoteWeb(requestUrl, true);
		}

		// Token: 0x170045ED RID: 17901
		// (get) Token: 0x0600E4E5 RID: 58597 RVA: 0x0059F3B1 File Offset: 0x0059D5B1
		[ClientCallableProperty(Name = "Web", IsBeta = true, SetProperty = false)]
		internal SPWeb SPWeb
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600E4E6 RID: 58598 RVA: 0x0059F3B9 File Offset: 0x0059D5B9
		internal static string GenerateCacheKey(string requestUrl)
		{
			return "7B9F198A-8AC3-4BD0-86FE-3DB3079129C0_SPRemoteWeb_" + requestUrl;
		}

		// Token: 0x0600E4E7 RID: 58599 RVA: 0x0059F3C6 File Offset: 0x0059D5C6
		[ClientCallableMethod]
		[PoundPercentUnsafe("Use GetFileByServerRelativePath(SPResourcePath path) instead", ID = "b6761da6-a4e1-4B8B-97a6-a72c5833d2B1")]
		public SPFile GetFileByServerRelativeUrl(string serverRelativeFileUrl)
		{
			if (this.m_web != null)
			{
				return this.m_web.GetFile(serverRelativeFileUrl);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4E8 RID: 58600 RVA: 0x0059F3E2 File Offset: 0x0059D5E2
		[ClientCallableMethod]
		public SPFile GetFileByServerRelativePath(SPResourcePath serverRelatvieFilePath)
		{
			if (this.m_web != null)
			{
				return this.m_web.GetFile(serverRelatvieFilePath);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4E9 RID: 58601 RVA: 0x0059F400 File Offset: 0x0059D600
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPFile GetFileByUrl(string fileUrl)
		{
			if (this.m_web == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebInvalidWeb", new object[0]));
			}
			if (!SPKillSwitch.IsActivated(new Guid("8B732B78-E242-422E-A6F3-1751398B887A"), "1/21/2016", "STS_RemoteWebGetFileUrlByUrl"))
			{
				return this.m_web.GetFileByUrl(fileUrl);
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0600E4EA RID: 58602 RVA: 0x0059F45D File Offset: 0x0059D65D
		[ClientCallableMethod]
		public SPList GetListById(Guid listGuid)
		{
			if (this.m_web != null)
			{
				return this.m_web.Lists[listGuid];
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4EB RID: 58603 RVA: 0x0059F47E File Offset: 0x0059D67E
		[ClientCallableMethod]
		public SPList GetListByServerRelativeUrl(string serverRelativeUrl)
		{
			if (this.m_web != null)
			{
				return this.m_web.GetList(serverRelativeUrl);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4EC RID: 58604 RVA: 0x0059F49A File Offset: 0x0059D69A
		[ClientCallableMethod(Name = "GetFolderByServerRelativeUrl", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read, ReturnObjectIdentity = true)]
		[ClientCallableExceptionConstraint(FixedId = "ServerRelativeUrlDoesntCorrespondToFolder", Condition = "serverRelativeUrl doesn't correspond to a folder", ErrorType = typeof(FileNotFoundException), ErrorCode = -2147024894)]
		public SPFolder GetFolderByServerRelativeUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string serverRelativeUrl)
		{
			if (this.m_web != null)
			{
				return this.m_web.GetFolder(serverRelativeUrl);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600E4ED RID: 58605 RVA: 0x0059F4B8 File Offset: 0x0059D6B8
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "OutOfRange", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The specified groupId value does not match a valid SharePoint Group object.")]
		public SPGroup GetGroupById(int groupId)
		{
			if (this.m_web != null)
			{
				if (groupId < 0)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(6902731U, ULSCat.msoulscat_WSS_General, "groupId", typeof(ArgumentOutOfRangeException));
				}
				return this.m_web.SiteGroups.GetByID(groupId);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x170045EE RID: 17902
		// (get) Token: 0x0600E4EE RID: 58606 RVA: 0x0059F506 File Offset: 0x0059D706
		[ClientCallableProperty]
		public bool CanSendEmail
		{
			get
			{
				if (this.m_web != null)
				{
					return SPUtility.IsEmailServerSet(this.m_web);
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170045EF RID: 17903
		// (get) Token: 0x0600E4EF RID: 58607 RVA: 0x0059F521 File Offset: 0x0059D721
		[ClientCallableProperty]
		public bool ShareByEmailEnabled
		{
			get
			{
				if (this.m_web != null && this.m_web.Site != null)
				{
					return this.m_web.Site.ShareByEmailEnabled;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170045F0 RID: 17904
		// (get) Token: 0x0600E4F0 RID: 58608 RVA: 0x0059F54E File Offset: 0x0059D74E
		[ClientCallableProperty]
		public bool ShareByLinkEnabled
		{
			get
			{
				if (this.m_web != null && this.m_web.Site != null)
				{
					return this.m_web.Site.ShareByLinkEnabled;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600E4F1 RID: 58609 RVA: 0x0059F57C File Offset: 0x0059D77C
		internal ObjectSharingContext GetObjectSharingContext(SharingInput input, bool retrieveSharingInformation)
		{
			if (this.m_web != null)
			{
				SPReliabilityMonitorBase.WriteStartTag(6907905U, "Get remote object sharing context", null, default(Guid), SPLogType.Diagnostic, null, null);
				return SPWeb.GetObjectSharingContextInternal(input, retrieveSharingInformation);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x04009003 RID: 36867
		private SPWeb m_web;

		// Token: 0x04009004 RID: 36868
		internal static readonly Guid UseSiteIdHintKillSwitch = new Guid("9803E581-78FD-4769-88E1-8D1B7403344F");
	}
}
