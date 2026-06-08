using System;
using System.Runtime.Serialization;
using Cil;
using Cil.Events.Internal.Activity;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

[DataContract]
public class SharePointFileOperationAuditRecord : SharePointBaseAuditRecord
{
	private readonly char[] SpDirectorySeparatorChars = new char[2] { '/', '\\' };

	[DataMember(EmitDefaultValue = false, IsRequired = true, Name = "<SiteUrl>")]
	public string SiteUrl { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SourceRelativeUrl>")]
	public string SourceRelativeUrl { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true, Name = "<SourceFileName>")]
	public string SourceFileName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceFileExtension { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DestinationRelativeUrl>")]
	public string DestinationRelativeUrl { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DestinationFileName>")]
	public string DestinationFileName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DestinationFileExtension { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<UserSharedWith>")]
	public string UserSharedWith { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SharingType { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SourceLabel>")]
	public string SourceLabel { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DestinationLabel>")]
	public string DestinationLabel { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DocumentVersion { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ItemsAffected { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string FileSyncBytesCommitted { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string VirusVendor { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string VirusInfo { get; set; }

	internal void SetObjectInfoFromNativePath(Guid siteId, string srcRelUrl, string strHostUrl, string strSiteUrl, string strDestUrl)
	{
		if (string.IsNullOrEmpty(srcRelUrl))
		{
			ULS.SendTraceTag(8185869u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Empty srcRelUrl in Operation={0}.", base.Operation);
			return;
		}
		srcRelUrl = srcRelUrl.TrimEnd(SpDirectorySeparatorChars);
		base.Site = siteId;
		SourceFileName = SPUtility.GetUrlFileName(srcRelUrl);
		SourceFileExtension = SPUtility.GetUrlLeafExtension(SourceFileName);
		Uri uri = new Uri(strSiteUrl);
		SiteUrl = strSiteUrl;
		base.ObjectId = SPUrlUtility.CombineUrl(strHostUrl, srcRelUrl);
		Uri uri2 = new Uri(base.ObjectId);
		string url = Utility.CanonicalizeFullOrRelativeUrl(uri.MakeRelativeUri(uri2).ToString(), includeQueryString: true);
		SourceRelativeUrl = SPUtility.GetUrlDirectory(url);
		if (!string.IsNullOrEmpty(strDestUrl))
		{
			strDestUrl = strDestUrl.TrimEnd(SpDirectorySeparatorChars);
			string uriString = SPUrlUtility.CombineUrl(strHostUrl, strDestUrl);
			Uri uri3 = new Uri(uriString);
			string url2 = Utility.CanonicalizeFullOrRelativeUrl(uri.MakeRelativeUri(uri3).ToString(), includeQueryString: true);
			DestinationRelativeUrl = SPUtility.GetUrlDirectory(url2);
			DestinationFileName = SPUtility.GetUrlFileName(url2);
			DestinationFileExtension = SPUtility.GetUrlLeafExtension(DestinationFileName);
		}
	}

	internal void SetObjectInfoFromNativePath(Guid siteId, SPResourcePath srcRelUrl, SPResourcePath strHostUrl, SPResourcePath strSiteUrl, SPResourcePath strDestUrl)
	{
		if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(srcRelUrl)))
		{
			ULS.SendTraceTag(20305292u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Empty srcRelUrl in Operation={0}.", base.Operation);
			return;
		}
		string text = srcRelUrl.DecodedUrl.TrimEnd(SpDirectorySeparatorChars);
		base.Site = siteId;
		SourceFileName = SPUtility.GetUrlFileName(text);
		SourceFileExtension = SPUtility.GetUrlLeafExtension(SourceFileName);
		SiteUrl = SPResourcePath.GetDecodedUrlOrDefault(strSiteUrl);
		base.ObjectId = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(strHostUrl), text);
		Uri uri = new Uri(base.ObjectId);
		Uri uri2 = new Uri(SiteUrl);
		SourceRelativeUrl = SPUtility.GetUrlDirectory(SPResourcePath.GetDecodedUrlOrDefault(SPResourcePath.FromNonCanonicalUrl(uri2.MakeRelativeUri(uri).ToString())));
		if (!string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(strDestUrl)))
		{
			Uri uri3 = new Uri(SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(strHostUrl), strDestUrl.DecodedUrl.TrimEnd(SpDirectorySeparatorChars)));
			DestinationRelativeUrl = SPUtility.GetUrlDirectory(SPResourcePath.GetDecodedUrlOrDefault(SPResourcePath.FromNonCanonicalUrl(uri2.MakeRelativeUri(uri3).ToString())));
			DestinationFileName = SPUtility.GetUrlFileName(uri3.ToString());
			DestinationFileExtension = SPUtility.GetUrlLeafExtension(DestinationFileName);
		}
	}

	internal void SetObjectInfoFromManagedPath(SPWeb spWeb, string parentFolderName, string srcFile, string dstRelUrl)
	{
		if (spWeb == null)
		{
			return;
		}
		SPSite site = spWeb.Site;
		base.Site = site.ID;
		Uri uri = new Uri(site.Url.EndsWith("/") ? site.Url : (site.Url + "/"));
		SiteUrl = uri.ToString();
		Uri uri2 = new Uri(spWeb.Url.EndsWith("/") ? spWeb.Url : (spWeb.Url + "/"));
		string text = uri.MakeRelativeUri(uri2).ToString();
		string text2 = srcFile;
		if (!string.IsNullOrEmpty(parentFolderName))
		{
			text2 = SPUrlUtility.CombineUrl(parentFolderName, text2);
		}
		if (!string.IsNullOrEmpty(text))
		{
			text2 = SPUrlUtility.CombineUrl(text, text2);
			if (dstRelUrl != null)
			{
				dstRelUrl = SPUrlUtility.CombineUrl(text, dstRelUrl);
			}
		}
		base.ObjectId = SPUrlUtility.CombineUrl(SiteUrl, text2);
		if (!string.IsNullOrEmpty(text2))
		{
			SourceRelativeUrl = SPUtility.GetUrlDirectory(text2);
			SourceFileName = SPUtility.GetUrlFileName(text2.TrimEnd(SpDirectorySeparatorChars));
			SourceFileExtension = SPUtility.GetUrlLeafExtension(text2);
		}
		if (!string.IsNullOrEmpty(dstRelUrl))
		{
			DestinationRelativeUrl = SPUtility.GetUrlDirectory(dstRelUrl);
			DestinationFileName = SPUtility.GetUrlFileName(dstRelUrl.TrimEnd(SpDirectorySeparatorChars));
			DestinationFileExtension = SPUtility.GetUrlLeafExtension(dstRelUrl);
		}
	}

	internal static void FillInActivityRecord(ActivityEvent activityEvent, SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (sharePointFileOperationAuditRecord == null)
		{
			return;
		}
		BasicActivityRecord serializedData = ((ActivityEvent)activityEvent).SerializedData;
		FileOperationActivityRecord val = (FileOperationActivityRecord)(object)((serializedData is FileOperationActivityRecord) ? serializedData : null);
		if (val != null)
		{
			val.SiteUrl = sharePointFileOperationAuditRecord.SiteUrl ?? string.Empty;
			val.SourceRelativeUrl = sharePointFileOperationAuditRecord.SourceRelativeUrl ?? string.Empty;
			val.SourceFileName = sharePointFileOperationAuditRecord.SourceFileName ?? string.Empty;
			val.SourceFileExtension = sharePointFileOperationAuditRecord.SourceFileExtension ?? string.Empty;
			val.DestinationRelativeUrl = sharePointFileOperationAuditRecord.DestinationRelativeUrl ?? string.Empty;
			val.DestinationFileName = sharePointFileOperationAuditRecord.DestinationFileName ?? string.Empty;
			val.DestinationFileExtension = sharePointFileOperationAuditRecord.DestinationFileExtension ?? string.Empty;
			val.UserSharedWith = sharePointFileOperationAuditRecord.UserSharedWith ?? string.Empty;
			val.SharingType = sharePointFileOperationAuditRecord.SharingType ?? string.Empty;
			FileOperationEvent val2 = (FileOperationEvent)(object)((activityEvent is FileOperationEvent) ? activityEvent : null);
			if (val2 != null)
			{
				val2.NormalizedFileExtension = NullableEnum.op_Implicit((Enum)(object)ActivityEventHelper.GetNormalizedFileExtension(val.SourceFileExtension));
			}
		}
	}

	public SharePointFileOperationAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SharePointFileOperation;
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
