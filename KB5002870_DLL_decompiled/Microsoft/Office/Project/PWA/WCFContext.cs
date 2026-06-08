using System;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.PSIAuth;
using Microsoft.Office.Project.Server.Router;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class WCFContext : PJContext
{
	protected WCFContext(bool isWebServiceCall, SPWeb spWeb)
		: base(isWebServiceCall, spWeb)
	{
	}

	public static WCFContext GetContext(MessageHeaders messageHeadersCollection, ServiceSecurityContext serviceSecurityContext, Uri originalTargetUri)
	{
		if (messageHeadersCollection == null)
		{
			throw new ArgumentNullException("messageHeadersCollection");
		}
		if (serviceSecurityContext == null)
		{
			throw new ArgumentNullException("serviceSecurityContext");
		}
		if (originalTargetUri == null || string.IsNullOrEmpty(originalTargetUri.AbsoluteUri))
		{
			throw new ArgumentNullException("originalTargetUri");
		}
		if (SPContext.Current == null)
		{
			throw new InvalidOperationException("No current SP context for " + originalTargetUri.AbsoluteUri);
		}
		WCFContext wCFContext = null;
		try
		{
			wCFContext = new WCFContext(isWebServiceCall: true, SPContext.Current.Web);
			Guid guid = TryGetTrackingGuidFromHeader(messageHeadersCollection);
			if (guid != Guid.Empty)
			{
				wCFContext.ContextInfo.TrackingGuid = guid;
			}
			if (WcfTrustedFacadeHelperMethods.TryGetImpersonationContextInfo(originalTargetUri.ToString(), OperationContext.Current, out var impersonationHeader))
			{
				wCFContext.AuthenticateForSystemAccount();
				wCFContext.ImpersonationHeader = impersonationHeader;
			}
			else
			{
				wCFContext.Authenticate(serviceSecurityContext.PrimaryIdentity);
			}
			PJContext.CachedContext = wCFContext;
			return wCFContext;
		}
		catch
		{
			if (wCFContext != null)
			{
				wCFContext.Dispose();
				PJContext.CachedContext = null;
			}
			throw;
		}
	}

	private static Guid TryGetTrackingGuidFromHeader(MessageHeaders messageHeaders)
	{
		Guid result = MessageUtilities.GetMessageHeaderContent<Guid>(messageHeaders, "PSTrackingGuid", "http://Microsoft.Office.Project.Server", throwIfHeaderNotFound: false);
		if (result == Guid.Empty && WcfTrustedFacadeHelperMethods.TryGetHeaderValueFromContext(OperationContext.Current, PSIAuthUtil.PSTrackingGuidKey, out var headerValue))
		{
			Guid.TryParse(headerValue, out result);
		}
		return result;
	}
}
