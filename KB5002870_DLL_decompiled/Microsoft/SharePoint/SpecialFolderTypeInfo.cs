using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SpecialFolderTypeInfo
{
	private Dictionary<SpecialFolderType, Tuple<string, string, string>> m_saveToOneDriveTypeDict = new Dictionary<SpecialFolderType, Tuple<string, string, string>>
	{
		{
			SpecialFolderType.Attachment,
			new Tuple<string, string, string>("Attachments", "vti_AttachmentsFolderGuid", SPResource.GetString("RssAttachmentsField"))
		},
		{
			SpecialFolderType.Photos,
			new Tuple<string, string, string>("Photos", "vti_PhotosFolderGuid", SPResource.GetString("FileService_SpecialFolders_Photos"))
		},
		{
			SpecialFolderType.CameraRoll,
			new Tuple<string, string, string>("CameraRoll", "vti_CameraRollFolderGuid", SPResource.GetString("FileService_SpecialFolders_CameraRoll"))
		},
		{
			SpecialFolderType.Music,
			new Tuple<string, string, string>("Music", "vti_MusicFolderGuid", SPResource.GetString("FileService_SpecialFolders_Music"))
		},
		{
			SpecialFolderType.Apps,
			new Tuple<string, string, string>("Apps", "vti_AppsFolderGuid", SPResource.GetString("FileService_SpecialFolders_Apps"))
		},
		{
			SpecialFolderType.AppRoot,
			new Tuple<string, string, string>("AppRoot", (SPAppRequestContext.Current != null) ? ("vti_AppRootFolderGuid_" + SPAppRequestContext.Current.AppIdentifier) : string.Empty, (SPAppRequestContext.Current == null) ? string.Empty : ((!string.IsNullOrEmpty(SPAppRequestContext.Current.GetAppPrincipalInfo(SPServiceContext.Current).Title)) ? SPAppRequestContext.Current.GetAppPrincipalInfo(SPServiceContext.Current).Title : SPAppRequestContext.Current.AppIdentifier))
		},
		{
			SpecialFolderType.Desktop,
			new Tuple<string, string, string>("Desktop", "vti_DesktopFolderGuid", SPResource.GetString("FileService_SpecialFolders_Desktop"))
		},
		{
			SpecialFolderType.Documents,
			new Tuple<string, string, string>("Documents", "vti_DocumentsFolderGuid", SPResource.GetString("FileService_SpecialFolders_Documents"))
		},
		{
			SpecialFolderType.ScreenShots,
			new Tuple<string, string, string>("ScreenShots", "vti_ScreenShotsFolderGuid", SPResource.GetString("FileService_SpecialFolders_ScreenShots"))
		},
		{
			SpecialFolderType.Templates,
			new Tuple<string, string, string>("Templates", "vti_TemplatesFolderGuid", SPResource.GetString("FileService_SpecialFolders_Templates"))
		}
	};

	public string TypeName { get; set; }

	public string FolderGuidPropertyName { get; set; }

	public string FolderLocalizedName { get; set; }

	public SpecialFolderTypeInfo(SpecialFolderType type)
	{
		if (m_saveToOneDriveTypeDict.ContainsKey(type))
		{
			Tuple<string, string, string> tuple = m_saveToOneDriveTypeDict[type];
			TypeName = tuple.Item1;
			FolderGuidPropertyName = tuple.Item2;
			FolderLocalizedName = tuple.Item3;
		}
	}
}
