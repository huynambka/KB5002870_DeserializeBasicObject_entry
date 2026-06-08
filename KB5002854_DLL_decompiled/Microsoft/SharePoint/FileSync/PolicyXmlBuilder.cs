using System.Xml;

namespace Microsoft.SharePoint.FileSync;

internal class PolicyXmlBuilder : XmlBuilderBase<SyncPolicy>
{
	private const string PolicyDocumentPollIntervalSeconds = "PolicyDocumentPollIntervalSeconds";

	private const string PolicyDocumentPrefetchIntervalSeconds = "PolicyDocumentPrefetchIntervalSeconds";

	private const string BackgroundPollShortIntervalSeconds = "BackgroundPollShortIntervalSeconds";

	private const string BackgroundPollLongIntervalSeconds = "BackgroundPollLongIntervalSeconds";

	private const string UploadBlockSizeKB = "UploadBlockSizeKB";

	private const string DownloadBlockSizeKB = "DownloadBlockSizeKB";

	private const string MaxClientRequestsPerDay = "MaxClientRequestsPerDay";

	private const string MaxClientMBTransferredPerDay = "MaxClientMBTransferredPerDay";

	private const string MaxFileSizeBytes = "MaxFileSizeBytes";

	private const string HighVisibilityFileExclusionList = "HighVisibilityFileExclusionList";

	private const string DavUrlMatches = "DavUrlMatches";

	private const string DavUrlMatch = "DavUrlMatch";

	private const string DavUrlMatchRegex = "^(?:http|https)://([a-zA-Z0-9])+\\.([a-zA-Z0-9\\-]+\\.)*.*$";

	private const string DavUrlTemplate = "DavUrlTemplate";

	private const string ShareUrlTemplate = "ShareUrlTemplate";

	private const string ShareUrlTemplateV2 = "ShareUrlTemplateV2";

	private const string OfficeExcludeList = "OfficeExcludeList";

	private const string WacUrlTemplate = "WacUrlTemplate";

	private const string SkyDriveURI = "SkyDriveURI";

	private const string SkyDriveItemsURI = "SkyDriveItemsURI";

	private const string QosCollectionEnabled = "QosCollectionEnabled";

	private const string HashAlgorithm = "HashAlgorithm";

	private const string DavUrlNamespace = "DavUrlNamespace";

	private const string MaxUrlLength = "MaxUrlLength";

	private const string MaxInlineUploadSizeKB = "MaxInlineUploadSizeKB";

	private const string StorageManagementURI = "StorageManagementURI";

	private const string ViewOnlineUrlTemplate = "ViewOnlineUrlTemplate";

	private const string DownloadUrlTemplate = "DownloadUrlTemplate";

	private const string DownloadStreamingMaxStreamSizeKB = "DownloadStreamingMaxStreamSizeKB";

	private const string IrmLibraryId = "IrmLibraryId";

	private const string IrmSupportedFileExtensions = "IrmSupportedFileExtensions";

	private const string IrmDownloadBlockSizeKB = "IrmDownloadBlockSizeKB";

	private const string RecycleBinURI = "RecycleBinURI";

	private const string DisableReportProblemDialog = "DisableReportProblemDialog";

	private const string WebPushAppServerPublicKey = "WebPushAppServerPublicKey";

	private const string CollabVectorClockURI = "CollabVectorClockURI";

	private const string SiteTitle = "SiteTitle";

	private const string LibraryTitle = "LibraryTitle";

	private const string TelemetryId = "TelemetryId";

	private const string PolicyXmlTemplate = "<?xml version=\"1.0\"?><PolicyDocument xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" Id=\"SkyDriveSyncV1\"></PolicyDocument>";

	private const string RangeRuleElementName = "RangeRule";

	private const string RuleElementName = "Rule";

	private const string NameAttribute = "Name";

	private const string ValueAttribute = "Value";

	private const string StartAttribute = "Start";

	private const string EndAttribute = "End";

	private const string RampGroupElementName = "RampGroup";

	private const string RampElementName = "Ramp";

	private const string EnabledAttribute = "Enabled";

	private const string CategoryAttribute = "Category";

