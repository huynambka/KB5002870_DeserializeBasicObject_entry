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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A83 RID: 2691
	internal static class SPWOPIElementProvider
	{
		// Token: 0x060072E0 RID: 29408 RVA: 0x0034DF14 File Offset: 0x0034C114
		private static void EnsureInitialized()
		{
			if (SPWOPIElementProvider.initialized)
			{
				return;
			}
			lock (SPWOPIElementProvider.initializationLock)
			{
				if (!SPWOPIElementProvider.initialized)
				{
					SPWOPIElementProvider.WOPIecbTitle[SPWOPIAction.View] = "$Resources:core,ViewEcbMenuItemTitle;";
					SPWOPIElementProvider.WOPIecbDescription[SPWOPIAction.View] = "$Resources:core,ViewEcbMenuItemDescription;";
					SPWOPIElementProvider.WOPIecbRights[SPWOPIAction.View] = "ViewListItems";
					SPWOPIElementProvider.WOPIecbTitle[SPWOPIAction.Edit] = "$Resources:core,EditEcbMenuItemTitle;";
					SPWOPIElementProvider.WOPIecbDescription[SPWOPIAction.Edit] = "$Resources:core,EditEcbMenuItemDescription;";
					SPWOPIElementProvider.WOPIecbRights[SPWOPIAction.Edit] = "EditListItems, OpenItems";
					SPWOPIElementProvider.initialized = true;
				}
			}
		}

		// Token: 0x060072E1 RID: 29409 RVA: 0x0034DFC4 File Offset: 0x0034C1C4
		private static string SerializeDataToCustomActionXml(SPWeb web, SPList list, List<ActionEntry> actions, WopiZone wopiZone)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				Encoding = Encoding.Unicode
			}), null))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					foreach (ActionEntry actionEntry in actions)
					{
						if (actionEntry.Zone == wopiZone)
						{
							SPWOPIElementProvider.WriteActionEntryToCustomActionXml(scopedXmlWriter.Value, web, list, actionEntry);
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060072E2 RID: 29410 RVA: 0x0034E0A4 File Offset: 0x0034C2A4
		private static void WriteActionEntryToCustomActionXml(XmlWriter writer, SPWeb web, SPList list, ActionEntry actionEntry)
		{
			if (actionEntry == null)
			{
				ULS.SendTraceTag(2429645U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "WriteActionEntryToCustomActionXml: actionentry is null");
				return;
			}
			ULS.SendTraceTag(2429646U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Begin generating ECB for doctype (extension '{0}' progid '{1}') and action {2}", new object[] { actionEntry.Extension, actionEntry.ProgId, actionEntry.Action });
			SPWOPIAction spwopiaction;
			if (!SPWOPIHost.TryGetSPWopiAction(actionEntry.Action, out spwopiaction))
			{
				return;
			}
			if (WopiAction.Edit == actionEntry.Action)
			{
				if (list != null && list.IrmEnabled)
				{
					return;
				}
				if (!web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit"))
				{
					return;
				}
				if (!SPKillSwitch.IsActivated(SPWOPIElementProvider.KillSwitchSupressECBEditActionForVSDX, "09/20/2017", "KillSwitchSupressECBEditActionForVSDX") && actionEntry.FixedExtension.Equals("vsdx", StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			if (SPWOPIHost.IsWacDisabledDueToIrm(list))
			{
				return;
			}
			if (!SPWOPIHost.IsWOPIEnabled(actionEntry.FixedExtension, actionEntry.ProgId, spwopiaction, false))
			{
				return;
			}
			string text = (string.IsNullOrEmpty(actionEntry.FixedExtension) ? actionEntry.ProgId : actionEntry.FixedExtension) + "_" + WopiOM.ReverseActionMap[actionEntry.Action];
			string text2 = "255";
			string text3;
			string text4;
			string text5;
			if (!SPWOPIElementProvider.WOPIecbDescription.TryGetValue(spwopiaction, out text3) || !SPWOPIElementProvider.WOPIecbTitle.TryGetValue(spwopiaction, out text4) || !SPWOPIElementProvider.WOPIecbRights.TryGetValue(spwopiaction, out text5))
			{
				return;
			}
			string frameUrlForECB = SPWOPIHost.GetFrameUrlForECB(actionEntry.FixedExtension, actionEntry.ProgId, spwopiaction);
			if (string.IsNullOrEmpty(frameUrlForECB))
			{
				return;
			}
			writer.WriteStartElement("CustomAction");
			writer.WriteAttributeString("Id", text + "_EcbMenuId");
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			writer.WriteAttributeString("Description", SPUtility.GetLocalizedString(text3, "core", (uint)lcid));
			writer.WriteAttributeString("Title", SPUtility.GetLocalizedString(text4, "core", (uint)lcid));
			writer.WriteAttributeString("Location", "EditControlBlock");
			writer.WriteAttributeString("RegistrationId", string.IsNullOrEmpty(actionEntry.FixedExtension) ? actionEntry.ProgId : actionEntry.FixedExtension);
			writer.WriteAttributeString("RegistrationType", string.IsNullOrEmpty(actionEntry.FixedExtension) ? "ProgId" : "FileType");
			writer.WriteAttributeString("Rights", text5);
			writer.WriteAttributeString("Sequence", text2);
			writer.WriteStartElement("UrlAction");
			writer.WriteAttributeString("Url", frameUrlForECB);
			writer.WriteEndElement();
			writer.WriteEndElement();
			ULS.SendTraceTag(2429647U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Generating ECB completed");
		}

		// Token: 0x060072E3 RID: 29411 RVA: 0x0034E330 File Offset: 0x0034C530
		private static string GetECBXmlDocumentKey(WopiZone wopiZone, SPWeb web, SPList list)
		{
			return string.Format(CultureInfo.InvariantCulture, "WopiApplication_ECB_XmlDocument|{0}|{1}|{2}|{3}|{4}|{5}|{6}", new object[]
			{
				WopiOM.ReverseZoneMap[wopiZone],
				SPFileUrlRedirectManager.Local.Version,
				SPFileUrlRedirectManager.Local.WOPISuppressionSignature,
				Thread.CurrentThread.CurrentUICulture.LCID,
				list.IrmEnabled,
				SPWOPIHost.IsWacDisabledDueToIrm(list),
				web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit")
			});
		}

		// Token: 0x060072E4 RID: 29412 RVA: 0x0034E3D4 File Offset: 0x0034C5D4
		internal static bool CreateCustomActionElements(SPWeb web, SPList list, ref List<SPCustomActionElement> customActionElements)
		{
			XmlDocument xmlDocument = null;
			if (!SPWOPIHost.IsWOPIEnabled(web))
			{
				return false;
			}
			SPWOPIElementProvider.EnsureInitialized();
			List<ActionEntry> discoveryActionEntries = SPWOPIHost.DiscoveryActionEntries;
			WopiZone wopizone = SPWOPIHost.GetWOPIZone();
			if (discoveryActionEntries == null || discoveryActionEntries.Count == 0)
			{
				ULS.SendTraceTag(2429648U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Skip generating ECB for WOPI because of no discovery data.");
				return false;
			}
			if (wopizone == WopiZone.Invalid)
			{
				ULS.SendTraceTag(2429649U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Skip generating ECB for WOPI because wopi zone is invalid.");
				return false;
			}
			string text = string.Empty;
			if (web != null && list != null)
			{
				text = SPWOPIElementProvider.GetECBXmlDocumentKey(wopizone, web, list);
				SPXmlDocCache.TryGetValue(text, out xmlDocument);
				if (xmlDocument == null)
				{
					ULS.SendTraceTag(1848456U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "ECB XML document " + text + " is not found in cache. Create a new one. This should be called only if WOPI discovery related stuffs have changed.");
					int num = 0;
					xmlDocument = new XmlDocument();
					string text2 = SPWOPIElementProvider.SerializeDataToCustomActionXml(web, list, discoveryActionEntries, wopizone);
					num = text2.Length;
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					num = (num + text.Length) * 2;
					SPXmlDocCache.Add(text, xmlDocument, true, true, num);
				}
				else
				{
					ULS.SendTraceTag(2429650U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Got ECB XML document from cache using key " + text);
				}
				if (xmlDocument.DocumentElement.ChildNodes.Count > 0)
				{
					customActionElements = new List<SPCustomActionElement>();
					for (int i = 0; i < xmlDocument.DocumentElement.ChildNodes.Count; i++)
					{
						SPCustomActionElement spcustomActionElement = new SPCustomActionElement();
						spcustomActionElement.XmlDefinition = xmlDocument.DocumentElement.ChildNodes[i];
						customActionElements.Add(spcustomActionElement);
					}
				}
				return true;
			}
			ULS.SendTraceTag(6640991U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "ECB XML document for the current web and list is null because either web or list or both are null");
			return false;
		}

		// Token: 0x04004298 RID: 17048
		private const string ECBLocation = "EditControlBlock";

		// Token: 0x04004299 RID: 17049
		private const string ECBSequence = "255";

		// Token: 0x0400429A RID: 17050
		private const string CoreResourceFile = "core";

		// Token: 0x0400429B RID: 17051
		private static Dictionary<SPWOPIAction, string> WOPIecbTitle = new Dictionary<SPWOPIAction, string>();

		// Token: 0x0400429C RID: 17052
		private static Dictionary<SPWOPIAction, string> WOPIecbDescription = new Dictionary<SPWOPIAction, string>();

		// Token: 0x0400429D RID: 17053
		private static Dictionary<SPWOPIAction, string> WOPIecbRights = new Dictionary<SPWOPIAction, string>();

		// Token: 0x0400429E RID: 17054
		private static bool initialized = false;

		// Token: 0x0400429F RID: 17055
		private static object initializationLock = new object();

		// Token: 0x040042A0 RID: 17056
		private static readonly Guid KillSwitchSupressECBEditActionForVSDX = new Guid("0B0D38F4-47E0-406D-9B54-16944FF13AA2");
	}
}
