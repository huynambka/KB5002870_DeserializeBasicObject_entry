using System;
using System.Xml;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200342C RID: 13356
	internal class PolicyXmlBuilder : XmlBuilderBase<SyncPolicy>
	{
		// Token: 0x1700A098 RID: 41112
		// (get) Token: 0x0601F297 RID: 127639 RVA: 0x00AB7246 File Offset: 0x00AB5446
		// (set) Token: 0x0601F298 RID: 127640 RVA: 0x00AB724E File Offset: 0x00AB544E
		private XmlDocument XmlDoc { get; set; }

		// Token: 0x0601F299 RID: 127641 RVA: 0x00AB7257 File Offset: 0x00AB5457
		internal PolicyXmlBuilder()
		{
			this.XmlDoc = new XmlDocument();
			SyncUtils.LoadXmlDoc(this.XmlDoc, "<?xml version=\"1.0\"?><PolicyDocument xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" Id=\"SkyDriveSyncV1\"></PolicyDocument>");
		}

		// Token: 0x0601F29A RID: 127642 RVA: 0x00AB727C File Offset: 0x00AB547C
		private void AddPolicyRangeRule(XmlElement parentElem, string ruleName, PolicyValueRange range)
		{
			XmlElement xmlElement = SyncUtils.AddChildElement(this.XmlDoc, parentElem, "RangeRule", null, true);
			xmlElement.SetAttribute("Name", ruleName);
			xmlElement.SetAttribute("Start", SyncUtils.ToString(range.StartValue, "D"));
			xmlElement.SetAttribute("End", SyncUtils.ToString(range.EndValue, "D"));
		}

		// Token: 0x0601F29B RID: 127643 RVA: 0x00AB72E0 File Offset: 0x00AB54E0
		private void AddPolicyRule(XmlElement parentElem, string ruleName, string ruleValue)
		{
			XmlElement xmlElement = SyncUtils.AddChildElement(this.XmlDoc, parentElem, "Rule", null, true);
			xmlElement.SetAttribute("Name", ruleName);
			xmlElement.SetAttribute("Value", ruleValue);
		}

		// Token: 0x0601F29C RID: 127644 RVA: 0x00AB731C File Offset: 0x00AB551C
		protected override XmlDocument BuildXml(SyncPolicy policy)
		{
			bool flag = SyncUtils.IsMacBetaClient(policy.UserAgentVersion, policy.UserAgentType);
			PolicyValueRange policyValueRange = policy.PolicyDocumentPollIntervalSeconds;
			this.AddPolicyRangeRule(this.XmlDoc.DocumentElement, "PolicyDocumentPollIntervalSeconds", policyValueRange);
			policyValueRange = policy.PolicyDocumentPrefetchIntervalSeconds;
			this.AddPolicyRangeRule(this.XmlDoc.DocumentElement, "PolicyDocumentPrefetchIntervalSeconds", policyValueRange);
			if (flag)
			{
				policyValueRange = new PolicyValueRange(10, 30);
			}
			else
			{
				policyValueRange = policy.BackgroundPollShortIntervalSeconds;
			}
			this.AddPolicyRangeRule(this.XmlDoc.DocumentElement, "BackgroundPollShortIntervalSeconds", policyValueRange);
			policyValueRange = policy.BackgroundPollLongIntervalSeconds;
			this.AddPolicyRangeRule(this.XmlDoc.DocumentElement, "BackgroundPollLongIntervalSeconds", policyValueRange);
			string text = SyncUtils.ToString(policy.UploadBlockSizeKB, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "UploadBlockSizeKB", text);
			text = SyncUtils.ToString(policy.DownloadBlockSizeKB, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "DownloadBlockSizeKB", text);
			text = SyncUtils.ToString(policy.MaxClientRequestsPerDay, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "MaxClientRequestsPerDay", text);
			text = SyncUtils.ToString(policy.MaxClientMBTransferredPerDay, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "MaxClientMBTransferredPerDay", text);
			text = SyncUtils.ToString(policy.MaxFileSizeBytes, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "MaxFileSizeBytes", text);
			text = policy.HighVisibilityFileExclusionList;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "HighVisibilityFileExclusionList", text);
			XmlElement xmlElement = SyncUtils.AddChildElement(this.XmlDoc, this.XmlDoc.DocumentElement, "DavUrlMatches", null, true);
			string text2 = (flag ? "^(?:http|https)://([a-zA-Z0-9])+\\.([a-zA-Z0-9\\-]+\\.)*.*$" : policy.DavUrlMatchRegex);
			SyncUtils.AddChildElement(this.XmlDoc, xmlElement, "DavUrlMatch", text2, false);
			text = policy.DavUrlTemplate;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "DavUrlTemplate", text);
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "ShareUrlTemplate", policy.ShareUrlTemplate);
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "ShareUrlTemplateV2", policy.ShareUrlTemplateV2);
			text = policy.OfficeExcludeList;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "OfficeExcludeList", text);
			text = policy.WacUrlTemplate;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "WacUrlTemplate", text);
			text = policy.SkyDriveURI;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "SkyDriveURI", text);
			text = policy.SkyDriveItemsURI;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "SkyDriveItemsURI", text);
			text = (policy.QosCollectionEnabled ? "True" : "False");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "QosCollectionEnabled", text);
			text = policy.HashAlgorithm;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "HashAlgorithm", text);
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "DavUrlNamespace", policy.DavUrlNamespace);
			text = SyncUtils.ToString(policy.MaxUrlLength, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "MaxUrlLength", text);
			text = SyncUtils.ToString(policy.MaxInlineUploadSizeKB, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "MaxInlineUploadSizeKB", text);
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "StorageManagementURI", policy.StorageManagementURI);
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "ViewOnlineUrlTemplate", policy.ViewOnlineUrlTemplate);
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "DownloadUrlTemplate", policy.DownloadUrlTemplate);
			text = SyncUtils.ToString(policy.DownloadStreamingMaxStreamSizeKB, "D");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "DownloadStreamingMaxStreamSizeKB", text);
			if (!string.IsNullOrEmpty(policy.IrmLibraryId))
			{
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "IrmLibraryId", policy.IrmLibraryId);
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "IrmSupportedFileExtensions", policy.IrmSupportedFileExtensions);
				text = SyncUtils.ToString(policy.IrmDownloadBlockSizeKB, "D");
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "IrmDownloadBlockSizeKB", text);
			}
			if (!string.IsNullOrEmpty(policy.RecycleBinURI))
			{
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "RecycleBinURI", policy.RecycleBinURI);
			}
			text = (policy.DisableReportProblemDialog ? "True" : "False");
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "DisableReportProblemDialog", text);
			if (!string.IsNullOrEmpty(policy.WebPushAppServerPublicKey))
			{
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "WebPushAppServerPublicKey", policy.WebPushAppServerPublicKey);
			}
			text = policy.CollabVectorClockURI;
			this.AddPolicyRule(this.XmlDoc.DocumentElement, "CollabVectorClockURI", text);
			if (!SyncUtils.DisableOfficeMain3418007Fix)
			{
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "SiteTitle", policy.SiteTitle);
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "LibraryTitle", policy.LibraryTitle);
			}
			if (!string.IsNullOrEmpty(policy.TelemetryId))
			{
				this.AddPolicyRule(this.XmlDoc.DocumentElement, "TelemetryId", policy.TelemetryId);
			}
			return this.XmlDoc;
		}

		// Token: 0x04019A29 RID: 105001
		private const string PolicyDocumentPollIntervalSeconds = "PolicyDocumentPollIntervalSeconds";

		// Token: 0x04019A2A RID: 105002
		private const string PolicyDocumentPrefetchIntervalSeconds = "PolicyDocumentPrefetchIntervalSeconds";

		// Token: 0x04019A2B RID: 105003
		private const string BackgroundPollShortIntervalSeconds = "BackgroundPollShortIntervalSeconds";

		// Token: 0x04019A2C RID: 105004
		private const string BackgroundPollLongIntervalSeconds = "BackgroundPollLongIntervalSeconds";

		// Token: 0x04019A2D RID: 105005
		private const string UploadBlockSizeKB = "UploadBlockSizeKB";

		// Token: 0x04019A2E RID: 105006
		private const string DownloadBlockSizeKB = "DownloadBlockSizeKB";

		// Token: 0x04019A2F RID: 105007
		private const string MaxClientRequestsPerDay = "MaxClientRequestsPerDay";

		// Token: 0x04019A30 RID: 105008
		private const string MaxClientMBTransferredPerDay = "MaxClientMBTransferredPerDay";

		// Token: 0x04019A31 RID: 105009
		private const string MaxFileSizeBytes = "MaxFileSizeBytes";

		// Token: 0x04019A32 RID: 105010
		private const string HighVisibilityFileExclusionList = "HighVisibilityFileExclusionList";

		// Token: 0x04019A33 RID: 105011
		private const string DavUrlMatches = "DavUrlMatches";

		// Token: 0x04019A34 RID: 105012
		private const string DavUrlMatch = "DavUrlMatch";

		// Token: 0x04019A35 RID: 105013
		private const string DavUrlMatchRegex = "^(?:http|https)://([a-zA-Z0-9])+\\.([a-zA-Z0-9\\-]+\\.)*.*$";

		// Token: 0x04019A36 RID: 105014
		private const string DavUrlTemplate = "DavUrlTemplate";

		// Token: 0x04019A37 RID: 105015
		private const string ShareUrlTemplate = "ShareUrlTemplate";

		// Token: 0x04019A38 RID: 105016
		private const string ShareUrlTemplateV2 = "ShareUrlTemplateV2";

		// Token: 0x04019A39 RID: 105017
		private const string OfficeExcludeList = "OfficeExcludeList";

		// Token: 0x04019A3A RID: 105018
		private const string WacUrlTemplate = "WacUrlTemplate";

		// Token: 0x04019A3B RID: 105019
		private const string SkyDriveURI = "SkyDriveURI";

		// Token: 0x04019A3C RID: 105020
		private const string SkyDriveItemsURI = "SkyDriveItemsURI";

		// Token: 0x04019A3D RID: 105021
		private const string QosCollectionEnabled = "QosCollectionEnabled";

		// Token: 0x04019A3E RID: 105022
		private const string HashAlgorithm = "HashAlgorithm";

		// Token: 0x04019A3F RID: 105023
		private const string DavUrlNamespace = "DavUrlNamespace";

		// Token: 0x04019A40 RID: 105024
		private const string MaxUrlLength = "MaxUrlLength";

		// Token: 0x04019A41 RID: 105025
		private const string MaxInlineUploadSizeKB = "MaxInlineUploadSizeKB";

		// Token: 0x04019A42 RID: 105026
		private const string StorageManagementURI = "StorageManagementURI";

		// Token: 0x04019A43 RID: 105027
		private const string ViewOnlineUrlTemplate = "ViewOnlineUrlTemplate";

		// Token: 0x04019A44 RID: 105028
		private const string DownloadUrlTemplate = "DownloadUrlTemplate";

		// Token: 0x04019A45 RID: 105029
		private const string DownloadStreamingMaxStreamSizeKB = "DownloadStreamingMaxStreamSizeKB";

		// Token: 0x04019A46 RID: 105030
		private const string IrmLibraryId = "IrmLibraryId";

		// Token: 0x04019A47 RID: 105031
		private const string IrmSupportedFileExtensions = "IrmSupportedFileExtensions";

		// Token: 0x04019A48 RID: 105032
		private const string IrmDownloadBlockSizeKB = "IrmDownloadBlockSizeKB";

		// Token: 0x04019A49 RID: 105033
		private const string RecycleBinURI = "RecycleBinURI";

		// Token: 0x04019A4A RID: 105034
		private const string DisableReportProblemDialog = "DisableReportProblemDialog";

		// Token: 0x04019A4B RID: 105035
		private const string WebPushAppServerPublicKey = "WebPushAppServerPublicKey";

		// Token: 0x04019A4C RID: 105036
		private const string CollabVectorClockURI = "CollabVectorClockURI";

		// Token: 0x04019A4D RID: 105037
		private const string SiteTitle = "SiteTitle";

		// Token: 0x04019A4E RID: 105038
		private const string LibraryTitle = "LibraryTitle";

		// Token: 0x04019A4F RID: 105039
		private const string TelemetryId = "TelemetryId";

		// Token: 0x04019A50 RID: 105040
		private const string PolicyXmlTemplate = "<?xml version=\"1.0\"?><PolicyDocument xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" Id=\"SkyDriveSyncV1\"></PolicyDocument>";

		// Token: 0x04019A51 RID: 105041
		private const string RangeRuleElementName = "RangeRule";

		// Token: 0x04019A52 RID: 105042
		private const string RuleElementName = "Rule";

		// Token: 0x04019A53 RID: 105043
		private const string NameAttribute = "Name";

		// Token: 0x04019A54 RID: 105044
		private const string ValueAttribute = "Value";

		// Token: 0x04019A55 RID: 105045
		private const string StartAttribute = "Start";

		// Token: 0x04019A56 RID: 105046
		private const string EndAttribute = "End";

		// Token: 0x04019A57 RID: 105047
		private const string RampGroupElementName = "RampGroup";

		// Token: 0x04019A58 RID: 105048
		private const string RampElementName = "Ramp";

		// Token: 0x04019A59 RID: 105049
		private const string EnabledAttribute = "Enabled";

		// Token: 0x04019A5A RID: 105050
		private const string CategoryAttribute = "Category";

		// Token: 0x04019A5B RID: 105051
		private const string SyncEngineValue = "SyncEngine";

		// Token: 0x04019A5C RID: 105052
		private const string TrueValue = "true";
	}
}
