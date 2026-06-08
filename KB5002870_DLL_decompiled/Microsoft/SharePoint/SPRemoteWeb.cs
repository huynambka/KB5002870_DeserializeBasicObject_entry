using System;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RemoteWeb", ServerTypeId = "{E31F488B-8615-4434-87A8-381B3AF1EE3B}", IsBeta = true)]
public class SPRemoteWeb
{
	private SPWeb m_web;

	internal static readonly Guid UseSiteIdHintKillSwitch = new Guid("9803E581-78FD-4769-88E1-8D1B7403344F");

	[ClientCallableProperty(Name = "Web", IsBeta = true, SetProperty = false)]
	internal SPWeb SPWeb => m_web;

	[ClientCallableProperty]
	public bool CanSendEmail
	{
		get
		{
			if (m_web != null)
			{
				return SPUtility.IsEmailServerSet(m_web);
			}
			throw new InvalidOperationException();
		}
	}

	[ClientCallableProperty]
	public bool ShareByEmailEnabled
	{
		get
		{
			if (m_web != null && m_web.Site != null)
			{
				return m_web.Site.ShareByEmailEnabled;
			}
			throw new InvalidOperationException();
		}
	}

	[ClientCallableProperty]
	public bool ShareByLinkEnabled
	{
		get
		{
			if (m_web != null && m_web.Site != null)
			{
				return m_web.Site.ShareByLinkEnabled;
			}
			throw new InvalidOperationException();
		}
	}

	[ClientCallableMethod]
	public SPRemoteWeb(string requestUrl)
		: this(requestUrl, bypassNoScriptCheck: false)
	{
	}

