using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPWOPIElementProvider
{
	private const string ECBLocation = "EditControlBlock";

	private const string ECBSequence = "255";

	private const string CoreResourceFile = "core";

	private static Dictionary<SPWOPIAction, string> WOPIecbTitle = new Dictionary<SPWOPIAction, string>();

	private static Dictionary<SPWOPIAction, string> WOPIecbDescription = new Dictionary<SPWOPIAction, string>();

	private static Dictionary<SPWOPIAction, string> WOPIecbRights = new Dictionary<SPWOPIAction, string>();

	private static bool initialized = false;

	private static object initializationLock = new object();

	private static readonly Guid KillSwitchSupressECBEditActionForVSDX = new Guid("0B0D38F4-47E0-406D-9B54-16944FF13AA2");

	private static void EnsureInitialized()
	{
		if (initialized)
		{
			return;
		}
		lock (initializationLock)
		{
			if (!initialized)
			{
				WOPIecbTitle[SPWOPIAction.View] = "$Resources:core,ViewEcbMenuItemTitle;";
				WOPIecbDescription[SPWOPIAction.View] = "$Resources:core,ViewEcbMenuItemDescription;";
				WOPIecbRights[SPWOPIAction.View] = "ViewListItems";
				WOPIecbTitle[SPWOPIAction.Edit] = "$Resources:core,EditEcbMenuItemTitle;";
				WOPIecbDescription[SPWOPIAction.Edit] = "$Resources:core,EditEcbMenuItemDescription;";
				WOPIecbRights[SPWOPIAction.Edit] = "EditListItems, OpenItems";
				initialized = true;
			}
		}
	}

	private static string SerializeDataToCustomActionXml(SPWeb web, SPList list, List<ActionEntry> actions, WopiZone wopiZone)
	{
		string text = null;
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = Encoding.Unicode;
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(XmlWriter.Create(stringBuilder, xmlWriterSettings), null))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				foreach (ActionEntry action in actions)
				{
					if (action.Zone == wopiZone)
					{
						WriteActionEntryToCustomActionXml(scopedXmlWriter.Value, web, list, action);
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static void WriteActionEntryToCustomActionXml(XmlWriter writer, SPWeb web, SPList list, ActionEntry actionEntry)
	{
		if (actionEntry == null)
		{
			ULS.SendTraceTag(2429645u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "WriteActionEntryToCustomActionXml: actionentry is null");
			return;
		}
		ULS.SendTraceTag(2429646u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Begin generating ECB for doctype (extension '{0}' progid '{1}') and action {2}", actionEntry.Extension, actionEntry.ProgId, actionEntry.Action);
		if (!SPWOPIHost.TryGetSPWopiAction(actionEntry.Action, out var spWOPIAction) || (WopiAction.Edit == actionEntry.Action && ((list != null && list.IrmEnabled) || !web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit") || (!SPKillSwitch.IsActivated(KillSwitchSupressECBEditActionForVSDX, "09/20/2017", "KillSwitchSupressECBEditActionForVSDX") && actionEntry.FixedExtension.Equals("vsdx", StringComparison.OrdinalIgnoreCase)))) || SPWOPIHost.IsWacDisabledDueToIrm(list) || !SPWOPIHost.IsWOPIEnabled(actionEntry.FixedExtension, actionEntry.ProgId, spWOPIAction))
		{
			return;
		}
		string text = (string.IsNullOrEmpty(actionEntry.FixedExtension) ? actionEntry.ProgId : actionEntry.FixedExtension) + "_" + WopiOM.ReverseActionMap[actionEntry.Action];
		string value = "255";
		if (WOPIecbDescription.TryGetValue(spWOPIAction, out var value2) && WOPIecbTitle.TryGetValue(spWOPIAction, out var value3) && WOPIecbRights.TryGetValue(spWOPIAction, out var value4))
		{
			string frameUrlForECB = SPWOPIHost.GetFrameUrlForECB(actionEntry.FixedExtension, actionEntry.ProgId, spWOPIAction);
			if (!string.IsNullOrEmpty(frameUrlForECB))
			{
				writer.WriteStartElement("CustomAction");
				writer.WriteAttributeString("Id", text + "_EcbMenuId");
				int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
				writer.WriteAttributeString("Description", SPUtility.GetLocalizedString(value2, "core", (uint)lCID));
				writer.WriteAttributeString("Title", SPUtility.GetLocalizedString(value3, "core", (uint)lCID));
				writer.WriteAttributeString("Location", "EditControlBlock");
				writer.WriteAttributeString("RegistrationId", string.IsNullOrEmpty(actionEntry.FixedExtension) ? actionEntry.ProgId : actionEntry.FixedExtension);
				writer.WriteAttributeString("RegistrationType", string.IsNullOrEmpty(actionEntry.FixedExtension) ? "ProgId" : "FileType");
				writer.WriteAttributeString("Rights", value4);
				writer.WriteAttributeString("Sequence", value);
				writer.WriteStartElement("UrlAction");
				writer.WriteAttributeString("Url", frameUrlForECB);
				writer.WriteEndElement();
				writer.WriteEndElement();
				ULS.SendTraceTag(2429647u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Generating ECB completed");
			}
		}
	}

	private static string GetECBXmlDocumentKey(WopiZone wopiZone, SPWeb web, SPList list)
	{
		return string.Format(CultureInfo.InvariantCulture, "WopiApplication_ECB_XmlDocument|{0}|{1}|{2}|{3}|{4}|{5}|{6}", WopiOM.ReverseZoneMap[wopiZone], SPFileUrlRedirectManager.Local.Version, SPFileUrlRedirectManager.Local.WOPISuppressionSignature, Thread.CurrentThread.CurrentUICulture.LCID, list.IrmEnabled, SPWOPIHost.IsWacDisabledDueToIrm(list), web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit"));
	}

	internal static bool CreateCustomActionElements(SPWeb web, SPList list, ref List<SPCustomActionElement> customActionElements)
	{
		XmlDocument xmlDocumentRetrieved = null;
		SPCustomActionElement sPCustomActionElement = null;
		if (!SPWOPIHost.IsWOPIEnabled(web))
		{
			return false;
		}
		EnsureInitialized();
		List<ActionEntry> discoveryActionEntries = SPWOPIHost.DiscoveryActionEntries;
		WopiZone wOPIZone = SPWOPIHost.GetWOPIZone();
		if (discoveryActionEntries == null || discoveryActionEntries.Count == 0)
		{
			ULS.SendTraceTag(2429648u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Skip generating ECB for WOPI because of no discovery data.");
			return false;
		}
		if (wOPIZone == WopiZone.Invalid)
		{
			ULS.SendTraceTag(2429649u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Skip generating ECB for WOPI because wopi zone is invalid.");
			return false;
		}
		string empty = string.Empty;
		if (web != null && list != null)
		{
			empty = GetECBXmlDocumentKey(wOPIZone, web, list);
			SPXmlDocCache.TryGetValue(empty, out xmlDocumentRetrieved);
			if (xmlDocumentRetrieved == null)
			{
				ULS.SendTraceTag(1848456u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "ECB XML document " + empty + " is not found in cache. Create a new one. This should be called only if WOPI discovery related stuffs have changed.");
				int num = 0;
				xmlDocumentRetrieved = new XmlDocument();
				string text = SerializeDataToCustomActionXml(web, list, discoveryActionEntries, wOPIZone);
				num = text.Length;
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocumentRetrieved.Load(xmlTextReader);
				}
				num = (num + empty.Length) * 2;
				SPXmlDocCache.Add(empty, xmlDocumentRetrieved, overwriteIfExists: true, doesExpire: true, num);
			}
			else
			{
				ULS.SendTraceTag(2429650u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Got ECB XML document from cache using key " + empty);
			}
			if (xmlDocumentRetrieved.DocumentElement.ChildNodes.Count > 0)
			{
				customActionElements = new List<SPCustomActionElement>();
				for (int i = 0; i < xmlDocumentRetrieved.DocumentElement.ChildNodes.Count; i++)
				{
					sPCustomActionElement = new SPCustomActionElement();
					sPCustomActionElement.XmlDefinition = xmlDocumentRetrieved.DocumentElement.ChildNodes[i];
					customActionElements.Add(sPCustomActionElement);
				}
			}
			return true;
		}
		ULS.SendTraceTag(6640991u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "ECB XML document for the current web and list is null because either web or list or both are null");
		return false;
	}
}
