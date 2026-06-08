using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web;
using System.Xml;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Router;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

internal static class WcfPsiRequestRouterImplementation
{
	private class MessageDetails
	{
		public UniqueId UniqueId { get; set; }

		public MessageVersion MessageVersion { get; set; }

		public bool IsAmsxRoutedCall { get; set; }
	}

	private class MethodDetails
	{
		public string Endpoint { get; set; }

		public string WebMethod { get; set; }

		public string FullMethod => Endpoint + "." + WebMethod;
	}

	private static MessageDetails ExtractOriginalRequestDetails(Message arrivingMessage)
	{
		MessageDetails messageDetails = new MessageDetails();
		messageDetails.UniqueId = arrivingMessage.Headers.MessageId;
		messageDetails.MessageVersion = arrivingMessage.Headers.MessageVersion;
		messageDetails.IsAmsxRoutedCall = IsAsmxRoutedCall(OperationContext.Current);
		return messageDetails;
	}

	private static MethodDetails GetMethodDetails(Message message)
	{
		string action = message.Headers.Action;
		if (!string.IsNullOrEmpty(action))
		{
			string components = new Uri(action).GetComponents(UriComponents.Path, UriFormat.SafeUnescaped);
			string[] array = components.Split('/');
			if (array.Length >= 2)
			{
				MethodDetails methodDetails = new MethodDetails();
				methodDetails.Endpoint = array[array.Length - 2];
				methodDetails.WebMethod = array[array.Length - 1];
				return methodDetails;
			}
		}
		throw new InvalidOperationException("Failed to extract WebMethod information from the ActionUri " + action);
	}

	public static Message ProcessMessage(Message request)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		try
		{
			MethodDetails methodDetails = GetMethodDetails(request);
			string originalTarget = WcfTrustedFacadeHelperMethods.GetOriginalTarget(HttpContext.Current, request);
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "WcfPsiRequestRouter.ProcessMessage {0}", new object[1] { methodDetails.FullMethod }));
			try
			{
				SPUserEngagement.WriteLog("PJO_PSI_" + methodDetails.Endpoint + "_" + methodDetails.WebMethod, (Dictionary<string, object>)null);
				using WCFContext wCFContext = WCFContext.GetContext(request.Headers, OperationContext.Current.ServiceSecurityContext, new Uri(originalTarget));
				if (Flighting.IsFlightEnabled(wCFContext, ExpFeatureId.ProjectServer_CanaryCheckForPSI))
				{
					ValidateCanaryToken();
				}
				MessageDetails originalRequestDetails = ExtractOriginalRequestDetails(request);
				Message message = BuildForwardedRequest(request, wCFContext);
				Message response = InProcessServiceHost.ProcessMessage(message, wCFContext);
				return BuildForwardedResponse(response, originalRequestDetails);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception exception)
		{
			return InternalHandleException(exception, request);
		}
	}

	private static void ValidateCanaryToken()
	{
		if (HttpContext.Current.Request.HttpMethod == "POST")
		{
			SPUtility.ValidateFormDigest();
		}
	}

	private static Message BuildForwardedRequest(Message arrivingMessage, WCFContext wcfContext)
	{
		Message message = MessageUtilities.CopyMessageBodyContents(arrivingMessage, MessageVersion.Soap12WSAddressing10);
		message.Headers.Add(MessageHeader.CreateHeader("ContextInfoHeader", "http://Microsoft.Office.Project.Server", ContextInfoHeader.SerializeToString(new ContextInfoHeader(wcfContext.ContextInfo))));
		if (wcfContext.ImpersonationHeader != null)
		{
			message.Headers.Add(MessageHeader.CreateHeader("ImpersonationHeader", "http://Microsoft.Office.Project.Server", ImpersonationHeader.SerializeToString(wcfContext.ImpersonationHeader)));
		}
		return message;
	}

	private static Message BuildForwardedResponse(Message response, MessageDetails originalRequestDetails, params IDisposable[] disposableItems)
	{
		Message forwardedResponse = null;
		if (response.Version.Envelope != originalRequestDetails.MessageVersion.Envelope || response.IsFault)
		{
			forwardedResponse = MessageUtilities.CopyMessageBodyContents(response, originalRequestDetails.MessageVersion, originalRequestDetails.IsAmsxRoutedCall);
			forwardedResponse.Properties.Add("response", response);
		}
		else
		{
			forwardedResponse = response;
			forwardedResponse.Properties.Clear();
		}
		if (originalRequestDetails.UniqueId != null)
		{
			forwardedResponse.Headers.RelatesTo = originalRequestDetails.UniqueId;
		}
		disposableItems?.Apply(delegate(IDisposable item, int index)
		{
			forwardedResponse.Properties.Add("Disposable" + index, item);
		});
		return forwardedResponse;
	}

	private static Message InternalHandleException(Exception exception, Message message)
	{
		Message faultMessage = null;
		WcfTrustedFacadeHelperMethods.InternalCreateFaultMessage(exception, message, out faultMessage);
		if (exception is UnauthorizedAccessException || exception is UserUnlicensedException)
		{
			HttpResponseMessageProperty httpResponseMessageProperty = new HttpResponseMessageProperty();
			httpResponseMessageProperty.StatusCode = HttpStatusCode.Unauthorized;
			OperationContext current = OperationContext.Current;
			current.OutgoingMessageProperties.Add(HttpResponseMessageProperty.Name, httpResponseMessageProperty);
		}
		else
		{
			GeneralExceptionHandler.SendExceptionTag(380996u, ULSCat.msoulscat_PS_BackendCommunication, exception, "Unhandled exception in the WcfPsiRequestRouter.ProcessMessage: Action={0}", message.Headers.Action);
		}
		return faultMessage;
	}

	private static bool IsAsmxRoutedCall(OperationContext context)
	{
		if (!WcfTrustedFacadeHelperMethods.TryGetHeaderValueFromContext(context, "AsmxRoutedCall", out var headerValue))
		{
			return false;
		}
		if (!bool.TryParse(headerValue, out var result))
		{
			return false;
		}
		return result;
	}
}
