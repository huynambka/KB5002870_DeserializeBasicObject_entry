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

namespace Microsoft.SharePoint.FileSync;

internal class XmlBuilderCommon
{
	private const string DocumentStreamXmlTemplate = "<DocumentStreamName>Binary</DocumentStreamName><MimeType></MimeType><DataSize></DataSize><PreAuthURL></PreAuthURL>";

	public static void AddDocumentStreamsElement(XmlDocument xmlDoc, XmlElement docElem, SyncRecordBase item, bool emitIrm)
	{
		IEnumerable<DocumentStream> documentStreams = item.DocumentStreams;
		XmlElement parentElem = SyncUtils.AddChildElement(xmlDoc, docElem, "DocumentStreams");
		foreach (DocumentStream item2 in documentStreams)
		{
			XmlElement docStreamElem = SyncUtils.AddChildElement(xmlDoc, parentElem, "DocumentStream", "<DocumentStreamName>Binary</DocumentStreamName><MimeType></MimeType><DataSize></DataSize><PreAuthURL></PreAuthURL>");
			bool preAuthUrlRequired = true;
			if (item is SyncChange)
			{
				preAuthUrlRequired = false;
			}
			SetDocumentStreamProperties(item, item2, docStreamElem, preAuthUrlRequired, emitIrm);
		}
	}

	public static void SetDocumentStreamProperties(SyncRecordBase item, DocumentStream docStream, XmlElement docStreamElem, bool preAuthUrlRequired, bool emitIrm)
	{
		string childElemValue = null;
		if (docStream.Size >= 0)
		{
			childElemValue = SyncUtils.ToString(docStream.Size);
		}
		string childElemValue2 = HttpUtility.UrlPathEncode(docStream.PreAuthURL);
		if (string.IsNullOrEmpty(docStream.PreAuthURL))
		{
			if (preAuthUrlRequired)
			{
				ULS.SendTraceTag(5837661u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "DocumentStream does not have PreAuthURL!");
				throw new ClientSyncInternalServerErrorException(3024, "DocumentStream does not have PreAuthURL");
			}
		}
		else
		{
			SyncUtils.SetElementValue(docStreamElem, "PreAuthURL", childElemValue2);
		}
		SyncUtils.SetElementValue(docStreamElem, "DocumentStreamName", docStream.Name);
		SyncUtils.SetElementValue(docStreamElem, "MimeType", docStream.MimeType);
		SyncUtils.SetElementValue(docStreamElem, "DataSize", childElemValue);
		if (!item.IsDirty)
		{
			AddHashElement(docStream.XorHash, docStreamElem, "XORHash");
		}
		AddHashElement(docStream.WriteValidationToken, docStreamElem, "WriteValidationToken");
		if (emitIrm && docStream.Decrypted)
		{
			SyncUtils.AddChildElement(docStreamElem.OwnerDocument, docStreamElem, "Decrypted", "True");
		}
	}

	private static void AddHashElement(byte[] hashBytes, XmlElement docStreamElem, string elemName)
	{
		string childInnerData = null;
		if (hashBytes != null && hashBytes.Length > 0)
		{
			childInnerData = Convert.ToBase64String(hashBytes);
		}
		SyncUtils.AddChildElement(docStreamElem.OwnerDocument, docStreamElem, elemName, childInnerData);
	}

	internal static void AddCobaltVersionTokenElement(XmlElement parentElem, VersionToken versionToken)
	{
		if (!(versionToken == null))
		{
			XmlElement parentElem2 = EnsureCobaltElement(parentElem);
			Atom atom = versionToken.Serialize();
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
			byte[] inArray = cobaltBinaryReader.ReadBytes((int)atom.Length);
			string childInnerData = Convert.ToBase64String(inArray);
			SyncUtils.AddChildElement(parentElem.OwnerDocument, parentElem2, "VersionToken", childInnerData);
		}
	}

	internal static void AddCobaltHashElement(XmlElement parentElem, byte[] hashBytes)
	{
		if (hashBytes != null)
		{
			XmlElement parentElem2 = EnsureCobaltElement(parentElem);
			string childInnerData = Convert.ToBase64String(hashBytes);
			SyncUtils.AddChildElement(parentElem.OwnerDocument, parentElem2, "Hash", childInnerData);
		}
	}

