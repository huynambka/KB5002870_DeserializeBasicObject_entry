using System;
using System.IO;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

internal class SubmitFileExpirationAction : BaseExpirationAction
{
	private SPOfficialFileHost m_targetHost;

	private static string[] OfficialFileActionAsString = new string[3] { "Copy", "Move", "Link" };

	public SubmitFileExpirationAction(SPOfficialFileHost targetHost)
	{
		m_targetHost = targetHost;
	}

	protected override ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Invalid comparison between Unknown and I4
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Invalid comparison between Unknown and I4
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Invalid comparison between Unknown and I4
		if (m_targetHost == null)
		{
			ULS.SendTraceTag(2020569703u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Target Host with was not found. The record and document center connections may have changed");
			return ExpirationPostActions.None;
		}
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(item.Web.Path);
		string decodedUrlOrDefault2 = SPResourcePath.GetDecodedUrlOrDefault(item.Web.ServerRelativePath);
		string text = m_targetHost.OfficialFileUrl.AbsoluteUri.Substring(0, m_targetHost.OfficialFileUrl.AbsoluteUri.Length - "/_vti_bin/officialfile.asmx".Length);
		if (string.Compare(text, decodedUrlOrDefault, StringComparison.OrdinalIgnoreCase) == 0)
		{
			ULS.SendTraceTag(1664444015u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Retention: Attempt to send file {0} within the same site {1}. Action skipped", item.Path, text);
			Utility.WriteItemCustomAuditEvent(item.ParentList, SPUrlUtility.CombineUrl(decodedUrlOrDefault2, SPResourcePath.GetDecodedUrlOrDefault(item.Path)), PolicyResourceManager.Ids.AuditEvent_ProcessingExpiredItem, PolicyResourceManager.Ids.AuditSource_ExpirationPolicy, "<Expiration Action><Action>Transfer process was skipped because the item was already present at the target</Action><TransferMode>" + OfficialFileActionAsString[m_targetHost.Action] + "</TransferMode><Target>" + SPHttpUtility.HtmlEncode(m_targetHost.OfficialFileName) + "</Target></Expiration Action>");
			ExpirationPostActions expirationPostActions = ExpirationPostActions.RecalcExpirationDate;
			if (Records.IsRecord(item))
			{
				expirationPostActions |= ExpirationPostActions.UndoCheckOutBeforeUpdate | ExpirationPostActions.KeepCheckedOutToSystem;
			}
			return expirationPostActions;
		}
		ExpirationPostActions expirationPostActions2 = ExpirationPostActions.None;
		string additionalInfo = string.Empty;
		bool isLink = false;
		Exception ex = null;
		string text2 = SPResourcePath.GetDecodedUrlOrDefault(item.Path);
		bool flag = false;
		if ((int)item.FileSystemObjectType == 0)
		{
			SPFile file = item.File;
			if (file == null)
			{
				ULS.SendTraceTag(2020569702u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Item did not have an associated file object: {0}", item.Path);
				return expirationPostActions2;
			}
			string decodedUrlOrDefault3 = SPResourcePath.GetDecodedUrlOrDefault(file.Path);
			text2 = decodedUrlOrDefault3;
			if (AllowSubmission(file, out isLink))
			{
				try
				{
					Utility.WriteItemCustomAuditEvent(item.ParentList, SPUrlUtility.CombineUrl(decodedUrlOrDefault2, SPResourcePath.GetDecodedUrlOrDefault(item.Path)), PolicyResourceManager.Ids.AuditEvent_ProcessingExpiredItem, PolicyResourceManager.Ids.AuditSource_ExpirationPolicy, "<Expiration Action><Action>Initiated transfer process</Action><TransferMode>" + OfficialFileActionAsString[m_targetHost.Action] + "</TransferMode><Target>" + SPHttpUtility.HtmlEncode(m_targetHost.OfficialFileName) + "</Target></Expiration Action>");
					CommonUtility.EnsureSiteUsers(item);
					OfficialFileResult val = EcmDocumentRouter.SubmitFile15(file, m_targetHost, (SPOfficialFileSubmissionMode)1, string.Empty, out additionalInfo);
					flag = (int)val == 0 || (int)val == 1;
				}
				catch (Exception ex2)
				{
					flag = false;
					ex = ex2;
				}
			}
			else
			{
				if (isLink)
				{
					ULS.SendTraceTag(963145060u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "The item {0} has already been sent to another site and replaced by a link to its new location.  The transfer to a new location policy action cannot be performed on links.", decodedUrlOrDefault3);
				}
				else
				{
					ULS.SendTraceTag(963145061u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Item {0} was not transferred. The transfer to a new location policy action cannot be performed on aspx and webpart documents.", decodedUrlOrDefault3);
				}
				expirationPostActions2 = ExpirationPostActions.RecalcExpirationDate;
				flag = true;
			}
		}
		else
		{
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
			{
				DocumentSet documentSet = DocumentSet.GetDocumentSet(item.Folder, item);
				if (documentSet == null)
				{
					ULS.SendTraceTag(943092343u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Item is not a document set object: {0}", item.Path);
					return ExpirationPostActions.None;
				}
				string decodedUrlOrDefault4 = SPResourcePath.GetDecodedUrlOrDefault(documentSet.Folder.Path);
				text2 = decodedUrlOrDefault4;
				try
				{
					Utility.WriteItemCustomAuditEvent(item.ParentList, SPResourcePath.GetDecodedUrlOrDefault(documentSet.Folder.ServerRelativePath), PolicyResourceManager.Ids.AuditEvent_ProcessingExpiredItem, PolicyResourceManager.Ids.AuditSource_ExpirationPolicy, "<Expiration Action><Action>Initiated transfer process for document set</Action><TransferMode>" + OfficialFileActionAsString[m_targetHost.Action] + "</TransferMode><Target>" + SPHttpUtility.HtmlEncode(m_targetHost.OfficialFileName) + "</Target></Expiration Action>");
					OfficialFileResult val2 = EcmDocumentRouter.SubmitDocset15(documentSet, m_targetHost, (SPOfficialFileSubmissionMode)1, string.Empty, out additionalInfo);
					flag = (int)val2 == 0 || (int)val2 == 1;
				}
				catch (Exception ex3)
				{
					flag = false;
					ex = ex3;
				}
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(2020569704u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to submit file {0}:\n\n{1}", text2, (ex != null) ? ex.ToString() : additionalInfo);
		}
		else if (expirationPostActions2 == ExpirationPostActions.None)
		{
			expirationPostActions2 = (((int)m_targetHost.Action != 1) ? ((ExpirationPostActions)(0x11 | (((int)m_targetHost.Action != 0) ? 4 : 0))) : ExpirationPostActions.None);
		}
		if (Records.IsRecord(item))
		{
			expirationPostActions2 |= ExpirationPostActions.UndoCheckOutBeforeUpdate | ExpirationPostActions.KeepCheckedOutToSystem;
		}
		return expirationPostActions2;
	}

	private static bool AllowSubmission(SPFile file, out bool isLink)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(file.Path));
		isLink = file.Item.Properties.ContainsKey(CommonUtility.StubPropertyKey);
		if (file.ProgID != "SharePoint.WebPartPage.Document" && !extension.EndsWith("aspx", StringComparison.OrdinalIgnoreCase))
		{
			return !isLink;
		}
		return false;
	}
}
