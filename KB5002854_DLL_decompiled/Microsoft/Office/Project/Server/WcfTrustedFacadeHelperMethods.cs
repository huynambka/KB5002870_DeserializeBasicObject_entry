using System;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Router;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

internal static class WcfTrustedFacadeHelperMethods
{
	internal static bool TryGetHeaderValueFromContext(OperationContext context, string headerName, out string headerValue)
	{
		headerValue = null;
		if (!(context.IncomingMessageProperties[HttpRequestMessageProperty.Name] is HttpRequestMessageProperty httpRequestMessageProperty))
		{
			return false;
		}
		headerValue = httpRequestMessageProperty.Headers[headerName];
		if (!string.IsNullOrEmpty(headerValue))
		{
			return true;
		}
		headerValue = null;
		return false;
	}

	internal static string GetOriginalTarget(HttpContext context, Message message)
	{
		string text;
		if (context != null)
		{
			text = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority) + context.Request.RawUrl;
		}
		else
		{
			if (message == null)
			{
				throw new InvalidOperationException("Could not get the original target, both the context and the message were null");
			}
			text = MessageUtilities.GetMessageHeaderContent<string>(ref message, "PjOriginalTarget", "http://Microsoft.Office.Project.Server", throwIfHeaderNotFound: true);
		}
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException("Could not get the original target");
		}
		return text;
	}

	internal static void InternalCreateFaultMessage(Exception exception, Message originalMessage, out Message faultMessage)
	{
		FaultCode code = FaultCode.CreateReceiverFaultCode("ProjectServerFaultCode", "http://Microsoft.Office.Project.Server");
		FaultReason reason = new FaultReason(new FaultReasonText("Unhandled Communication Fault occurred", CultureInfo.InvariantCulture));
		MessageFault fault = MessageFault.CreateFault(code, reason, exception.Message);
		faultMessage = Message.CreateMessage(originalMessage.Version, fault, "urn:FaultAction");
	}

	internal static bool TryGetImpersonationContextInfo(string originalTargetUrl, OperationContext context, out ImpersonationHeader impersonationHeader)
	{
		impersonationHeader = null;
		if (TryGetHeaderValueFromContext(context, "PJAuth", out var headerValue))
		{
			if (PJSecurity.IsCallingUserTrustedForImpersonation(originalTargetUrl))
			{
				using (IPlatformContext context2 = ContextFactory.CreatePlatformContextAsSystemAccount(originalTargetUrl))
				{
					if (new Microsoft.Office.Project.Server.BusinessLayer.Security(context2).SecurityMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
					{
						ULS.SendTraceTag(2102242u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Impersonation is not supported  in SharePoint permission mode");
						throw new InvalidOperationException();
					}
					PSContextInfo pSContextInfo = PSContextInfo.DeserializeFromString(headerValue);
					impersonationHeader = new ImpersonationHeader(pSContextInfo.UserGuid);
					if (pSContextInfo.UserGuid == Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid)
					{
						ULS.SendTraceTag(2171043u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Impersonation of the Project Server system account is forbidden");
						throw new InvalidOperationException();
					}
					ULS.SendTraceTag(1835495735u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Impersonating resource {0}", impersonationHeader.UserUid);
					return true;
				}
			}
			ULS.SendTraceTag(1835495736u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Impersonation forbidden for identity {0}", PIIUtility.FormatForPIIScrub(context.ServiceSecurityContext.PrimaryIdentity.Name));
			throw new ProjectServerUnauthorizedAccessException();
		}
		return false;
	}

	internal static IPlatformContext GetPlatformContextFromIncomingMessageHeaders()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetPlatformContextFromIncomingMessageHeaders");
		try
		{
			MessageHeaders incomingMessageHeaders = OperationContext.Current.IncomingMessageHeaders;
			int num = incomingMessageHeaders.FindHeader("ContextInfoHeader", "http://Microsoft.Office.Project.Server");
			if (num == -1)
			{
				throw new InvalidOperationException("The required ContextInfo header was not found on the incoming message");
			}
			ContextInfoHeader contextInfoHeader = ContextInfoHeader.DeserializeFromString(incomingMessageHeaders.GetHeader<string>(num));
			int num2 = incomingMessageHeaders.FindHeader("ImpersonationHeader", "http://Microsoft.Office.Project.Server");
			ImpersonationHeader impersonationHeader = null;
			if (num2 != -1)
			{
				impersonationHeader = ImpersonationHeader.DeserializeFromString(incomingMessageHeaders.GetHeader<string>(num2));
			}
			IPlatformContext context = null;
			try
			{
				if (impersonationHeader != null)
				{
					context = ContextFactory.CreatePlatformContextForImpersonation(contextInfoHeader, impersonationHeader);
				}
				else
				{
					context = ContextFactory.CreatePlatformContextForCurrentIdentity(contextInfoHeader);
				}
				if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
				{
					context.Error.SendTraceTag(8262166u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "PlatformContext extracted successfully from the corresponding message header. UserUID='{0}'", context.ResId);
				}
				else
				{
					context.Error.SendTraceTag(35997058u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "PlatformContext extracted successfully from the corresponding message header. UserUID='{0}', UserAccount='{1}'", context.ResId, context.UserName);
				}
				OperationContext.Current.OperationCompleted += delegate
				{
					context.Dispose();
				};
				return context;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8262167u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Exception when trying to extract PlatformContext from the corresponding message header: {0}", ex.ToString());
				if (context != null)
				{
					context.Dispose();
					context = null;
				}
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
