using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020014D0 RID: 5328
	internal class SpecialFolderTypeInfo
	{
		// Token: 0x17004233 RID: 16947
		// (get) Token: 0x0600D80F RID: 55311 RVA: 0x00551DFB File Offset: 0x0054FFFB
		// (set) Token: 0x0600D810 RID: 55312 RVA: 0x00551E03 File Offset: 0x00550003
		public string TypeName { get; set; }

		// Token: 0x17004234 RID: 16948
		// (get) Token: 0x0600D811 RID: 55313 RVA: 0x00551E0C File Offset: 0x0055000C
		// (set) Token: 0x0600D812 RID: 55314 RVA: 0x00551E14 File Offset: 0x00550014
		public string FolderGuidPropertyName { get; set; }

		// Token: 0x17004235 RID: 16949
		// (get) Token: 0x0600D813 RID: 55315 RVA: 0x00551E1D File Offset: 0x0055001D
		// (set) Token: 0x0600D814 RID: 55316 RVA: 0x00551E25 File Offset: 0x00550025
		public string FolderLocalizedName { get; set; }

		// Token: 0x0600D815 RID: 55317 RVA: 0x00551E30 File Offset: 0x00550030
		public SpecialFolderTypeInfo(SpecialFolderType type)
		{
			if (this.m_saveToOneDriveTypeDict.ContainsKey(type))
			{
				Tuple<string, string, string> tuple = this.m_saveToOneDriveTypeDict[type];
				this.TypeName = tuple.Item1;
				this.FolderGuidPropertyName = tuple.Item2;
				this.FolderLocalizedName = tuple.Item3;
			}
		}

		// Token: 0x04008845 RID: 34885
		private Dictionary<SpecialFolderType, Tuple<string, string, string>> m_saveToOneDriveTypeDict = new Dictionary<SpecialFolderType, Tuple<string, string, string>>
		{
			{
				SpecialFolderType.Attachment,
				new Tuple<string, string, string>("Attachments", "vti_AttachmentsFolderGuid", SPResource.GetString("RssAttachmentsField", new object[0]))
			},
			{
				SpecialFolderType.Photos,
				new Tuple<string, string, string>("Photos", "vti_PhotosFolderGuid", SPResource.GetString("FileService_SpecialFolders_Photos", new object[0]))
			},
			{
				SpecialFolderType.CameraRoll,
				new Tuple<string, string, string>("CameraRoll", "vti_CameraRollFolderGuid", SPResource.GetString("FileService_SpecialFolders_CameraRoll", new object[0]))
			},
			{
				SpecialFolderType.Music,
				new Tuple<string, string, string>("Music", "vti_MusicFolderGuid", SPResource.GetString("FileService_SpecialFolders_Music", new object[0]))
			},
			{
				SpecialFolderType.Apps,
				new Tuple<string, string, string>("Apps", "vti_AppsFolderGuid", SPResource.GetString("FileService_SpecialFolders_Apps", new object[0]))
			},
			{
				SpecialFolderType.AppRoot,
				new Tuple<string, string, string>("AppRoot", (SPAppRequestContext.Current != null) ? ("vti_AppRootFolderGuid_" + SPAppRequestContext.Current.AppIdentifier) : string.Empty, (SPAppRequestContext.Current != null) ? ((!string.IsNullOrEmpty(SPAppRequestContext.Current.GetAppPrincipalInfo(SPServiceContext.Current).Title)) ? SPAppRequestContext.Current.GetAppPrincipalInfo(SPServiceContext.Current).Title : SPAppRequestContext.Current.AppIdentifier) : string.Empty)
			},
			{
				SpecialFolderType.Desktop,
				new Tuple<string, string, string>("Desktop", "vti_DesktopFolderGuid", SPResource.GetString("FileService_SpecialFolders_Desktop", new object[0]))
			},
			{
				SpecialFolderType.Documents,
				new Tuple<string, string, string>("Documents", "vti_DocumentsFolderGuid", SPResource.GetString("FileService_SpecialFolders_Documents", new object[0]))
			},
			{
				SpecialFolderType.ScreenShots,
				new Tuple<string, string, string>("ScreenShots", "vti_ScreenShotsFolderGuid", SPResource.GetString("FileService_SpecialFolders_ScreenShots", new object[0]))
			},
			{
				SpecialFolderType.Templates,
				new Tuple<string, string, string>("Templates", "vti_TemplatesFolderGuid", SPResource.GetString("FileService_SpecialFolders_Templates", new object[0]))
			}
		};
	}
}
