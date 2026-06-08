using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IR;

internal class SPIRReference : SPIRStorageBase<IRReference>
{
	internal static Guid ReferenceFieldId = new Guid("E3547D6C-406A-487D-B5A1-B7D25A83B490");

	internal static string ListIdKey = "_VTI_IR_REFERENCE_LISTID";

	internal static Version LatestVersion = new Version(16, 0, 0, 4);

	private static readonly IRReference Reference = new IRReference();

	internal static readonly string[] CompositeKeyFields = new string[5]
	{
		ItemReferenceUtil.GetMemberName(() => Reference.OwnerTenantId),
		ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemSiteId),
		ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemWebId),
		ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemListId),
		ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemItemId)
	};

	internal static readonly string IdField = ItemReferenceUtil.GetMemberName(() => Reference.ReferenceId);

	internal static readonly string RemoteItemUniqueIdField = ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemItemUniqueId);

	private SPWeb web;

	internal SPIRReference(SPWeb web)
		: base(web)
	{
		this.web = web;
	}

	protected override void Init()
	{
		base.KeyOfListId = ListIdKey;
		base.CompositeKeyFieldName = "CompositeKey";
		base.UniqueIdFieldName = ItemReferenceUtil.GetMemberName(() => new IRReference().ReferenceId);
		base.ListTemplateType = SPListTemplateType.ItemReferenceReference;
		base.ListName = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceList_ListName");
		base.ListDescription = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceList_ListDescription");
		indicesDict.Add(ReferenceFieldId, value: true);
	}

	protected override SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		List<string> list = new List<string>();
		list.Add(BuildHiddenClause(isHidden));
		list.Add(BuildExternalClause(allowExternal));
		list.Add(BuildInaccessibleClause(allowInaccessible));
		string[] array = list.Where((string c) => !string.IsNullOrEmpty(c)).ToArray();
		sPQuery.Query = BuildAddClauses(array, array.Length - 1, enclosedByWhere: true);
		string text = BuildOrderByClause(sortFieldName, isAscendingSort);
		if (!string.IsNullOrEmpty(text))
		{
			sPQuery.Query += text;
		}
		sPQuery.DatesInUtc = true;
		return sPQuery;
	}

	private static string BuildHiddenClause(bool isHidden)
	{
		string empty = string.Empty;
		if (!isHidden)
		{
			return "<Neq> <FieldRef Name = 'SWMHidden' /> <Value Type = 'Boolean'>1</Value> </Neq>";
		}
		return "<Eq> <FieldRef Name = 'SWMHidden' /> <Value Type = 'Boolean'>1</Value> </Eq>";
	}

	private string BuildExternalClause(bool allowExternal)
	{
		string result = string.Empty;
		if (!allowExternal && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ItemReferenceExternalSharing))
		{
			Guid currentTenantID = GetCurrentTenantID();
			string format = "\r\n                    <And>\r\n                        <Eq> \r\n                            <FieldRef Name = 'OwnerTenantId' />\r\n                            <Value Type = 'GUID'>{0}</Value>\r\n                        </Eq>\r\n                        <Neq> \r\n                            <FieldRef Name = 'OwnerTenantId' />\r\n                            <Value Type = 'GUID'>{1}</Value>\r\n                        </Neq>\r\n                    </And>";
			result = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				currentTenantID,
				Guid.Empty
			});
		}
		return result;
	}

	private static string BuildInaccessibleClause(bool allowInaccessible)
	{
		string result = string.Empty;
		if (!allowInaccessible)
		{
			result = "<Neq> <FieldRef Name = 'Inaccessible' /> <Value Type = 'Boolean'>1</Value> </Neq>";
		}
		return result;
	}

	private static string BuildAddClauses(string[] clauses, int lastIndex, bool enclosedByWhere)
	{
		if (clauses == null || clauses.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (lastIndex == 0)
		{
			stringBuilder.AppendLine(clauses[0]);
		}
		else
		{
			stringBuilder.AppendLine("<And>");
			stringBuilder.AppendLine(BuildAddClauses(clauses, lastIndex - 1, enclosedByWhere: false));
			stringBuilder.AppendLine(clauses[lastIndex]);
			stringBuilder.AppendLine("</And>");
		}
		if (enclosedByWhere)
		{
			stringBuilder.Insert(0, "<Where> " + Environment.NewLine);
			stringBuilder.AppendLine("</Where>");
		}
		return stringBuilder.ToString();
	}

	private static string BuildOrderByClause(string sortFieldName, bool isAscendingSort)
	{
		string result = string.Empty;
		if (sortFieldName != null)
		{
			result = string.Format(CultureInfo.InvariantCulture, "<OrderBy> <FieldRef Name = '{0}' Ascending = '{1}' /> </OrderBy>", new object[2]
			{
				sortFieldName,
				isAscendingSort.ToString()
			});
		}
		return result;
	}

	private Guid GetCurrentTenantID()
	{
		Guid result = Guid.Empty;
		try
		{
			if (web.Site.SiteSubscription != null)
			{
				result = web.Site.SiteSubscription.Id;
			}
			else
			{
				ULS.SendTraceTag(23632098u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "No site subscription");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23632099u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get the tenant id of the current tenant. Error: {0}", ex);
		}
		return result;
	}

	protected override IRReference ConvertToT(SPListItem listItem)
	{
		if (listItem == null)
		{
			return null;
		}
		object obj = null;
		IRReference reference = new IRReference();
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.ReferenceId)]) != null)
		{
			reference.ReferenceId = Guid.Parse((string)obj);
		}
		reference.Title = (string)listItem[SPBuiltInFieldId.Title];
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.Inaccessible)]) != null)
		{
			reference.Inaccessible = (bool)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.InaccessibleDateTime)]) != null)
		{
			reference.InaccessibleDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.LastSyncDateTime)]) != null)
		{
			reference.LastSyncDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.OwnerTenantId)]) != null)
		{
			reference.OwnerTenantId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.OwnerTenantName)]) != null)
		{
			reference.OwnerTenantName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.OwnerID)]) != null)
		{
			reference.OwnerID = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.OwnerDisplayName)]) != null)
		{
			reference.OwnerDisplayName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.OwnerSipAddress)]) != null)
		{
			reference.OwnerSipAddress = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemSiteId)]) != null)
		{
			reference.RemoteItemSiteId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemWebId)]) != null)
		{
			reference.RemoteItemWebId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemItemId)]) != null)
		{
			reference.RemoteItemItemId = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemFileType)]) != null)
		{
			reference.RemoteItemFileType = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemFileSystemObjectType)]) != null)
		{
			reference.RemoteItemFileSystemObjectType = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemSize)]) != null)
		{
			reference.RemoteItemSize = (double)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemCreatorTenantId)]) != null)
		{
			reference.RemoteItemCreatorTenantId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemCreatorTenantName)]) != null)
		{
			reference.RemoteItemCreatorTenantName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemCreatorID)]) != null)
		{
			reference.RemoteItemCreatorID = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemCreatorDisplayName)]) != null)
		{
			reference.RemoteItemCreatorDisplayName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemCreatorSipAddress)]) != null)
		{
			reference.RemoteItemCreatorSipAddress = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemCreatedDateTime)]) != null)
		{
			reference.RemoteItemCreatedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierTenantId)]) != null)
		{
			reference.RemoteItemModifierTenantId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierTenantName)]) != null)
		{
			reference.RemoteItemModifierTenantName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierID)]) != null)
		{
			reference.RemoteItemModifierID = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierDisplayName)]) != null)
		{
			reference.RemoteItemModifierDisplayName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifierSipAddress)]) != null)
		{
			reference.RemoteItemModifierSipAddress = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemModifiedDateTime)]) != null)
		{
			reference.RemoteItemModifiedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemLastAccessedDateTime)]) != null)
		{
			reference.RemoteItemLastAccessedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemParentUniqueId)]) != null)
		{
			reference.RemoteItemParentUniqueId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemWebTemplate)]) != null)
		{
			reference.RemoteItemWebTemplate = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemWebTemplateId)]) != null)
		{
			reference.RemoteItemWebTemplateId = (int)obj;
		}
		else
		{
			reference.RemoteItemWebTemplateId = -1;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.ChildCount)]) != null)
		{
			reference.ChildCount = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.CoverID)]) != null)
		{
			reference.CoverID = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.Hashes)]) != null)
		{
			reference.Hashes = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.MimeType)]) != null)
		{
			reference.MimeType = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMSharedByTenantId)]) != null)
		{
			reference.SWMSharedByTenantId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMSharedByTenantName)]) != null)
		{
			reference.SWMSharedByTenantName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMSharedById)]) != null)
		{
			reference.SWMSharedById = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMSharedByDisplayName)]) != null)
		{
			reference.SWMSharedByDisplayName = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMSharedBySipAddress)]) != null)
		{
			reference.SWMSharedBySipAddress = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMSharedByDateTime)]) != null)
		{
			reference.SWMSharedByDateTime = (DateTime)obj;
		}
		if (GetFieldValue(listItem, ItemReferenceUtil.GetMemberName(() => reference.SWMSharingInitiatorId), out obj))
		{
			reference.SWMSharingInitiatorId = (string)obj;
		}
		if (GetFieldValue(listItem, ItemReferenceUtil.GetMemberName(() => reference.SWMSharingInitiatorDisplayName), out obj))
		{
			reference.SWMSharingInitiatorDisplayName = (string)obj;
		}
		if (GetFieldValue(listItem, ItemReferenceUtil.GetMemberName(() => reference.SWMSharingInitiatorSipAddress), out obj))
		{
			reference.SWMSharingInitiatorSipAddress = (string)obj;
		}
		if (GetFieldValue(listItem, ItemReferenceUtil.GetMemberName(() => reference.SWMSharingInitiatedDateTime), out obj))
		{
			reference.SWMSharingInitiatedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMHidden)]) != null)
		{
			reference.SWMHidden = (bool)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMRole)]) != null)
		{
			reference.SWMRole = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.SWMLastModifiedDateTime)]) != null)
		{
			reference.SWMLastModifiedDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.VideoBitrate)]) != null)
		{
			reference.VideoBitrate = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.VideoDuration)]) != null)
		{
			reference.VideoDuration = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.VideoHeight)]) != null)
		{
			reference.VideoHeight = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.VideoWidth)]) != null)
		{
			reference.VideoWidth = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoHeight)]) != null)
		{
			reference.PhotoHeight = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoWidth)]) != null)
		{
			reference.PhotoWidth = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoTakenDateTime)]) != null)
		{
			reference.PhotoTakenDateTime = (DateTime)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoCameraMake)]) != null)
		{
			reference.PhotoCameraMake = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoCameraModel)]) != null)
		{
			reference.PhotoCameraModel = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoFNumber)]) != null)
		{
			reference.PhotoFNumber = (double)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoExposureDenominator)]) != null)
		{
			reference.PhotoExposureDenominator = (double)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoExposureNumerator)]) != null)
		{
			reference.PhotoExposureNumerator = (double)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoFocalLength)]) != null)
		{
			reference.PhotoFocalLength = (double)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.PhotoISO)]) != null)
		{
			reference.PhotoISO = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioAlbum)]) != null)
		{
			reference.AudioAlbum = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioAlbumArtist)]) != null)
		{
			reference.AudioAlbumArtist = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioArtist)]) != null)
		{
			reference.AudioArtist = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioBitrate)]) != null)
		{
			reference.AudioBitrate = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioComposers)]) != null)
		{
			reference.AudioComposers = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioCopyright)]) != null)
		{
			reference.AudioCopyright = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioDisc)]) != null)
		{
			reference.AudioDisc = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioDiscCount)]) != null)
		{
			reference.AudioDiscCount = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioDuration)]) != null)
		{
			reference.AudioDuration = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioGenre)]) != null)
		{
			reference.AudioGenre = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioHasDrm)]) != null)
		{
			reference.AudioHasDrm = (bool)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioIsVariableBitrate)]) != null)
		{
			reference.AudioIsVariableBitrate = (bool)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioTitle)]) != null)
		{
			reference.AudioTitle = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioTrack)]) != null)
		{
			reference.AudioTrack = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioTrackCount)]) != null)
		{
			reference.AudioTrackCount = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.AudioYear)]) != null)
		{
			reference.AudioYear = (int)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemItemUniqueId)]) != null)
		{
			reference.RemoteItemItemUniqueId = Guid.Parse((string)obj);
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRelativeUrl)]) != null)
		{
			reference.RemoteItemServerRelativeUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemPath)]) != null)
		{
			reference.RemoteItemPath = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemParentListViewUrl)]) != null)
		{
			reference.RemoteItemParentListViewUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRedirectedUrl)]) != null)
		{
			reference.RemoteItemServerRedirectedUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRedirectedEmbedUrl)]) != null)
		{
			reference.RemoteItemServerRedirectedEmbedUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemServerRedirectedPreviewUrl)]) != null)
		{
			reference.RemoteItemServerRedirectedPreviewUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemSiteUrl)]) != null)
		{
			reference.RemoteItemSiteUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemProgId)]) != null)
		{
			reference.RemoteItemProgId = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemLinkingUrl)]) != null)
		{
			reference.RemoteItemLinkingUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemWebUrl)]) != null)
		{
			reference.RemoteItemWebUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemListUrl)]) != null)
		{
			reference.RemoteItemListUrl = (string)obj;
		}
		if ((obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.RemoteItemListId)]) != null)
		{
			reference.RemoteItemListId = Guid.Parse((string)obj);
		}
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ClickThroughIdKillSwitch, "11/27/2017", "ClickThroughIdKillSwitch") && (obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.ClickThroughId)]) != null)
		{
			reference.ClickThroughId = (string)obj;
		}
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ContentMigrationDateTimeKillSwitch, "11/27/2017", "ContentMigrationDateTimeKillSwitch") && (obj = listItem[ItemReferenceUtil.GetMemberName(() => reference.ContentMigrationDateTime)]) != null)
		{
			reference.ContentMigrationDateTime = (DateTime)obj;
		}
		reference.ResetChangedFields();
		return reference;
	}

	private bool GetFieldValue(SPListItem listItem, string fieldName, out object fieldValue)
	{
		fieldValue = null;
		if (IsFieldAvailable(fieldName) && (fieldValue = listItem[fieldName]) != null)
		{
			return true;
		}
		return false;
	}

	protected override string[] GetFieldNamesForCompositeKey()
	{
		if (!SPKillSwitch.IsActivated(new Guid("{4C55D58B-6D63-4DCF-B65A-CA91305BFDF9}"), "10/10/2017", "Refactor GetFieldNamesForCompositeKey"))
		{
			return CompositeKeyFields;
		}
		return new string[5]
		{
			ItemReferenceUtil.GetMemberName(() => Reference.OwnerTenantId),
			ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemSiteId),
			ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemWebId),
			ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemListId),
			ItemReferenceUtil.GetMemberName(() => Reference.RemoteItemItemId)
		};
	}

	protected override bool IsFieldAvailable(string fieldName)
	{
		if (string.Equals(fieldName, ItemReferenceUtil.GetMemberName(() => Reference.ClickThroughId)) || string.Equals(fieldName, ItemReferenceUtil.GetMemberName(() => Reference.ContentMigrationDateTime)))
		{
			return base.Version >= LatestVersion;
		}
		return base.IsFieldAvailable(fieldName);
	}
}