	private const string SyncEngineValue = "SyncEngine";

	private const string TrueValue = "true";

	private XmlDocument XmlDoc { get; set; }

	internal PolicyXmlBuilder()
	{
		XmlDoc = new XmlDocument();
		SyncUtils.LoadXmlDoc(XmlDoc, "<?xml version=\"1.0\"?><PolicyDocument xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" Id=\"SkyDriveSyncV1\"></PolicyDocument>");
	}

	private void AddPolicyRangeRule(XmlElement parentElem, string ruleName, PolicyValueRange range)
	{
		XmlElement xmlElement = SyncUtils.AddChildElement(XmlDoc, parentElem, "RangeRule");
		xmlElement.SetAttribute("Name", ruleName);
		xmlElement.SetAttribute("Start", SyncUtils.ToString(range.StartValue));
		xmlElement.SetAttribute("End", SyncUtils.ToString(range.EndValue));
	}

	private void AddPolicyRule(XmlElement parentElem, string ruleName, string ruleValue)
	{
		XmlElement xmlElement = SyncUtils.AddChildElement(XmlDoc, parentElem, "Rule");
		xmlElement.SetAttribute("Name", ruleName);
		xmlElement.SetAttribute("Value", ruleValue);
	}

	protected override XmlDocument BuildXml(SyncPolicy policy)
	{
		bool flag = SyncUtils.IsMacBetaClient(policy.UserAgentVersion, policy.UserAgentType);
		PolicyValueRange policyValueRange = null;
		string text = null;
		policyValueRange = policy.PolicyDocumentPollIntervalSeconds;
		AddPolicyRangeRule(XmlDoc.DocumentElement, "PolicyDocumentPollIntervalSeconds", policyValueRange);
		policyValueRange = policy.PolicyDocumentPrefetchIntervalSeconds;
		AddPolicyRangeRule(XmlDoc.DocumentElement, "PolicyDocumentPrefetchIntervalSeconds", policyValueRange);
		AddPolicyRangeRule(range: (!flag) ? policy.BackgroundPollShortIntervalSeconds : new PolicyValueRange(10, 30), parentElem: XmlDoc.DocumentElement, ruleName: "BackgroundPollShortIntervalSeconds");
		policyValueRange = policy.BackgroundPollLongIntervalSeconds;
		AddPolicyRangeRule(XmlDoc.DocumentElement, "BackgroundPollLongIntervalSeconds", policyValueRange);
		text = SyncUtils.ToString(policy.UploadBlockSizeKB);
		AddPolicyRule(XmlDoc.DocumentElement, "UploadBlockSizeKB", text);
		text = SyncUtils.ToString(policy.DownloadBlockSizeKB);
		AddPolicyRule(XmlDoc.DocumentElement, "DownloadBlockSizeKB", text);
		text = SyncUtils.ToString(policy.MaxClientRequestsPerDay);
		AddPolicyRule(XmlDoc.DocumentElement, "MaxClientRequestsPerDay", text);
		text = SyncUtils.ToString(policy.MaxClientMBTransferredPerDay);
		AddPolicyRule(XmlDoc.DocumentElement, "MaxClientMBTransferredPerDay", text);
		text = SyncUtils.ToString(policy.MaxFileSizeBytes);
		AddPolicyRule(XmlDoc.DocumentElement, "MaxFileSizeBytes", text);
		text = policy.HighVisibilityFileExclusionList;
		AddPolicyRule(XmlDoc.DocumentElement, "HighVisibilityFileExclusionList", text);
		XmlElement parentElem = SyncUtils.AddChildElement(XmlDoc, XmlDoc.DocumentElement, "DavUrlMatches");
		string childInnerData = (flag ? "^(?:http|https)://([a-zA-Z0-9])+\\.([a-zA-Z0-9\\-]+\\.)*.*$" : policy.DavUrlMatchRegex);
		SyncUtils.AddChildElement(XmlDoc, parentElem, "DavUrlMatch", childInnerData, isInnerXmlData: false);
		text = policy.DavUrlTemplate;
		AddPolicyRule(XmlDoc.DocumentElement, "DavUrlTemplate", text);
		AddPolicyRule(XmlDoc.DocumentElement, "ShareUrlTemplate", policy.ShareUrlTemplate);
		AddPolicyRule(XmlDoc.DocumentElement, "ShareUrlTemplateV2", policy.ShareUrlTemplateV2);
		text = policy.OfficeExcludeList;
		AddPolicyRule(XmlDoc.DocumentElement, "OfficeExcludeList", text);
		text = policy.WacUrlTemplate;
		AddPolicyRule(XmlDoc.DocumentElement, "WacUrlTemplate", text);
		text = policy.SkyDriveURI;
		AddPolicyRule(XmlDoc.DocumentElement, "SkyDriveURI", text);
		text = policy.SkyDriveItemsURI;
		AddPolicyRule(XmlDoc.DocumentElement, "SkyDriveItemsURI", text);
		text = (policy.QosCollectionEnabled ? "True" : "False");
		AddPolicyRule(XmlDoc.DocumentElement, "QosCollectionEnabled", text);
		text = policy.HashAlgorithm;
		AddPolicyRule(XmlDoc.DocumentElement, "HashAlgorithm", text);
		AddPolicyRule(XmlDoc.DocumentElement, "DavUrlNamespace", policy.DavUrlNamespace);
		text = SyncUtils.ToString(policy.MaxUrlLength);
		AddPolicyRule(XmlDoc.DocumentElement, "MaxUrlLength", text);
		text = SyncUtils.ToString(policy.MaxInlineUploadSizeKB);
		AddPolicyRule(XmlDoc.DocumentElement, "MaxInlineUploadSizeKB", text);
		AddPolicyRule(XmlDoc.DocumentElement, "StorageManagementURI", policy.StorageManagementURI);
		AddPolicyRule(XmlDoc.DocumentElement, "ViewOnlineUrlTemplate", policy.ViewOnlineUrlTemplate);
		AddPolicyRule(XmlDoc.DocumentElement, "DownloadUrlTemplate", policy.DownloadUrlTemplate);
		text = SyncUtils.ToString(policy.DownloadStreamingMaxStreamSizeKB);
		AddPolicyRule(XmlDoc.DocumentElement, "DownloadStreamingMaxStreamSizeKB", text);
		if (!string.IsNullOrEmpty(policy.IrmLibraryId))
		{
			AddPolicyRule(XmlDoc.DocumentElement, "IrmLibraryId", policy.IrmLibraryId);
			AddPolicyRule(XmlDoc.DocumentElement, "IrmSupportedFileExtensions", policy.IrmSupportedFileExtensions);
			text = SyncUtils.ToString(policy.IrmDownloadBlockSizeKB);
			AddPolicyRule(XmlDoc.DocumentElement, "IrmDownloadBlockSizeKB", text);
		}
		if (!string.IsNullOrEmpty(policy.RecycleBinURI))
		{
			AddPolicyRule(XmlDoc.DocumentElement, "RecycleBinURI", policy.RecycleBinURI);
		}
		text = (policy.DisableReportProblemDialog ? "True" : "False");
		AddPolicyRule(XmlDoc.DocumentElement, "DisableReportProblemDialog", text);
		if (!string.IsNullOrEmpty(policy.WebPushAppServerPublicKey))
		{
			AddPolicyRule(XmlDoc.DocumentElement, "WebPushAppServerPublicKey", policy.WebPushAppServerPublicKey);
		}
		text = policy.CollabVectorClockURI;
		AddPolicyRule(XmlDoc.DocumentElement, "CollabVectorClockURI", text);
		if (!SyncUtils.DisableOfficeMain3418007Fix)
		{
			AddPolicyRule(XmlDoc.DocumentElement, "SiteTitle", policy.SiteTitle);
			AddPolicyRule(XmlDoc.DocumentElement, "LibraryTitle", policy.LibraryTitle);
		}
		if (!string.IsNullOrEmpty(policy.TelemetryId))
		{
			AddPolicyRule(XmlDoc.DocumentElement, "TelemetryId", policy.TelemetryId);
		}
		return XmlDoc;
	}
}
