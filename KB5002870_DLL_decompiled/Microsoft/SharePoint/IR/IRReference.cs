using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR;

[DataContract]
internal class IRReference : IRStorageEntityBase
{
	private Guid referenceId;

	private string title;

	private bool inaccessible;

	private DateTime inaccessibleDateTime;

	private DateTime lastSyncDateTime;

	private Guid ownerTenantId;

	private string ownerTenantName;

	private string ownerID;

	private string ownerDisplayName;

	private string ownerSipAddress;

	private Guid remoteItemSiteId;

	private Guid remoteItemWebId;

	private int remoteItemItemId;

	private string remoteItemFileType;

	private string remoteItemFileSystemObjectType;

	private double remoteItemSize;

	private Guid remoteItemCreatorTenantId;

	private string remoteItemCreatorTenantName;

	private string remoteItemCreatorID;

	private string remoteItemCreatorDisplayName;

	private string remoteItemCreatorSipAddress;

	private DateTime remoteItemCreatedDateTime;

	private Guid remoteItemModifierTenantId;

	private string remoteItemModifierTenantName;

	private string remoteItemModifierID;

	private string remoteItemModifierDisplayName;

	private string remoteItemModifierSipAddress;

	private DateTime remoteItemModifiedDateTime;

	private DateTime remoteItemLastAccessedDateTime;

	private Guid remoteItemParentUniqueId;

	private string remoteItemWebTemplate;

	private int remoteItemWebTemplateId;

	private int childCount;

	private string coverID;

	private string hashes;

	private string mimeType;

	private Guid sWMSharedByTenantId;

	private string sWMSharedByTenantName;

	private string sWMSharedById;

	private string sWMSharedByDisplayName;

	private string sWMSharedBySipAddress;

	private DateTime sWMSharedByDateTime;

	private string sWMSharingInitiatorId;

	private string sWMSharingInitiatorDisplayName;

	private string sWMSharingInitiatorSipAddress;

	private DateTime sWMSharingInitiatedDateTime;

	private bool sWMHidden;

	private string sWMRole;

	private DateTime sWMLastModifiedDateTime;

	private int videoBitrate;

	private int videoDuration;

	private int videoHeight;

	private int videoWidth;

	private int photoHeight;

	private int photoWidth;

	private DateTime photoTakenDateTime;

	private string photoCameraMake;

	private string photoCameraModel;

	private double photoFNumber;

	private double photoExposureDenominator;

	private double photoExposureNumerator;

	private double photoFocalLength;

	private int photoISO;

	private string audioAlbum;

	private string audioAlbumArtist;

	private string audioArtist;

	private string audioBitrate;

	private string audioComposers;

	private string audioCopyright;

	private int audioDisc;

	private int audioDiscCount;

	private int audioDuration;

	private string audioGenre;

	private bool audioHasDrm;

	private bool audioIsVariableBitrate;

	private string audioTitle;

	private int audioTrack;

	private int audioTrackCount;

	private int audioYear;

	private Guid remoteItemItemUniqueId;

	private string remoteItemServerRelativeUrl;

	private string remoteItemPath;

	private string remoteItemParentListViewUrl;

	private string remoteItemServerRedirectedUrl;

	private string remoteItemServerRedirectedEmbedUrl;

	private string remoteItemServerRedirectedPreviewUrl;

	private string remoteItemSiteUrl;

	private string remoteItemProgId;

	private string remoteItemLinkingUrl;

	private string remoteItemWebUrl;

	private string remoteItemListUrl;

	private Guid remoteItemListId;

	private DateTime contentMigrationDateTime;

	private string clickThroughId;