	internal static XmlElement EnsureCobaltElement(XmlElement parentElem)
	{
		XmlElement xmlElement = (XmlElement)parentElem.SelectSingleNode("fsshttpstate.xschema.storage.live.com");
		if (xmlElement == null)
		{
			xmlElement = SyncUtils.InsertChildAfter(parentElem.OwnerDocument, parentElem, "ParentResourceID", "fsshttpstate.xschema.storage.live.com");
		}
		return xmlElement;
	}

	internal static void SetPermissionsElement(SyncRecordCollection queryResults, XmlElement elem, SyncRecordBase record)
	{
		string childElemValue = ((!queryResults.EmitPermissions || record.Permissions == Permissions.None || record.IsDeleted) ? string.Empty : record.Permissions.ToString());
		SyncUtils.SetElementValue(elem, "Permissions", childElemValue, record.IsDeleted || !queryResults.EmitPermissions);
	}

	internal static void SetCheckedOutStateElements(SyncRecordCollection queryResults, XmlElement elem, SyncRecordBase record)
	{
		SyncUtils.SetElementValue(elem, "CheckedOutState", (record.CheckedOutFileInfo == null || record.CheckedOutFileInfo.CheckedOutState == CheckedOutState.None || !queryResults.EmitPermissions) ? string.Empty : record.CheckedOutFileInfo.CheckedOutState.ToString());
		SyncUtils.SetElementValue(elem, "CheckedOutByUser", (record.CheckedOutFileInfo == null || record.CheckedOutFileInfo.CheckedOutState == CheckedOutState.None || !queryResults.EmitPermissions) ? string.Empty : record.CheckedOutFileInfo.CheckedOutByUser);
	}

	internal static void SetDocumentIrmState(XmlDocument xmlDoc, SyncRecordCollection queryResults, XmlElement elem, SyncRecordBase record)
	{
		string childElemValue = ((!queryResults.EmitIrm || record.IrmState == null || !record.IrmState.Enabled || record.IsDeleted) ? string.Empty : record.IrmState.Enabled.ToString());
		SyncUtils.SetElementValue(elem, "IrmEnabled", childElemValue);
		string childElemValue2 = ((!queryResults.EmitIrm || record.IrmState == null || !record.IrmState.Enabled || record.IrmState.DocumentAccessExpireDays == 0 || record.IsDeleted) ? string.Empty : record.IrmState.DocumentAccessExpireDays.ToString(CultureInfo.InvariantCulture));
		SyncUtils.SetElementValue(elem, "IrmDocumentAccessExpireDays", childElemValue2);
		if (record.IrmState != null && !SPInformationRightsManagementSettingsCommon.DisableIrmPolicySettingsState)
		{
			SyncUtils.AddChildElement(xmlDoc, elem, "IrmPolicyState", record.IrmState.PolicyState.ToString(CultureInfo.InvariantCulture));
		}
	}

	internal static void AddDocumentVirusStatus(XmlDocument xmlDoc, XmlElement parentElem, string afterChildElemName, SyncRecordBase record)
	{
		SPVirusCheckStatus? virusStatus = record.VirusStatus;
		if (virusStatus.HasValue && virusStatus.Value != SPVirusCheckStatus.Clean)
		{
			string innerText = ((int)virusStatus.Value).ToString(CultureInfo.InvariantCulture);
			XmlNode xmlNode = parentElem.SelectSingleNode("VirusStatus");
			if (xmlNode == null)
			{
				xmlNode = SyncUtils.InsertChildAfter(xmlDoc, parentElem, afterChildElemName, "VirusStatus");
			}
			xmlNode.InnerText = innerText;
		}
	}

	public static void AddPerformanceTraceElement(XmlElement parentElement, PerformanceTrace performanceTrace)
	{
		if (performanceTrace != null)
		{
			XmlElement parentElem = EnsureCobaltElement(parentElement);
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
			performanceTrace.Serialize(binarySerializationWriter, 1);
			Atom atom = binarySerializationWriter.FinishAndGetAtom();
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
			byte[] inArray = cobaltBinaryReader.ReadBytes((int)atom.Length);
			SyncUtils.AddChildElement(parentElement.OwnerDocument, parentElem, "PerformanceTrace", Convert.ToBase64String(inArray));
		}
	}

	internal static void AddJumpLinkElement(XmlElement parentElem, SpecialFolderType type)
	{
		XmlElement parentElem2 = SyncUtils.AddChildElement(parentElem.OwnerDocument, parentElem, "jumplink.xschema.storage.live.com", null, isInnerXmlData: false);
		SyncUtils.AddChildElement(parentElem.OwnerDocument, parentElem2, "Name", type.ToString(), isInnerXmlData: false);
	}
}
