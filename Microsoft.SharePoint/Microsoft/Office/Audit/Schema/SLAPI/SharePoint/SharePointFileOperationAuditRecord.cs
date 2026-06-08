using System;
using System.Runtime.Serialization;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200029A RID: 666
	[DataContract]
	public class SharePointFileOperationAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x060020E9 RID: 8425 RVA: 0x001D84F0 File Offset: 0x001D66F0
		internal void SetObjectInfoFromNativePath(Guid siteId, string srcRelUrl, string strHostUrl, string strSiteUrl, string strDestUrl)
		{
			if (string.IsNullOrEmpty(srcRelUrl))
			{
				ULS.SendTraceTag(8185869U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Empty srcRelUrl in Operation={0}.", new object[] { base.Operation });
				return;
			}
			srcRelUrl = srcRelUrl.TrimEnd(this.SpDirectorySeparatorChars);
			base.Site = new Guid?(siteId);
			this.SourceFileName = SPUtility.GetUrlFileName(srcRelUrl);
			this.SourceFileExtension = SPUtility.GetUrlLeafExtension(this.SourceFileName);
			Uri uri = new Uri(strSiteUrl);
			this.SiteUrl = strSiteUrl;
			base.ObjectId = SPUrlUtility.CombineUrl(strHostUrl, srcRelUrl);
			Uri uri2 = new Uri(base.ObjectId);
			string text = Utility.CanonicalizeFullOrRelativeUrl(uri.MakeRelativeUri(uri2).ToString(), true);
			this.SourceRelativeUrl = SPUtility.GetUrlDirectory(text);
			if (!string.IsNullOrEmpty(strDestUrl))
			{
				strDestUrl = strDestUrl.TrimEnd(this.SpDirectorySeparatorChars);
				string text2 = SPUrlUtility.CombineUrl(strHostUrl, strDestUrl);
				Uri uri3 = new Uri(text2);
				string text3 = Utility.CanonicalizeFullOrRelativeUrl(uri.MakeRelativeUri(uri3).ToString(), true);
				this.DestinationRelativeUrl = SPUtility.GetUrlDirectory(text3);
				this.DestinationFileName = SPUtility.GetUrlFileName(text3);
				this.DestinationFileExtension = SPUtility.GetUrlLeafExtension(this.DestinationFileName);
			}
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x001D8618 File Offset: 0x001D6818
		internal void SetObjectInfoFromNativePath(Guid siteId, SPResourcePath srcRelUrl, SPResourcePath strHostUrl, SPResourcePath strSiteUrl, SPResourcePath strDestUrl)
		{
			if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(srcRelUrl)))
			{
				ULS.SendTraceTag(20305292U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Empty srcRelUrl in Operation={0}.", new object[] { base.Operation });
				return;
			}
			string text = srcRelUrl.DecodedUrl.TrimEnd(this.SpDirectorySeparatorChars);
			base.Site = new Guid?(siteId);
			this.SourceFileName = SPUtility.GetUrlFileName(text);
			this.SourceFileExtension = SPUtility.GetUrlLeafExtension(this.SourceFileName);
			this.SiteUrl = SPResourcePath.GetDecodedUrlOrDefault(strSiteUrl);
			base.ObjectId = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(strHostUrl), text);
			Uri uri = new Uri(base.ObjectId);
			Uri uri2 = new Uri(this.SiteUrl);
			this.SourceRelativeUrl = SPUtility.GetUrlDirectory(SPResourcePath.GetDecodedUrlOrDefault(SPResourcePath.FromNonCanonicalUrl(uri2.MakeRelativeUri(uri).ToString())));
			if (!string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(strDestUrl)))
			{
				Uri uri3 = new Uri(SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(strHostUrl), strDestUrl.DecodedUrl.TrimEnd(this.SpDirectorySeparatorChars)));
				this.DestinationRelativeUrl = SPUtility.GetUrlDirectory(SPResourcePath.GetDecodedUrlOrDefault(SPResourcePath.FromNonCanonicalUrl(uri2.MakeRelativeUri(uri3).ToString())));
				this.DestinationFileName = SPUtility.GetUrlFileName(uri3.ToString());
				this.DestinationFileExtension = SPUtility.GetUrlLeafExtension(this.DestinationFileName);
			}
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x001D8764 File Offset: 0x001D6964
		internal void SetObjectInfoFromManagedPath(SPWeb spWeb, string parentFolderName, string srcFile, string dstRelUrl)
		{
			if (spWeb == null)
			{
				return;
			}
			SPSite site = spWeb.Site;
			base.Site = new Guid?(site.ID);
			Uri uri = new Uri(site.Url.EndsWith("/") ? site.Url : (site.Url + "/"));
			this.SiteUrl = uri.ToString();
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
			base.ObjectId = SPUrlUtility.CombineUrl(this.SiteUrl, text2);
			if (!string.IsNullOrEmpty(text2))
			{
				this.SourceRelativeUrl = SPUtility.GetUrlDirectory(text2);
				this.SourceFileName = SPUtility.GetUrlFileName(text2.TrimEnd(this.SpDirectorySeparatorChars));
				this.SourceFileExtension = SPUtility.GetUrlLeafExtension(text2);
			}
			if (!string.IsNullOrEmpty(dstRelUrl))
			{
				this.DestinationRelativeUrl = SPUtility.GetUrlDirectory(dstRelUrl);
				this.DestinationFileName = SPUtility.GetUrlFileName(dstRelUrl.TrimEnd(this.SpDirectorySeparatorChars));
				this.DestinationFileExtension = SPUtility.GetUrlLeafExtension(dstRelUrl);
			}
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x001D88C4 File Offset: 0x001D6AC4
		internal static void FillInActivityRecord(ActivityEvent activityEvent, SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord)
		{
			if (sharePointFileOperationAuditRecord == null)
			{
				return;
			}
			FileOperationActivityRecord fileOperationActivityRecord = activityEvent.SerializedData as FileOperationActivityRecord;
			if (fileOperationActivityRecord == null)
			{
				return;
			}
			fileOperationActivityRecord.SiteUrl = sharePointFileOperationAuditRecord.SiteUrl ?? string.Empty;
			fileOperationActivityRecord.SourceRelativeUrl = sharePointFileOperationAuditRecord.SourceRelativeUrl ?? string.Empty;
			fileOperationActivityRecord.SourceFileName = sharePointFileOperationAuditRecord.SourceFileName ?? string.Empty;
			fileOperationActivityRecord.SourceFileExtension = sharePointFileOperationAuditRecord.SourceFileExtension ?? string.Empty;
			fileOperationActivityRecord.DestinationRelativeUrl = sharePointFileOperationAuditRecord.DestinationRelativeUrl ?? string.Empty;
			fileOperationActivityRecord.DestinationFileName = sharePointFileOperationAuditRecord.DestinationFileName ?? string.Empty;
			fileOperationActivityRecord.DestinationFileExtension = sharePointFileOperationAuditRecord.DestinationFileExtension ?? string.Empty;
			fileOperationActivityRecord.UserSharedWith = sharePointFileOperationAuditRecord.UserSharedWith ?? string.Empty;
			fileOperationActivityRecord.SharingType = sharePointFileOperationAuditRecord.SharingType ?? string.Empty;
			FileOperationEvent fileOperationEvent = activityEvent as FileOperationEvent;
			if (fileOperationEvent != null)
			{
				fileOperationEvent.NormalizedFileExtension = ActivityEventHelper.GetNormalizedFileExtension(fileOperationActivityRecord.SourceFileExtension);
			}
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x001D89C8 File Offset: 0x001D6BC8
		public SharePointFileOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePointFileOperation;
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060020EE RID: 8430 RVA: 0x001D89FA File Offset: 0x001D6BFA
		// (set) Token: 0x060020EF RID: 8431 RVA: 0x001D8A02 File Offset: 0x001D6C02
		[DataMember(EmitDefaultValue = false, IsRequired = true, Name = "<SiteUrl>")]
		public string SiteUrl { get; set; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060020F0 RID: 8432 RVA: 0x001D8A0B File Offset: 0x001D6C0B
		// (set) Token: 0x060020F1 RID: 8433 RVA: 0x001D8A13 File Offset: 0x001D6C13
		[DataMember(EmitDefaultValue = false, Name = "<SourceRelativeUrl>")]
		public string SourceRelativeUrl { get; set; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060020F2 RID: 8434 RVA: 0x001D8A1C File Offset: 0x001D6C1C
		// (set) Token: 0x060020F3 RID: 8435 RVA: 0x001D8A24 File Offset: 0x001D6C24
		[DataMember(EmitDefaultValue = false, IsRequired = true, Name = "<SourceFileName>")]
		public string SourceFileName { get; set; }

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x001D8A2D File Offset: 0x001D6C2D
		// (set) Token: 0x060020F5 RID: 8437 RVA: 0x001D8A35 File Offset: 0x001D6C35
		[DataMember(EmitDefaultValue = false)]
		public string SourceFileExtension { get; set; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060020F6 RID: 8438 RVA: 0x001D8A3E File Offset: 0x001D6C3E
		// (set) Token: 0x060020F7 RID: 8439 RVA: 0x001D8A46 File Offset: 0x001D6C46
		[DataMember(EmitDefaultValue = false, Name = "<DestinationRelativeUrl>")]
		public string DestinationRelativeUrl { get; set; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060020F8 RID: 8440 RVA: 0x001D8A4F File Offset: 0x001D6C4F
		// (set) Token: 0x060020F9 RID: 8441 RVA: 0x001D8A57 File Offset: 0x001D6C57
		[DataMember(EmitDefaultValue = false, Name = "<DestinationFileName>")]
		public string DestinationFileName { get; set; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060020FA RID: 8442 RVA: 0x001D8A60 File Offset: 0x001D6C60
		// (set) Token: 0x060020FB RID: 8443 RVA: 0x001D8A68 File Offset: 0x001D6C68
		[DataMember(EmitDefaultValue = false)]
		public string DestinationFileExtension { get; set; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060020FC RID: 8444 RVA: 0x001D8A71 File Offset: 0x001D6C71
		// (set) Token: 0x060020FD RID: 8445 RVA: 0x001D8A79 File Offset: 0x001D6C79
		[DataMember(EmitDefaultValue = false, Name = "<UserSharedWith>")]
		public string UserSharedWith { get; set; }

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x001D8A82 File Offset: 0x001D6C82
		// (set) Token: 0x060020FF RID: 8447 RVA: 0x001D8A8A File Offset: 0x001D6C8A
		[DataMember(EmitDefaultValue = false)]
		public string SharingType { get; set; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x001D8A93 File Offset: 0x001D6C93
		// (set) Token: 0x06002101 RID: 8449 RVA: 0x001D8A9B File Offset: 0x001D6C9B
		[DataMember(EmitDefaultValue = false, Name = "<SourceLabel>")]
		public string SourceLabel { get; set; }

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x001D8AA4 File Offset: 0x001D6CA4
		// (set) Token: 0x06002103 RID: 8451 RVA: 0x001D8AAC File Offset: 0x001D6CAC
		[DataMember(EmitDefaultValue = false, Name = "<DestinationLabel>")]
		public string DestinationLabel { get; set; }

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x001D8AB5 File Offset: 0x001D6CB5
		// (set) Token: 0x06002105 RID: 8453 RVA: 0x001D8ABD File Offset: 0x001D6CBD
		[DataMember(EmitDefaultValue = false)]
		public string DocumentVersion { get; set; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x001D8AC6 File Offset: 0x001D6CC6
		// (set) Token: 0x06002107 RID: 8455 RVA: 0x001D8ACE File Offset: 0x001D6CCE
		[DataMember(EmitDefaultValue = false)]
		public string ItemsAffected { get; set; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x001D8AD7 File Offset: 0x001D6CD7
		// (set) Token: 0x06002109 RID: 8457 RVA: 0x001D8ADF File Offset: 0x001D6CDF
		[DataMember(EmitDefaultValue = false)]
		public string FileSyncBytesCommitted { get; set; }

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x001D8AE8 File Offset: 0x001D6CE8
		// (set) Token: 0x0600210B RID: 8459 RVA: 0x001D8AF0 File Offset: 0x001D6CF0
		[DataMember(EmitDefaultValue = false)]
		public string VirusVendor { get; set; }

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x001D8AF9 File Offset: 0x001D6CF9
		// (set) Token: 0x0600210D RID: 8461 RVA: 0x001D8B01 File Offset: 0x001D6D01
		[DataMember(EmitDefaultValue = false)]
		public string VirusInfo { get; set; }

		// Token: 0x0600210E RID: 8462 RVA: 0x001D8B0A File Offset: 0x001D6D0A
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x001D8B12 File Offset: 0x001D6D12
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x001D8B1A File Offset: 0x001D6D1A
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}

		// Token: 0x0400168F RID: 5775
		private readonly char[] SpDirectorySeparatorChars = new char[] { '/', '\\' };
	}
}
