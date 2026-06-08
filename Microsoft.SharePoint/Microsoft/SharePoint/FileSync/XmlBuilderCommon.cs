using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Xml;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200342A RID: 13354
	internal class XmlBuilderCommon
	{
		// Token: 0x0601F284 RID: 127620 RVA: 0x00AB6C4C File Offset: 0x00AB4E4C
		public static void AddDocumentStreamsElement(XmlDocument xmlDoc, XmlElement docElem, SyncRecordBase item, bool emitIrm)
		{
			IEnumerable<DocumentStream> documentStreams = item.DocumentStreams;
			XmlElement xmlElement = SyncUtils.AddChildElement(xmlDoc, docElem, "DocumentStreams", null, true);
			foreach (DocumentStream documentStream in documentStreams)
			{
				XmlElement xmlElement2 = SyncUtils.AddChildElement(xmlDoc, xmlElement, "DocumentStream", "<DocumentStreamName>Binary</DocumentStreamName><MimeType></MimeType><DataSize></DataSize><PreAuthURL></PreAuthURL>", true);
				bool flag = true;
				if (item is SyncChange)
				{
					flag = false;
				}
				XmlBuilderCommon.SetDocumentStreamProperties(item, documentStream, xmlElement2, flag, emitIrm);
			}
		}

		// Token: 0x0601F285 RID: 127621 RVA: 0x00AB6CD4 File Offset: 0x00AB4ED4
		public static void SetDocumentStreamProperties(SyncRecordBase item, DocumentStream docStream, XmlElement docStreamElem, bool preAuthUrlRequired, bool emitIrm)
		{
			string text = null;
			if (docStream.Size >= 0L)
			{
				text = SyncUtils.ToString(docStream.Size, "D");
			}
			string text2 = HttpUtility.UrlPathEncode(docStream.PreAuthURL);
			if (string.IsNullOrEmpty(docStream.PreAuthURL))
			{
				if (preAuthUrlRequired)
				{
					ULS.SendTraceTag(5837661U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "DocumentStream does not have PreAuthURL!");
					throw new ClientSyncInternalServerErrorException(3024, "DocumentStream does not have PreAuthURL");
				}
			}
			else
			{
				SyncUtils.SetElementValue(docStreamElem, "PreAuthURL", text2, true);
			}
			SyncUtils.SetElementValue(docStreamElem, "DocumentStreamName", docStream.Name, true);
			SyncUtils.SetElementValue(docStreamElem, "MimeType", docStream.MimeType, true);
			SyncUtils.SetElementValue(docStreamElem, "DataSize", text, true);
			if (!item.IsDirty)
			{
				XmlBuilderCommon.AddHashElement(docStream.XorHash, docStreamElem, "XORHash");
			}
			XmlBuilderCommon.AddHashElement(docStream.WriteValidationToken, docStreamElem, "WriteValidationToken");
			if (emitIrm && docStream.Decrypted)
			{
				SyncUtils.AddChildElement(docStreamElem.OwnerDocument, docStreamElem, "Decrypted", "True", true);
			}
		}

		// Token: 0x0601F286 RID: 127622 RVA: 0x00AB6DCC File Offset: 0x00AB4FCC
		private static void AddHashElement(byte[] hashBytes, XmlElement docStreamElem, string elemName)
		{
			string text = null;
			if (hashBytes != null && hashBytes.Length > 0)
			{
				text = Convert.ToBase64String(hashBytes);
			}
			SyncUtils.AddChildElement(docStreamElem.OwnerDocument, docStreamElem, elemName, text, true);
		}

		// Token: 0x0601F287 RID: 127623 RVA: 0x00AB6DFC File Offset: 0x00AB4FFC
		internal static void AddCobaltVersionTokenElement(XmlElement parentElem, VersionToken versionToken)
		{
			if (versionToken == null)
			{
				return;
			}
			XmlElement xmlElement = XmlBuilderCommon.EnsureCobaltElement(parentElem);
			Atom atom = versionToken.Serialize();
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom, default(PositiveInt), 4096);
			byte[] array = cobaltBinaryReader.ReadBytes((int)atom.Length);
			string text = Convert.ToBase64String(array);
			SyncUtils.AddChildElement(parentElem.OwnerDocument, xmlElement, "VersionToken", text, true);
		}

		// Token: 0x0601F288 RID: 127624 RVA: 0x00AB6E64 File Offset: 0x00AB5064
		internal static void AddCobaltHashElement(XmlElement parentElem, byte[] hashBytes)
		{
			if (hashBytes == null)
			{
				return;
			}
			XmlElement xmlElement = XmlBuilderCommon.EnsureCobaltElement(parentElem);
			string text = Convert.ToBase64String(hashBytes);
			SyncUtils.AddChildElement(parentElem.OwnerDocument, xmlElement, "Hash", text, true);
		}

		// Token: 0x0601F289 RID: 127625 RVA: 0x00AB6E98 File Offset: 0x00AB5098
		internal static XmlElement EnsureCobaltElement(XmlElement parentElem)
		{
			XmlElement xmlElement = (XmlElement)parentElem.SelectSingleNode("fsshttpstate.xschema.storage.live.com");
			if (xmlElement == null)
			{
				xmlElement = SyncUtils.InsertChildAfter(parentElem.OwnerDocument, parentElem, "ParentResourceID", "fsshttpstate.xschema.storage.live.com", null, true);
			}
			return xmlElement;
		}

		// Token: 0x0601F28A RID: 127626 RVA: 0x00AB6ED4 File Offset: 0x00AB50D4
		internal static void SetPermissionsElement(SyncRecordCollection queryResults, XmlElement elem, SyncRecordBase record)
		{
			string text = ((!queryResults.EmitPermissions || record.Permissions == Permissions.None || record.IsDeleted) ? string.Empty : record.Permissions.ToString());
			SyncUtils.SetElementValue(elem, "Permissions", text, record.IsDeleted || !queryResults.EmitPermissions);
		}

		// Token: 0x0601F28B RID: 127627 RVA: 0x00AB6F34 File Offset: 0x00AB5134
		internal static void SetCheckedOutStateElements(SyncRecordCollection queryResults, XmlElement elem, SyncRecordBase record)
		{
			SyncUtils.SetElementValue(elem, "CheckedOutState", (record.CheckedOutFileInfo == null || record.CheckedOutFileInfo.CheckedOutState == CheckedOutState.None || !queryResults.EmitPermissions) ? string.Empty : record.CheckedOutFileInfo.CheckedOutState.ToString(), true);
			SyncUtils.SetElementValue(elem, "CheckedOutByUser", (record.CheckedOutFileInfo == null || record.CheckedOutFileInfo.CheckedOutState == CheckedOutState.None || !queryResults.EmitPermissions) ? string.Empty : record.CheckedOutFileInfo.CheckedOutByUser, true);
		}

		// Token: 0x0601F28C RID: 127628 RVA: 0x00AB6FC4 File Offset: 0x00AB51C4
		internal static void SetDocumentIrmState(XmlDocument xmlDoc, SyncRecordCollection queryResults, XmlElement elem, SyncRecordBase record)
		{
			string text = ((!queryResults.EmitIrm || record.IrmState == null || !record.IrmState.Enabled || record.IsDeleted) ? string.Empty : record.IrmState.Enabled.ToString());
			SyncUtils.SetElementValue(elem, "IrmEnabled", text, true);
			string text2 = ((!queryResults.EmitIrm || record.IrmState == null || !record.IrmState.Enabled || record.IrmState.DocumentAccessExpireDays == 0 || record.IsDeleted) ? string.Empty : record.IrmState.DocumentAccessExpireDays.ToString(CultureInfo.InvariantCulture));
			SyncUtils.SetElementValue(elem, "IrmDocumentAccessExpireDays", text2, true);
			if (record.IrmState != null && !SPInformationRightsManagementSettingsCommon.DisableIrmPolicySettingsState)
			{
				SyncUtils.AddChildElement(xmlDoc, elem, "IrmPolicyState", record.IrmState.PolicyState.ToString(CultureInfo.InvariantCulture), true);
			}
		}

		// Token: 0x0601F28D RID: 127629 RVA: 0x00AB70B4 File Offset: 0x00AB52B4
		internal static void AddDocumentVirusStatus(XmlDocument xmlDoc, XmlElement parentElem, string afterChildElemName, SyncRecordBase record)
		{
			SPVirusCheckStatus? virusStatus = record.VirusStatus;
			if (virusStatus != null && virusStatus.Value != SPVirusCheckStatus.Clean)
			{
				string text = ((int)virusStatus.Value).ToString(CultureInfo.InvariantCulture);
				XmlNode xmlNode = parentElem.SelectSingleNode("VirusStatus");
				if (xmlNode == null)
				{
					xmlNode = SyncUtils.InsertChildAfter(xmlDoc, parentElem, afterChildElemName, "VirusStatus", null, true);
				}
				xmlNode.InnerText = text;
			}
		}

		// Token: 0x0601F28E RID: 127630 RVA: 0x00AB7118 File Offset: 0x00AB5318
		public static void AddPerformanceTraceElement(XmlElement parentElement, PerformanceTrace performanceTrace)
		{
			if (performanceTrace == null)
			{
				return;
			}
			XmlElement xmlElement = XmlBuilderCommon.EnsureCobaltElement(parentElement);
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(null);
			performanceTrace.Serialize(binarySerializationWriter, 1, 0);
			Atom atom = binarySerializationWriter.FinishAndGetAtom();
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom, default(PositiveInt), 4096);
			byte[] array = cobaltBinaryReader.ReadBytes((int)atom.Length);
			SyncUtils.AddChildElement(parentElement.OwnerDocument, xmlElement, "PerformanceTrace", Convert.ToBase64String(array), true);
		}

		// Token: 0x0601F28F RID: 127631 RVA: 0x00AB7188 File Offset: 0x00AB5388
		internal static void AddJumpLinkElement(XmlElement parentElem, SpecialFolderType type)
		{
			XmlElement xmlElement = SyncUtils.AddChildElement(parentElem.OwnerDocument, parentElem, "jumplink.xschema.storage.live.com", null, false);
			SyncUtils.AddChildElement(parentElem.OwnerDocument, xmlElement, "Name", type.ToString(), false);
		}

		// Token: 0x04019A27 RID: 104999
		private const string DocumentStreamXmlTemplate = "<DocumentStreamName>Binary</DocumentStreamName><MimeType></MimeType><DataSize></DataSize><PreAuthURL></PreAuthURL>";
	}
}