	private SPRemoteWeb(string requestUrl, bool bypassNoScriptCheck)
	{
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		bool flag = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPRemoteWeb.Constructor", TaggingUtilities.ReserveTag(6046336u), TaggingUtilities.ReserveTag(6046337u), TaggingUtilities.ReserveTag(6046338u));
		try
		{
			if (!string.IsNullOrEmpty(requestUrl))
			{
				if (SPContext.Current == null)
				{
					throw new SPException("SPRemoteWeb error: SPContext.Current is null");
				}
				if (HttpContext.Current != null)
				{
					object obj = HttpContext.Current.Items["RemoteWebId"];
					if (obj is Guid && SPContext.Current.Web != null && SPContext.Current.Web.ID.Equals(obj))
					{
						if (!SPKillSwitch.IsActivated(UseSiteIdHintKillSwitch, "11/25/2017", "STS_UseSiteIdHintWhenGettingSPRemoteWeb"))
						{
							object obj2 = HttpContext.Current.Items["RemoteSiteId"];
							if (!(obj2 is Guid) || SPContext.Current.Site.ID.Equals(obj2))
							{
								m_web = SPContext.Current.Web;
								sPReliabilityMonitor.Success();
								flag = true;
							}
						}
						else
						{
							m_web = SPContext.Current.Web;
							sPReliabilityMonitor.Success();
							flag = true;
						}
					}
				}
				if (flag || ((SPContext.Current.Web == null || !SPContext.Current.Web.SiteSubscriptionSettingsCache.NoScriptPolicySet) && !SPUtility.CheckSPMountPointSecurity(bThrow: true, bypassNoScriptCheck)))
				{
					return;
				}
				string key = GenerateCacheKey(requestUrl);
				m_web = SPContext.Current.GetCachedWeb(key);
				if (m_web == null)
				{
					sPSite = new SPSite(requestUrl);
					if (SPContext.Current.Site != null)
					{
						SPSiteSubscription.AreSubscriptionsCompatible(SPContext.Current.Site, sPSite, bThrowIfNotCompatible: true);
					}
					sPWeb = sPSite.OpenWeb();
					SPContext.Current.CacheWeb(key, sPWeb);
					SPContext.Current.RegisterForDisposal(sPSite);
					m_web = sPWeb;
				}
				sPReliabilityMonitor.Success();
				flag = true;
				return;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046339u), "SPRemoteWeb.Constructor:NullOrEmptyUrl");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "requestUrl"), "requestUrl");
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		finally
		{
			if (!flag)
			{
				m_web = null;
				sPWeb?.Dispose();
				sPSite?.Dispose();
			}
		}
	}

	internal static SPRemoteWeb CreateUnsafeRemoteWeb(string requestUrl)
	{
		return new SPRemoteWeb(requestUrl, bypassNoScriptCheck: true);
	}

	internal static string GenerateCacheKey(string requestUrl)
	{
		return "7B9F198A-8AC3-4BD0-86FE-3DB3079129C0_SPRemoteWeb_" + requestUrl;
	}

	[ClientCallableMethod]
	[PoundPercentUnsafe("Use GetFileByServerRelativePath(SPResourcePath path) instead", ID = "b6761da6-a4e1-4B8B-97a6-a72c5833d2B1")]
	public SPFile GetFileByServerRelativeUrl(string serverRelativeFileUrl)
	{
		if (m_web != null)
		{
			return m_web.GetFile(serverRelativeFileUrl);
		}
		throw new InvalidOperationException();
	}

	[ClientCallableMethod]
	public SPFile GetFileByServerRelativePath(SPResourcePath serverRelatvieFilePath)
	{
		if (m_web != null)
		{
			return m_web.GetFile(serverRelatvieFilePath);
		}
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public SPFile GetFileByUrl(string fileUrl)
	{
		if (m_web != null)
		{
			if (!SPKillSwitch.IsActivated(new Guid("8B732B78-E242-422E-A6F3-1751398B887A"), "1/21/2016", "STS_RemoteWebGetFileUrlByUrl"))
			{
				return m_web.GetFileByUrl(fileUrl);
			}
			throw new SPExperimentalFeatureException();
		}
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "RemoteWebInvalidWeb"));
	}

	[ClientCallableMethod]
	public SPList GetListById(Guid listGuid)
	{
		if (m_web != null)
		{
			return m_web.Lists[listGuid];
		}
		throw new InvalidOperationException();
	}

	[ClientCallableMethod]
	public SPList GetListByServerRelativeUrl(string serverRelativeUrl)
	{
		if (m_web != null)
		{
			return m_web.GetList(serverRelativeUrl);
		}
		throw new InvalidOperationException();
	}

	[ClientCallableExceptionConstraint(FixedId = "ServerRelativeUrlDoesntCorrespondToFolder", Condition = "serverRelativeUrl doesn't correspond to a folder", ErrorType = typeof(FileNotFoundException), ErrorCode = -2147024894)]
	[ClientCallableMethod(Name = "GetFolderByServerRelativeUrl", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read, ReturnObjectIdentity = true)]
	public SPFolder GetFolderByServerRelativeUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string serverRelativeUrl)
	{
		if (m_web != null)
		{
			return m_web.GetFolder(serverRelativeUrl);
		}
		throw new InvalidOperationException();
	}

	[ClientCallableExceptionConstraint(FixedId = "OutOfRange", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "The specified groupId value does not match a valid SharePoint Group object.")]
	[ClientCallableMethod]
	public SPGroup GetGroupById(int groupId)
	{
		if (m_web != null)
		{
			if (groupId < 0)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(6902731u, ULSCat.msoulscat_WSS_General, "groupId", typeof(ArgumentOutOfRangeException));
			}
			return m_web.SiteGroups.GetByID(groupId);
		}
		throw new InvalidOperationException();
	}

	internal ObjectSharingContext GetObjectSharingContext(SharingInput input, bool retrieveSharingInformation)
	{
		if (m_web != null)
		{
			SPReliabilityMonitorBase.WriteStartTag(6907905u, "Get remote object sharing context", null, default(Guid), SPLogType.Diagnostic);
			return SPWeb.GetObjectSharingContextInternal(input, retrieveSharingInformation);
		}
		throw new InvalidOperationException();
	}
}
