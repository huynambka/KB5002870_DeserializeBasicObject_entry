using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SignaturePage : Page, IHttpHandler
{
	public override void ProcessRequest(HttpContext context)
	{
		using (new GlobalStorageSingleContext())
		{
			if (context == null || context.Request == null || context.Response == null || context.Response.Output == null)
			{
				return;
			}
			GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
			FormServer.InitializeStaticObjects(initalizeUls: true);
			ULS.SendTraceTag(1831875703u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Request: Posting back to the Signatures Page.");
			string text = null;
			try
			{
				using StreamReader streamReader = new StreamReader(context.Request.InputStream);
				if (streamReader == null)
				{
					return;
				}
				string xml = streamReader.ReadToEnd();
				SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
				safeXmlDocument.PreserveWhitespace = true;
				EventLogStart eventLogStart = null;
				try
				{
					safeXmlDocument.SafeLoadXml(xml);
					SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
					Document document = null;
					XmlNode xmlNode = safeXmlDocument.SelectSingleNode("/*/EventLog");
					if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerText))
					{
						eventLogStart = EventLogStart.ParseStartEventLogEntry(xmlNode.InnerText + " ");
						text = eventLogStart.EditingId;
						Solution solutionById = SolutionCache.GetSolutionById(val, eventLogStart.SolutionId);
						if (solutionById != null)
						{
							document = Document.LoadFromSession(context, val, eventLogStart, solutionById);
						}
						if (document != null)
						{
							ExecuteSignatureStep(context, document, safeXmlDocument);
						}
					}
				}
				catch (XmlException ex)
				{
					ULS.ShipAssertTag(1831875705u, ULSCat.msoulscat_formservices_runtime, false, "Client sent invalid Xml: {0}\n{1}", ex.Message, ex.StackTrace);
				}
				catch (InfoPathLocalizedException)
				{
					ULS.SendTraceTag(1831875706u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Signature page failed to render due to expired or invalid canary");
					byte errorCode = 5;
					text = Document.GetCurrentEditingSessionId();
					if (string.IsNullOrEmpty(text) || (eventLogStart != null && DocumentSessionStateManager.IsAbandoned(context, eventLogStart)))
					{
						errorCode = 7;
					}
					RenderData(context, null, null, errorCode, null);
				}
				catch (InfoPathQuiescedException)
				{
					ULS.SendTraceTag(1831875888u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Signature page failed to render because the form was quiesced");
					RenderData(context, null, null, 5, null);
				}
			}
			finally
			{
				GlobalStorage.RemoveAll();
			}
		}
	}

	private static void ExecuteSignatureStep(HttpContext context, Document document, XmlDocument clientSignatureInfo)
	{
		byte errorCode = 2;
		byte[] array = null;
		Signature signature = null;
		bool cancelSign = false;
		try
		{
			signature = SignedDataDefinitions.CreateSignature(document, clientSignatureInfo, out cancelSign);
			if (cancelSign)
			{
				signature.CancelPreSign();
				document.SignatureInProgress = false;
			}
			else if (signature.SignatureValueAvailable)
			{
				signature.PostSign();
				document.Solution.SignatureDefinitions.ProcessDocumentSignatures(document, firstLoad: false);
				if (!document.SignatureInProgress)
				{
					errorCode = 1;
				}
			}
			else
			{
				array = signature.PreSign();
				if (array.Length > 1)
				{
					errorCode = 1;
				}
				document.SignatureInProgress = true;
			}
			RenderData(context, document, signature, errorCode, array);
		}
		catch (SignatureException)
		{
			ULS.ShipAssertTag(1831875889u, ULSCat.msoulscat_formservices_runtime, false, "Signature node is signed");
			errorCode = 3;
			RenderData(context, document, signature, errorCode, array);
		}
		catch (SessionClosedException)
		{
			errorCode = 4;
			ULS.SendTraceTag(1831875890u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Session state has been closed");
			RenderData(context, document, signature, errorCode, array);
		}
	}

	private static void RenderData(HttpContext context, Document document, Signature signature, byte errorCode, byte[] clientData)
	{
		using (new GlobalStorageSingleContext())
		{
			byte[] inArray = new byte[1] { errorCode };
			string value = string.Empty;
			context.Response.Clear();
			if (document != null && errorCode != 4)
			{
				value = document.PersistState(context, sessionStateTransitionPermitted: false);
			}
			if (signature != null && signature.SignatureValueAvailable && document != null && document.SignatureInProgress)
			{
				SignedDataDefinition dataDefinition = signature.DataDefinition;
				if (dataDefinition != null && document.Solution.SignatureDefinitions.ContainsKey(dataDefinition.Name))
				{
					bool flag = document.Signatures.RemoveLastSignature(dataDefinition.Name);
					document.SignatureInProgress = !flag;
				}
				return;
			}
			context.Response.Output.Write(Convert.ToBase64String(inArray));
			context.Response.Output.Write("\n");
			if (clientData != null)
			{
				context.Response.Output.Write(Convert.ToBase64String(clientData));
			}
			context.Response.Output.Write("\n");
			context.Response.Output.Write(value);
			document?.ShutdownGlobalState();
		}
	}
}
