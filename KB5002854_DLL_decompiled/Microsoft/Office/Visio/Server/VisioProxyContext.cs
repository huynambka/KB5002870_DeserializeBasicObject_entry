using System;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Visio.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class VisioProxyContext
{
	private const string VisioProxyContextCacheKey = "Microsoft.Office.Visio.Server.ProxyContext";

	private VisioGraphicsServiceProxy serviceProxy;

	private VisioGraphicsServiceApplicationProxy serviceApplicationProxy;

	private Guid fileUniqueID;

	private DateTime fileLastModifiedDateTime;

	private bool fileRequiresCheckout;

	private string fileETag;

	internal static VisioProxyContext Default => GetContext(HttpContext.Current);

	internal static AuthenticationMode AuthenticationMode => SPSecurity.AuthenticationMode;

	internal static string CurrentUserSid
	{
		get
		{
			SPUser currentUser = CurrentUser;
			if (currentUser == null)
			{
				if (!CurrentWeb.AllowAnonymousAccess)
				{
					throw new UnauthorizedAccessException("Can't access current WSS user, expecting that to be true only if the site is setup for anonymous access, and it's most likely the user never authenticated yet");
				}
				return Constants.AnonymousSecurityIndetifier.Value;
			}
			if (AuthenticationMode == AuthenticationMode.Windows)
			{
				return currentUser.Sid;
			}
			return Constants.FormsAuthSecurityIdentifier.Value;
		}
	}

	internal static SPWeb CurrentWeb => SPControl.GetContextWeb(HttpContext.Current);

	internal static string CurrentUserName
	{
		get
		{
			SPUser currentUser = CurrentUser;
			if (currentUser != null)
			{
				return ((SPPrincipal)currentUser).LoginName;
			}
			return WindowsIdentity.GetCurrent().Name;
		}
	}

	internal static string CurrentUserDisplayName
	{
		get
		{
			SPUser currentUser = CurrentUser;
			if (currentUser != null)
			{
				return ((SPPrincipal)currentUser).Name;
			}
			return WindowsIdentity.GetCurrent().Name;
		}
	}

	internal static string CurrentUserResolutionID
	{
		get
		{
			SPUser currentUser = CurrentUser;
			if (currentUser != null)
			{
				try
				{
					string value = SPClaimProviderManager.Local.DecodeClaim(new UTF8Encoding().GetString(currentUser.GetBinaryId())).Value;
					if (!string.IsNullOrEmpty(value))
					{
						return string.Format(CultureInfo.InvariantCulture, "&lt;resolutionId provider=&quot;AD&quot;&gt;&lt;localId sid=&quot;{0}&quot;/&gt;&lt;/resolutionId&gt;", new object[1] { value });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2156441u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "Unable to get resolution ID: Exception={0}", ex);
					return string.Empty;
				}
			}
			return string.Empty;
		}
	}

	internal static bool IsAdmin => AdminCheck();

	internal static bool HasVisioGraphicsServiceApplicationProxy
	{
		get
		{
			SPServiceApplicationProxy defaultProxy = SPServiceContext.Current.GetDefaultProxy(typeof(VisioGraphicsServiceApplicationProxy));
			if ((SPPersistedObject)(object)defaultProxy != (SPPersistedObject)null)
			{
				return defaultProxy is VisioGraphicsServiceApplicationProxy;
			}
			return false;
		}
	}

	internal Guid CurrentFileUniqueID
	{
		get
		{
			return fileUniqueID;
		}
		set
		{
			fileUniqueID = value;
		}
	}

	internal DateTime CurrentFileLastModifiedDateTime
	{
		get
		{
			return fileLastModifiedDateTime;
		}
		set
		{
			fileLastModifiedDateTime = value;
		}
	}

	internal bool CurrentFileRequiresCheckout
	{
		get
		{
			return fileRequiresCheckout;
		}
		set
		{
			fileRequiresCheckout = value;
		}
	}

	internal string CurrentFileETag
	{
		get
		{
			return fileETag;
		}
		set
		{
			fileETag = ETagHelper.RemoveQuotes(value);
		}
	}

	internal VisioGraphicsServiceApplicationProxy Proxy => serviceApplicationProxy;

	private static SPUser CurrentUser
	{
		get
		{
			SPUser currentUser = CurrentWeb.CurrentUser;
			if (currentUser == null && !CurrentWeb.AllowAnonymousAccess)
			{
				throw new InvalidOperationException("CurrentUser: Can't access current WSS user, expecting that to be true only if the site is setup for anonymous access, and it's most likely the user never authenticated yet");
			}
			return currentUser;
		}
	}

	internal VisioProxyContext()
	{
		serviceProxy = RetrieveVisioGraphicsServiceProxy();
		serviceApplicationProxy = RetrieveVisioGraphicsServiceApplicationProxy();
	}

	internal VisioProxyContext(string proxyName)
	{
		serviceProxy = RetrieveVisioGraphicsServiceProxy();
		serviceApplicationProxy = RetrieveVisioGraphicsServiceApplicationProxy(proxyName);
	}

	internal static VisioProxyContext Get(string proxyName)
	{
		return new VisioProxyContext(proxyName);
	}

	internal static VisioGraphicsServiceApplicationProxy RetrieveVisioGraphicsServiceApplicationProxy()
	{
		VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = SPServiceContext.Current.GetDefaultProxy(typeof(VisioGraphicsServiceApplicationProxy)) as VisioGraphicsServiceApplicationProxy;
		if ((SPPersistedObject)(object)visioGraphicsServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1437708u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "Unable to find Visio Graphics Service application proxy associated with this site");
			throw new InvalidOperationException(StringResourceManager.GetString("SiteSpecificVisioGrpahicsServiceApplicationProxyNotFound"));
		}
		return visioGraphicsServiceApplicationProxy;
	}

	internal VisioGraphicsServiceApplicationProxy RetrieveVisioGraphicsServiceApplicationProxy(string proxyName)
	{
		VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = null;
		foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)serviceProxy).ApplicationProxies)
		{
			if ((SPPersistedObject)null != (SPPersistedObject)(object)item && ((object)item).GetType().Equals(typeof(VisioGraphicsServiceApplicationProxy)))
			{
				visioGraphicsServiceApplicationProxy = (VisioGraphicsServiceApplicationProxy)(object)item;
				if (string.Compare(((SPPersistedObject)visioGraphicsServiceApplicationProxy).Name, proxyName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					break;
				}
				visioGraphicsServiceApplicationProxy = null;
			}
		}
		if ((SPPersistedObject)(object)visioGraphicsServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1437709u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "Unable to find Visio Graphics Service application proxy with name {0}", proxyName);
			throw new InvalidOperationException(StringResourceManager.GetString(string.Format(CultureInfo.InvariantCulture, "VisioServiceApplicationProxyNotFound", new object[1] { proxyName })));
		}
		return visioGraphicsServiceApplicationProxy;
	}

	private static VisioProxyContext GetContext(HttpContext httpContext)
	{
		if (httpContext == null)
		{
			return null;
		}
		if (httpContext.Items.Contains("Microsoft.Office.Visio.Server.ProxyContext"))
		{
			return (VisioProxyContext)httpContext.Items["Microsoft.Office.Visio.Server.ProxyContext"];
		}
		VisioProxyContext visioProxyContext = new VisioProxyContext();
		httpContext.Items.Add("Microsoft.Office.Visio.Server.ProxyContext", visioProxyContext);
		return visioProxyContext;
	}

	private static VisioGraphicsServiceProxy RetrieveVisioGraphicsServiceProxy()
	{
		VisioGraphicsServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("VisioServiceProxyNotFound"));
		}
		return value;
	}

	private static bool AdminCheck()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			return val.IsCurrentUserGlobalAdmin() || val.IsCurrentUserMachineAdmin();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