	[DataMember]
	internal Guid ReferenceId
	{
		get
		{
			return referenceId;
		}
		set
		{
			referenceId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().ReferenceId));
		}
	}

	[DataMember]
	internal string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().Title));
		}
	}

	[DataMember]
	internal bool Inaccessible
	{
		get
		{
			return inaccessible;
		}
		set
		{
			inaccessible = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().Inaccessible));
		}
	}

	[DataMember]
	internal DateTime InaccessibleDateTime
	{
		get
		{
			return inaccessibleDateTime;
		}
		set
		{
			inaccessibleDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().InaccessibleDateTime));
		}
	}

	[DataMember]
	internal DateTime LastSyncDateTime
	{
		get
		{
			return lastSyncDateTime;
		}
		set
		{
			lastSyncDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().LastSyncDateTime));
		}
	}

	[DataMember]
	internal Guid OwnerTenantId
	{
		get
		{
			return ownerTenantId;
		}
		set
		{
			ownerTenantId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().OwnerTenantId));
		}
	}

	[DataMember]
	internal string OwnerTenantName
	{
		get
		{
			return ownerTenantName;
		}
		set
		{
			ownerTenantName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().OwnerTenantName));
		}
	}

	[DataMember]
	internal string OwnerID
	{
		get
		{
			return ownerID;
		}
		set
		{
			ownerID = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().OwnerID));
		}
	}

	[DataMember]
	internal string OwnerDisplayName
	{
		get
		{
			return ownerDisplayName;
		}
		set
		{
			ownerDisplayName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().OwnerDisplayName));
		}
	}

	[DataMember]
	internal string OwnerSipAddress
	{
		get
		{
			return ownerSipAddress;
		}
		set
		{
			ownerSipAddress = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().OwnerSipAddress));
		}
	}

	[DataMember]
	internal Guid RemoteItemSiteId
	{
		get
		{
			return remoteItemSiteId;
		}
		set
		{
			remoteItemSiteId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemSiteId));
		}
	}

	[DataMember]
	internal Guid RemoteItemWebId
	{
		get
		{
			return remoteItemWebId;
		}
		set
		{
			remoteItemWebId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemWebId));
		}
	}

	[DataMember]
	internal int RemoteItemItemId
	{
		get
		{
			return remoteItemItemId;
		}
		set
		{
			remoteItemItemId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemItemId));
		}
	}

	[DataMember]
	internal string RemoteItemFileType
	{
		get
		{
			return remoteItemFileType;
		}
		set
		{
			remoteItemFileType = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemFileType));
		}
	}

	[DataMember]
	internal string RemoteItemFileSystemObjectType
	{
		get
		{
			return remoteItemFileSystemObjectType;
		}
		set
		{
			remoteItemFileSystemObjectType = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemFileSystemObjectType));
		}
	}

	[DataMember]
	internal double RemoteItemSize
	{
		get
		{
			return remoteItemSize;
		}
		set
		{
			remoteItemSize = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemSize));
		}
	}

	[DataMember]
	internal Guid RemoteItemCreatorTenantId
	{
		get
		{
			return remoteItemCreatorTenantId;
		}
		set
		{
			remoteItemCreatorTenantId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemCreatorTenantId));
		}
	}

	[DataMember]
	internal string RemoteItemCreatorTenantName
	{
		get
		{
			return remoteItemCreatorTenantName;
		}
		set
		{
			remoteItemCreatorTenantName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemCreatorTenantName));
		}
	}

	[DataMember]
	internal string RemoteItemCreatorID
	{
		get
		{
			return remoteItemCreatorID;
		}
		set
		{
			remoteItemCreatorID = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemCreatorID));
		}
	}

	[DataMember]
	internal string RemoteItemCreatorDisplayName
	{
		get
		{
			return remoteItemCreatorDisplayName;
		}
		set
		{
			remoteItemCreatorDisplayName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemCreatorDisplayName));
		}
	}

	[DataMember]
	internal string RemoteItemCreatorSipAddress
	{
		get
		{
			return remoteItemCreatorSipAddress;
		}
		set
		{
			remoteItemCreatorSipAddress = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemCreatorSipAddress));
		}
	}

	[DataMember]
	internal DateTime RemoteItemCreatedDateTime
	{
		get
		{
			return remoteItemCreatedDateTime;
		}
		set
		{
			remoteItemCreatedDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemCreatedDateTime));
		}
	}

	[DataMember]
	internal Guid RemoteItemModifierTenantId
	{
		get
		{
			return remoteItemModifierTenantId;
		}
		set
		{
			remoteItemModifierTenantId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemModifierTenantId));
		}
	}

	[DataMember]
	internal string RemoteItemModifierTenantName
	{
		get
		{
			return remoteItemModifierTenantName;
		}
		set
		{
			remoteItemModifierTenantName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemModifierTenantName));
		}
	}

	[DataMember]
	internal string RemoteItemModifierID
	{
		get
		{
			return remoteItemModifierID;
		}
		set
		{
			remoteItemModifierID = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemModifierID));
		}
	}

	[DataMember]
	internal string RemoteItemModifierDisplayName
	{
		get
		{
			return remoteItemModifierDisplayName;
		}
		set
		{
			remoteItemModifierDisplayName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemModifierDisplayName));
		}
	}

	[DataMember]
	internal string RemoteItemModifierSipAddress
	{
		get
		{
			return remoteItemModifierSipAddress;
		}
		set
		{
			remoteItemModifierSipAddress = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemModifierSipAddress));
		}
	}

	[DataMember]
	internal DateTime RemoteItemModifiedDateTime
	{
		get
		{
			return remoteItemModifiedDateTime;
		}
		set
		{
			remoteItemModifiedDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemModifiedDateTime));
		}
	}

	[DataMember]
	internal DateTime RemoteItemLastAccessedDateTime
	{
		get
		{
			return remoteItemLastAccessedDateTime;
		}
		set
		{
			remoteItemLastAccessedDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemLastAccessedDateTime));
		}
	}

	[DataMember]
	internal Guid RemoteItemParentUniqueId
	{
		get
		{
			return remoteItemParentUniqueId;
		}
		set
		{
			remoteItemParentUniqueId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemParentUniqueId));
		}
	}

	[DataMember]
	internal string RemoteItemWebTemplate
	{
		get
		{
			return remoteItemWebTemplate;
		}
		set
		{
			remoteItemWebTemplate = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemWebTemplate));
		}
	}

	[DataMember]
	internal int RemoteItemWebTemplateId
	{
		get
		{
			return remoteItemWebTemplateId;
		}
		set
		{
			remoteItemWebTemplateId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemWebTemplateId));
		}
	}

	[DataMember]
	internal int ChildCount
	{
		get
		{
			return childCount;
		}
		set
		{
			childCount = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().ChildCount));
		}
	}

	[DataMember]
	internal string CoverID
	{
		get
		{
			return coverID;
		}
		set
		{
			coverID = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().CoverID));
		}
	}

	[DataMember]
	internal string Hashes
	{
		get
		{
			return hashes;
		}
		set
		{
			hashes = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().Hashes));
		}
	}

	[DataMember]
	internal string MimeType
	{
		get
		{
			return mimeType;
		}
		set
		{
			mimeType = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().MimeType));
		}
	}

	[DataMember]
	internal Guid SWMSharedByTenantId
	{
		get
		{
			return sWMSharedByTenantId;
		}
		set
		{
			sWMSharedByTenantId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharedByTenantId));
		}
	}

	[DataMember]
	internal string SWMSharedByTenantName
	{
		get
		{
			return sWMSharedByTenantName;
		}
		set
		{
			sWMSharedByTenantName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharedByTenantName));
		}
	}

	[DataMember]
	internal string SWMSharedById
	{
		get
		{
			return sWMSharedById;
		}
		set
		{
			sWMSharedById = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharedById));
		}
	}

	[DataMember]
	internal string SWMSharedByDisplayName
	{
		get
		{
			return sWMSharedByDisplayName;
		}
		set
		{
			sWMSharedByDisplayName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharedByDisplayName));
		}
	}

	[DataMember]
	internal string SWMSharedBySipAddress
	{
		get
		{
			return sWMSharedBySipAddress;
		}
		set
		{
			sWMSharedBySipAddress = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharedBySipAddress));
		}
	}

	[DataMember]
	internal DateTime SWMSharedByDateTime
	{
		get
		{
			return sWMSharedByDateTime;
		}
		set
		{
			sWMSharedByDateTime = value;
			if (value == default(DateTime))
			{
				base.ChangedFields.Remove(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharedByDateTime));
			}
			else
			{
				base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharedByDateTime));
			}
		}
	}

	[DataMember]
	internal string SWMSharingInitiatorId
	{
		get
		{
			return sWMSharingInitiatorId;
		}
		set
		{
			sWMSharingInitiatorId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharingInitiatorId));
		}
	}

	[DataMember]
	internal string SWMSharingInitiatorDisplayName
	{
		get
		{
			return sWMSharingInitiatorDisplayName;
		}
		set
		{
			sWMSharingInitiatorDisplayName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharingInitiatorDisplayName));
		}
	}

	[DataMember]
	internal string SWMSharingInitiatorSipAddress
	{
		get
		{
			return sWMSharingInitiatorSipAddress;
		}
		set
		{
			sWMSharingInitiatorSipAddress = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharingInitiatorSipAddress));
		}
	}

	[DataMember]
	internal DateTime SWMSharingInitiatedDateTime
	{
		get
		{
			return sWMSharingInitiatedDateTime;
		}
		set
		{
			sWMSharingInitiatedDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMSharingInitiatedDateTime));
		}
	}

	[DataMember]
	internal bool SWMHidden
	{
		get
		{
			return sWMHidden;
		}
		set
		{
			sWMHidden = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMHidden));
		}
	}

	[DataMember]
	internal string SWMRole
	{
		get
		{
			return sWMRole;
		}
		set
		{
			sWMRole = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMRole));
		}
	}

	[DataMember]
	internal DateTime SWMLastModifiedDateTime
	{
		get
		{
			return sWMLastModifiedDateTime;
		}
		set
		{
			sWMLastModifiedDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().SWMLastModifiedDateTime));
		}
	}

	[DataMember]
	internal int VideoBitrate
	{
		get
		{
			return videoBitrate;
		}
		set
		{
			videoBitrate = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().VideoBitrate));
		}
	}

	[DataMember]
	internal int VideoDuration
	{
		get
		{
			return videoDuration;
		}
		set
		{
			videoDuration = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().VideoDuration));
		}
	}

	[DataMember]
	internal int VideoHeight
	{
		get
		{
			return videoHeight;
		}
		set
		{
			videoHeight = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().VideoHeight));
		}
	}

	[DataMember]
	internal int VideoWidth
	{
		get
		{
			return videoWidth;
		}
		set
		{
			videoWidth = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().VideoWidth));
		}
	}

	[DataMember]
	internal int PhotoHeight
	{
		get
		{
			return photoHeight;
		}
		set
		{
			photoHeight = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoHeight));
		}
	}

	[DataMember]
	internal int PhotoWidth
	{
		get
		{
			return photoWidth;
		}
		set
		{
			photoWidth = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoWidth));
		}
	}

	[DataMember]
	internal DateTime PhotoTakenDateTime
	{
		get
		{
			return photoTakenDateTime;
		}
		set
		{
			photoTakenDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoTakenDateTime));
		}
	}

	[DataMember]
	internal string PhotoCameraMake
	{
		get
		{
			return photoCameraMake;
		}
		set
		{
			photoCameraMake = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoCameraMake));
		}
	}

	[DataMember]
	internal string PhotoCameraModel
	{
		get
		{
			return photoCameraModel;
		}
		set
		{
			photoCameraModel = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoCameraModel));
		}
	}

	[DataMember]
	internal double PhotoFNumber
	{
		get
		{
			return photoFNumber;
		}
		set
		{
			photoFNumber = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoFNumber));
		}
	}

	[DataMember]
	internal double PhotoExposureDenominator
	{
		get
		{
			return photoExposureDenominator;
		}
		set
		{
			photoExposureDenominator = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoExposureDenominator));
		}
	}

	[DataMember]
	internal double PhotoExposureNumerator
	{
		get
		{
			return photoExposureNumerator;
		}
		set
		{
			photoExposureNumerator = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoExposureNumerator));
		}
	}

	[DataMember]
	internal double PhotoFocalLength
	{
		get
		{
			return photoFocalLength;
		}
		set
		{
			photoFocalLength = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoFocalLength));
		}
	}

	[DataMember]
	internal int PhotoISO
	{
		get
		{
			return photoISO;
		}
		set
		{
			photoISO = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().PhotoISO));
		}
	}

	[DataMember]
	internal string AudioAlbum
	{
		get
		{
			return audioAlbum;
		}
		set
		{
			audioAlbum = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioAlbum));
		}
	}

	[DataMember]
	internal string AudioAlbumArtist
	{
		get
		{
			return audioAlbumArtist;
		}
		set
		{
			audioAlbumArtist = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioAlbumArtist));
		}
	}

	[DataMember]
	internal string AudioArtist
	{
		get
		{
			return audioArtist;
		}
		set
		{
			audioArtist = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioArtist));
		}
	}

	[DataMember]
	internal string AudioBitrate
	{
		get
		{
			return audioBitrate;
		}
		set
		{
			audioBitrate = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioBitrate));
		}
	}

	[DataMember]
	internal string AudioComposers
	{
		get
		{
			return audioComposers;
		}
		set
		{
			audioComposers = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioComposers));
		}
	}

	[DataMember]
	internal string AudioCopyright
	{
		get
		{
			return audioCopyright;
		}
		set
		{
			audioCopyright = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioCopyright));
		}
	}

	[DataMember]
	internal int AudioDisc
	{
		get
		{
			return audioDisc;
		}
		set
		{
			audioDisc = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioDisc));
		}
	}

	[DataMember]
	internal int AudioDiscCount
	{
		get
		{
			return audioDiscCount;
		}
		set
		{
			audioDiscCount = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioDiscCount));
		}
	}

	[DataMember]
	internal int AudioDuration
	{
		get
		{
			return audioDuration;
		}
		set
		{
			audioDuration = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioDuration));
		}
	}

	[DataMember]
	internal string AudioGenre
	{
		get
		{
			return audioGenre;
		}
		set
		{
			audioGenre = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioGenre));
		}
	}

	[DataMember]
	internal bool AudioHasDrm
	{
		get
		{
			return audioHasDrm;
		}
		set
		{
			audioHasDrm = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioHasDrm));
		}
	}

	[DataMember]
	internal bool AudioIsVariableBitrate
	{
		get
		{
			return audioIsVariableBitrate;
		}
		set
		{
			audioIsVariableBitrate = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioIsVariableBitrate));
		}
	}

	[DataMember]
	internal string AudioTitle
	{
		get
		{
			return audioTitle;
		}
		set
		{
			audioTitle = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioTitle));
		}
	}

	[DataMember]
	internal int AudioTrack
	{
		get
		{
			return audioTrack;
		}
		set
		{
			audioTrack = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioTrack));
		}
	}

	[DataMember]
	internal int AudioTrackCount
	{
		get
		{
			return audioTrackCount;
		}
		set
		{
			audioTrackCount = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioTrackCount));
		}
	}

	[DataMember]
	internal int AudioYear
	{
		get
		{
			return audioYear;
		}
		set
		{
			audioYear = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().AudioYear));
		}
	}

	[DataMember]
	internal Guid RemoteItemItemUniqueId
	{
		get
		{
			return remoteItemItemUniqueId;
		}
		set
		{
			remoteItemItemUniqueId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemItemUniqueId));
		}
	}

	[DataMember]
	internal string RemoteItemServerRelativeUrl
	{
		get
		{
			return remoteItemServerRelativeUrl;
		}
		set
		{
			remoteItemServerRelativeUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemServerRelativeUrl));
		}
	}

	[DataMember]
	internal string RemoteItemPath
	{
		get
		{
			return remoteItemPath;
		}
		set
		{
			remoteItemPath = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemPath));
		}
	}

	[DataMember]
	internal string RemoteItemParentListViewUrl
	{
		get
		{
			return remoteItemParentListViewUrl;
		}
		set
		{
			remoteItemParentListViewUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemParentListViewUrl));
		}
	}

	[DataMember]
	internal string RemoteItemServerRedirectedUrl
	{
		get
		{
			return remoteItemServerRedirectedUrl;
		}
		set
		{
			remoteItemServerRedirectedUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemServerRedirectedUrl));
		}
	}

	[DataMember]
	internal string RemoteItemServerRedirectedEmbedUrl
	{
		get
		{
			return remoteItemServerRedirectedEmbedUrl;
		}
		set
		{
			remoteItemServerRedirectedEmbedUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemServerRedirectedEmbedUrl));
		}
	}

	[DataMember]
	internal string RemoteItemServerRedirectedPreviewUrl
	{
		get
		{
			return remoteItemServerRedirectedPreviewUrl;
		}
		set
		{
			remoteItemServerRedirectedPreviewUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemServerRedirectedPreviewUrl));
		}
	}

	[DataMember]
	internal string RemoteItemSiteUrl
	{
		get
		{
			return remoteItemSiteUrl;
		}
		set
		{
			remoteItemSiteUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemSiteUrl));
		}
	}

	[DataMember]
	internal string RemoteItemProgId
	{
		get
		{
			return remoteItemProgId;
		}
		set
		{
			remoteItemProgId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemProgId));
		}
	}

	[DataMember]
	internal string RemoteItemLinkingUrl
	{
		get
		{
			return remoteItemLinkingUrl;
		}
		set
		{
			remoteItemLinkingUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemLinkingUrl));
		}
	}

	[DataMember]
	internal string RemoteItemWebUrl
	{
		get
		{
			return remoteItemWebUrl;
		}
		set
		{
			remoteItemWebUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemWebUrl));
		}
	}

	[DataMember]
	internal string RemoteItemListUrl
	{
		get
		{
			return remoteItemListUrl;
		}
		set
		{
			remoteItemListUrl = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemListUrl));
		}
	}

	[DataMember]
	internal Guid RemoteItemListId
	{
		get
		{
			return remoteItemListId;
		}
		set
		{
			remoteItemListId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().RemoteItemListId));
		}
	}

	[DataMember]
	internal DateTime ContentMigrationDateTime
	{
		get
		{
			return contentMigrationDateTime;
		}
		set
		{
			contentMigrationDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().ContentMigrationDateTime));
		}
	}

	[DataMember]
	internal string ClickThroughId
	{
		get
		{
			return clickThroughId;
		}
		set
		{
			clickThroughId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReference().ClickThroughId));
		}
	}

	public override Guid GetUinqueId()
	{
		return ReferenceId;
	}
}
