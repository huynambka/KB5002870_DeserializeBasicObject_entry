using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BE8 RID: 7144
	internal class SPIRReference : SPIRStorageBase<IRReference>
	{
		// Token: 0x06011BD8 RID: 72664 RVA: 0x006DB9E3 File Offset: 0x006D9BE3
		internal SPIRReference(SPWeb web)
			: base(web)
		{
			this.web = web;
		}

		// Token: 0x06011BD9 RID: 72665 RVA: 0x006DB9F4 File Offset: 0x006D9BF4
		protected override void Init()
		{
			base.KeyOfListId = SPIRReference.ListIdKey;
			base.CompositeKeyFieldName = "CompositeKey";
			base.UniqueIdFieldName = ItemReferenceUtil.GetMemberName<Guid>(() => new IRReference().ReferenceId);
			base.ListTemplateType = SPListTemplateType.ItemReferenceReference;
			base.ListName = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceList_ListName", new object[0]);
			base.ListDescription = SPResource.GetString(CultureInfo.CurrentCulture, "IR_ReferenceList_ListDescription", new object[0]);
			this.indicesDict.Add(SPIRReference.ReferenceFieldId, true);
		}

		// Token: 0x06011BDA RID: 72666 RVA: 0x006DBAB8 File Offset: 0x006D9CB8
		protected override SPQuery BuildBasicQuery(string sortFieldName, bool isAscendingSort, bool isHidden, bool allowExternal, bool allowInaccessible)
		{
			SPQuery spquery = new SPQuery();
			spquery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			string[] array = new List<string>
			{
				SPIRReference.BuildHiddenClause(isHidden),
				this.BuildExternalClause(allowExternal),
				SPIRReference.BuildInaccessibleClause(allowInaccessible)
			}.Where<string>((string c) => !string.IsNullOrEmpty(c)).ToArray<string>();
			spquery.Query = SPIRReference.BuildAddClauses(array, array.Length - 1, true);
			string text = SPIRReference.BuildOrderByClause(sortFieldName, isAscendingSort);
			if (!string.IsNullOrEmpty(text))
			{
				SPQuery spquery2 = spquery;
				spquery2.Query += text;
			}
			spquery.DatesInUtc = true;
			return spquery;
		}

		// Token: 0x06011BDB RID: 72667 RVA: 0x006DBB68 File Offset: 0x006D9D68
		private static string BuildHiddenClause(bool isHidden)
		{
			string text = string.Empty;
			if (!isHidden)
			{
				text = "<Neq> <FieldRef Name = 'SWMHidden' /> <Value Type = 'Boolean'>1</Value> </Neq>";
			}
			else
			{
				text = "<Eq> <FieldRef Name = 'SWMHidden' /> <Value Type = 'Boolean'>1</Value> </Eq>";
			}
			return text;
		}

		// Token: 0x06011BDC RID: 72668 RVA: 0x006DBB90 File Offset: 0x006D9D90
		private string BuildExternalClause(bool allowExternal)
		{
			string text = string.Empty;
			if (!allowExternal && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ItemReferenceExternalSharing))
			{
				Guid currentTenantID = this.GetCurrentTenantID();
				string text2 = "\r\n                    <And>\r\n                        <Eq> \r\n                            <FieldRef Name = 'OwnerTenantId' />\r\n                            <Value Type = 'GUID'>{0}</Value>\r\n                        </Eq>\r\n                        <Neq> \r\n                            <FieldRef Name = 'OwnerTenantId' />\r\n                            <Value Type = 'GUID'>{1}</Value>\r\n                        </Neq>\r\n                    </And>";
				text = string.Format(CultureInfo.InvariantCulture, text2, new object[]
				{
					currentTenantID,
					Guid.Empty
				});
			}
			return text;
		}

		// Token: 0x06011BDD RID: 72669 RVA: 0x006DBBF8 File Offset: 0x006D9DF8
		private static string BuildInaccessibleClause(bool allowInaccessible)
		{
			string text = string.Empty;
			if (!allowInaccessible)
			{
				text = "<Neq> <FieldRef Name = 'Inaccessible' /> <Value Type = 'Boolean'>1</Value> </Neq>";
			}
			return text;
		}

		// Token: 0x06011BDE RID: 72670 RVA: 0x006DBC18 File Offset: 0x006D9E18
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
				stringBuilder.AppendLine(SPIRReference.BuildAddClauses(clauses, lastIndex - 1, false));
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

		// Token: 0x06011BDF RID: 72671 RVA: 0x006DBCA8 File Offset: 0x006D9EA8
		private static string BuildOrderByClause(string sortFieldName, bool isAscendingSort)
		{
			string text = string.Empty;
			if (sortFieldName != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "<OrderBy> <FieldRef Name = '{0}' Ascending = '{1}' /> </OrderBy>", new object[]
				{
					sortFieldName,
					isAscendingSort.ToString()
				});
			}
			return text;
		}

		// Token: 0x06011BE0 RID: 72672 RVA: 0x006DBCE8 File Offset: 0x006D9EE8
		private Guid GetCurrentTenantID()
		{
			Guid guid = Guid.Empty;
			try
			{
				if (this.web.Site.SiteSubscription != null)
				{
					guid = this.web.Site.SiteSubscription.Id;
				}
				else
				{
					ULS.SendTraceTag(23632098U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "No site subscription");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23632099U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot get the tenant id of the current tenant. Error: {0}", new object[] { ex });
			}
			return guid;
		}

		// Token: 0x06011BE1 RID: 72673 RVA: 0x006DBD80 File Offset: 0x006D9F80
		protected override IRReference ConvertToT(SPListItem listItem)
		{
			if (listItem == null)
			{
				return null;
			}
			object obj = null;
			IRReference reference = new IRReference();
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.ReferenceId)]) != null)
			{
				reference.ReferenceId = Guid.Parse((string)obj);
			}
			reference.Title = (string)listItem[SPBuiltInFieldId.Title];
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<bool>(() => reference.Inaccessible)]) != null)
			{
				reference.Inaccessible = (bool)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.InaccessibleDateTime)]) != null)
			{
				reference.InaccessibleDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.LastSyncDateTime)]) != null)
			{
				reference.LastSyncDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.OwnerTenantId)]) != null)
			{
				reference.OwnerTenantId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.OwnerTenantName)]) != null)
			{
				reference.OwnerTenantName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.OwnerID)]) != null)
			{
				reference.OwnerID = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.OwnerDisplayName)]) != null)
			{
				reference.OwnerDisplayName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.OwnerSipAddress)]) != null)
			{
				reference.OwnerSipAddress = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemSiteId)]) != null)
			{
				reference.RemoteItemSiteId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemWebId)]) != null)
			{
				reference.RemoteItemWebId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.RemoteItemItemId)]) != null)
			{
				reference.RemoteItemItemId = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemFileType)]) != null)
			{
				reference.RemoteItemFileType = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemFileSystemObjectType)]) != null)
			{
				reference.RemoteItemFileSystemObjectType = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<double>(() => reference.RemoteItemSize)]) != null)
			{
				reference.RemoteItemSize = (double)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemCreatorTenantId)]) != null)
			{
				reference.RemoteItemCreatorTenantId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemCreatorTenantName)]) != null)
			{
				reference.RemoteItemCreatorTenantName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemCreatorID)]) != null)
			{
				reference.RemoteItemCreatorID = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemCreatorDisplayName)]) != null)
			{
				reference.RemoteItemCreatorDisplayName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemCreatorSipAddress)]) != null)
			{
				reference.RemoteItemCreatorSipAddress = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.RemoteItemCreatedDateTime)]) != null)
			{
				reference.RemoteItemCreatedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemModifierTenantId)]) != null)
			{
				reference.RemoteItemModifierTenantId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemModifierTenantName)]) != null)
			{
				reference.RemoteItemModifierTenantName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemModifierID)]) != null)
			{
				reference.RemoteItemModifierID = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemModifierDisplayName)]) != null)
			{
				reference.RemoteItemModifierDisplayName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemModifierSipAddress)]) != null)
			{
				reference.RemoteItemModifierSipAddress = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.RemoteItemModifiedDateTime)]) != null)
			{
				reference.RemoteItemModifiedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.RemoteItemLastAccessedDateTime)]) != null)
			{
				reference.RemoteItemLastAccessedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemParentUniqueId)]) != null)
			{
				reference.RemoteItemParentUniqueId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemWebTemplate)]) != null)
			{
				reference.RemoteItemWebTemplate = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.RemoteItemWebTemplateId)]) != null)
			{
				reference.RemoteItemWebTemplateId = (int)obj;
			}
			else
			{
				reference.RemoteItemWebTemplateId = -1;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.ChildCount)]) != null)
			{
				reference.ChildCount = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.CoverID)]) != null)
			{
				reference.CoverID = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.Hashes)]) != null)
			{
				reference.Hashes = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.MimeType)]) != null)
			{
				reference.MimeType = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.SWMSharedByTenantId)]) != null)
			{
				reference.SWMSharedByTenantId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.SWMSharedByTenantName)]) != null)
			{
				reference.SWMSharedByTenantName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.SWMSharedById)]) != null)
			{
				reference.SWMSharedById = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.SWMSharedByDisplayName)]) != null)
			{
				reference.SWMSharedByDisplayName = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.SWMSharedBySipAddress)]) != null)
			{
				reference.SWMSharedBySipAddress = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.SWMSharedByDateTime)]) != null)
			{
				reference.SWMSharedByDateTime = (DateTime)obj;
			}
			if (this.GetFieldValue(listItem, ItemReferenceUtil.GetMemberName<string>(() => reference.SWMSharingInitiatorId), out obj))
			{
				reference.SWMSharingInitiatorId = (string)obj;
			}
			if (this.GetFieldValue(listItem, ItemReferenceUtil.GetMemberName<string>(() => reference.SWMSharingInitiatorDisplayName), out obj))
			{
				reference.SWMSharingInitiatorDisplayName = (string)obj;
			}
			if (this.GetFieldValue(listItem, ItemReferenceUtil.GetMemberName<string>(() => reference.SWMSharingInitiatorSipAddress), out obj))
			{
				reference.SWMSharingInitiatorSipAddress = (string)obj;
			}
			if (this.GetFieldValue(listItem, ItemReferenceUtil.GetMemberName<DateTime>(() => reference.SWMSharingInitiatedDateTime), out obj))
			{
				reference.SWMSharingInitiatedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<bool>(() => reference.SWMHidden)]) != null)
			{
				reference.SWMHidden = (bool)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.SWMRole)]) != null)
			{
				reference.SWMRole = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.SWMLastModifiedDateTime)]) != null)
			{
				reference.SWMLastModifiedDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.VideoBitrate)]) != null)
			{
				reference.VideoBitrate = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.VideoDuration)]) != null)
			{
				reference.VideoDuration = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.VideoHeight)]) != null)
			{
				reference.VideoHeight = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.VideoWidth)]) != null)
			{
				reference.VideoWidth = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.PhotoHeight)]) != null)
			{
				reference.PhotoHeight = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.PhotoWidth)]) != null)
			{
				reference.PhotoWidth = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.PhotoTakenDateTime)]) != null)
			{
				reference.PhotoTakenDateTime = (DateTime)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.PhotoCameraMake)]) != null)
			{
				reference.PhotoCameraMake = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.PhotoCameraModel)]) != null)
			{
				reference.PhotoCameraModel = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<double>(() => reference.PhotoFNumber)]) != null)
			{
				reference.PhotoFNumber = (double)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<double>(() => reference.PhotoExposureDenominator)]) != null)
			{
				reference.PhotoExposureDenominator = (double)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<double>(() => reference.PhotoExposureNumerator)]) != null)
			{
				reference.PhotoExposureNumerator = (double)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<double>(() => reference.PhotoFocalLength)]) != null)
			{
				reference.PhotoFocalLength = (double)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.PhotoISO)]) != null)
			{
				reference.PhotoISO = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioAlbum)]) != null)
			{
				reference.AudioAlbum = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioAlbumArtist)]) != null)
			{
				reference.AudioAlbumArtist = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioArtist)]) != null)
			{
				reference.AudioArtist = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioBitrate)]) != null)
			{
				reference.AudioBitrate = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioComposers)]) != null)
			{
				reference.AudioComposers = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioCopyright)]) != null)
			{
				reference.AudioCopyright = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.AudioDisc)]) != null)
			{
				reference.AudioDisc = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.AudioDiscCount)]) != null)
			{
				reference.AudioDiscCount = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.AudioDuration)]) != null)
			{
				reference.AudioDuration = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioGenre)]) != null)
			{
				reference.AudioGenre = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<bool>(() => reference.AudioHasDrm)]) != null)
			{
				reference.AudioHasDrm = (bool)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<bool>(() => reference.AudioIsVariableBitrate)]) != null)
			{
				reference.AudioIsVariableBitrate = (bool)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.AudioTitle)]) != null)
			{
				reference.AudioTitle = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.AudioTrack)]) != null)
			{
				reference.AudioTrack = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.AudioTrackCount)]) != null)
			{
				reference.AudioTrackCount = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<int>(() => reference.AudioYear)]) != null)
			{
				reference.AudioYear = (int)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemItemUniqueId)]) != null)
			{
				reference.RemoteItemItemUniqueId = Guid.Parse((string)obj);
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRelativeUrl)]) != null)
			{
				reference.RemoteItemServerRelativeUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemPath)]) != null)
			{
				reference.RemoteItemPath = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemParentListViewUrl)]) != null)
			{
				reference.RemoteItemParentListViewUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRedirectedUrl)]) != null)
			{
				reference.RemoteItemServerRedirectedUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRedirectedEmbedUrl)]) != null)
			{
				reference.RemoteItemServerRedirectedEmbedUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemServerRedirectedPreviewUrl)]) != null)
			{
				reference.RemoteItemServerRedirectedPreviewUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemSiteUrl)]) != null)
			{
				reference.RemoteItemSiteUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemProgId)]) != null)
			{
				reference.RemoteItemProgId = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemLinkingUrl)]) != null)
			{
				reference.RemoteItemLinkingUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemWebUrl)]) != null)
			{
				reference.RemoteItemWebUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.RemoteItemListUrl)]) != null)
			{
				reference.RemoteItemListUrl = (string)obj;
			}
			if ((obj = listItem[ItemReferenceUtil.GetMemberName<Guid>(() => reference.RemoteItemListId)]) != null)
			{
				reference.RemoteItemListId = Guid.Parse((string)obj);
			}
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ClickThroughIdKillSwitch, "11/27/2017", "ClickThroughIdKillSwitch") && (obj = listItem[ItemReferenceUtil.GetMemberName<string>(() => reference.ClickThroughId)]) != null)
			{
				reference.ClickThroughId = (string)obj;
			}
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.ContentMigrationDateTimeKillSwitch, "11/27/2017", "ContentMigrationDateTimeKillSwitch") && (obj = listItem[ItemReferenceUtil.GetMemberName<DateTime>(() => reference.ContentMigrationDateTime)]) != null)
			{
				reference.ContentMigrationDateTime = (DateTime)obj;
			}
			reference.ResetChangedFields();
			return reference;
		}

		// Token: 0x06011BE2 RID: 72674 RVA: 0x006DDCC8 File Offset: 0x006DBEC8
		private bool GetFieldValue(SPListItem listItem, string fieldName, out object fieldValue)
		{
			fieldValue = null;
			if (this.IsFieldAvailable(fieldName))
			{
				object obj;
				fieldValue = (obj = listItem[fieldName]);
				if (obj != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06011BE3 RID: 72675 RVA: 0x006DDCF4 File Offset: 0x006DBEF4
		protected override string[] GetFieldNamesForCompositeKey()
		{
			if (!SPKillSwitch.IsActivated(new Guid("{4C55D58B-6D63-4DCF-B65A-CA91305BFDF9}"), "10/10/2017", "Refactor GetFieldNamesForCompositeKey"))
			{
				return SPIRReference.CompositeKeyFields;
			}
			return new string[]
			{
				ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.OwnerTenantId),
				ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.RemoteItemSiteId),
				ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.RemoteItemWebId),
				ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.RemoteItemListId),
				ItemReferenceUtil.GetMemberName<int>(() => SPIRReference.Reference.RemoteItemItemId)
			};
		}

		// Token: 0x06011BE4 RID: 72676 RVA: 0x006DDE40 File Offset: 0x006DC040
		protected override bool IsFieldAvailable(string fieldName)
		{
			if (string.Equals(fieldName, ItemReferenceUtil.GetMemberName<string>(() => SPIRReference.Reference.ClickThroughId)) || string.Equals(fieldName, ItemReferenceUtil.GetMemberName<DateTime>(() => SPIRReference.Reference.ContentMigrationDateTime)))
			{
				return base.Version >= SPIRReference.LatestVersion;
			}
			return base.IsFieldAvailable(fieldName);
		}

		// Token: 0x0400BA05 RID: 47621
		internal static Guid ReferenceFieldId = new Guid("E3547D6C-406A-487D-B5A1-B7D25A83B490");

		// Token: 0x0400BA06 RID: 47622
		internal static string ListIdKey = "_VTI_IR_REFERENCE_LISTID";

		// Token: 0x0400BA07 RID: 47623
		internal static Version LatestVersion = new Version(16, 0, 0, 4);

		// Token: 0x0400BA08 RID: 47624
		private static readonly IRReference Reference = new IRReference();

		// Token: 0x0400BA09 RID: 47625
		internal static readonly string[] CompositeKeyFields = new string[]
		{
			ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.OwnerTenantId),
			ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.RemoteItemSiteId),
			ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.RemoteItemWebId),
			ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.RemoteItemListId),
			ItemReferenceUtil.GetMemberName<int>(() => SPIRReference.Reference.RemoteItemItemId)
		};

		// Token: 0x0400BA0A RID: 47626
		internal static readonly string IdField = ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.ReferenceId);

		// Token: 0x0400BA0B RID: 47627
		internal static readonly string RemoteItemUniqueIdField = ItemReferenceUtil.GetMemberName<Guid>(() => SPIRReference.Reference.RemoteItemItemUniqueId);

		// Token: 0x0400BA0C RID: 47628
		private SPWeb web;
	}
}
