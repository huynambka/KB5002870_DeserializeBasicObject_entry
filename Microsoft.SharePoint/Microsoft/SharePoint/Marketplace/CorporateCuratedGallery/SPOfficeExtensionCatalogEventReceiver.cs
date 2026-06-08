using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA2 RID: 7330
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPOfficeExtensionCatalogEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06012282 RID: 74370 RVA: 0x006FAE93 File Offset: 0x006F9093
		public override void ItemAdding(SPItemEventProperties properties)
		{
			base.ItemAdding(properties);
		}

		// Token: 0x06012283 RID: 74371 RVA: 0x006FAE9C File Offset: 0x006F909C
		public override void ItemAdded(SPItemEventProperties properties)
		{
			base.ItemAdded(properties);
			this.HandleItemAddedOrUpdated(properties);
		}

		// Token: 0x06012284 RID: 74372 RVA: 0x006FAEAC File Offset: 0x006F90AC
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			base.ItemUpdating(properties);
		}

		// Token: 0x06012285 RID: 74373 RVA: 0x006FAEB5 File Offset: 0x006F90B5
		public override void ItemUpdated(SPItemEventProperties properties)
		{
			base.ItemUpdated(properties);
			this.HandleItemAddedOrUpdated(properties);
		}

		// Token: 0x06012286 RID: 74374 RVA: 0x006FAEC8 File Offset: 0x006F90C8
		internal static void PromoteProperties(SPListItem item)
		{
			using (Stream stream = item.File.OpenBinaryStream())
			{
				SPOfficeExtensionManifestBase spofficeExtensionManifestBase;
				if (SPOfficeExtensionManifest1_1.IsOwnVersion(stream))
				{
					spofficeExtensionManifestBase = new SPOfficeExtensionManifest1_1(stream);
				}
				else
				{
					spofficeExtensionManifestBase = new SPOfficeExtensionManifest(stream);
				}
				item[GuidConstants.OfficeExtensionIDFieldID] = spofficeExtensionManifestBase.ID;
				item[GuidConstants.OfficeExtensionAlternateIdFieldID] = spofficeExtensionManifestBase.AlternateId;
				item[GuidConstants.OfficeExtensionTitleFieldID] = spofficeExtensionManifestBase.Title;
				item[GuidConstants.OfficeExtensionTitleXMLFieldID] = spofficeExtensionManifestBase.TitleXML;
				item[GuidConstants.OfficeExtensionTypeFieldID] = spofficeExtensionManifestBase.Type;
				item[GuidConstants.OfficeExtensionIconURLFieldID] = spofficeExtensionManifestBase.IconURL;
				item[GuidConstants.OfficeExtensionIconURLXMLFieldID] = spofficeExtensionManifestBase.IconURLXML;
				item[GuidConstants.OfficeExtensionVersionFieldID] = spofficeExtensionManifestBase.VersionString;
				item[GuidConstants.OfficeExtensionDescriptionFieldID] = spofficeExtensionManifestBase.Description;
				item[GuidConstants.OfficeExtensionDescriptionXMLFieldID] = spofficeExtensionManifestBase.DescriptionXML;
				item[GuidConstants.OfficeExtensionDefaultLocaleFieldID] = spofficeExtensionManifestBase.DefaultLocale;
				item[GuidConstants.OfficeExtensionRequestedWidthFieldID] = spofficeExtensionManifestBase.RequestedWidth;
				item[GuidConstants.OfficeExtensionRequestedHeightFieldID] = spofficeExtensionManifestBase.RequestedHeight;
				item[GuidConstants.OfficeExtensionCapabilitiesXMLFieldID] = spofficeExtensionManifestBase.CapabilitiesXML;
				item[GuidConstants.OfficeExtensionProviderNameFieldID] = spofficeExtensionManifestBase.ProviderName;
				item[GuidConstants.OfficeExtensionTargetLanguagesXMLFieldID] = spofficeExtensionManifestBase.TargetLanguagesXML;
			}
		}

		// Token: 0x06012287 RID: 74375 RVA: 0x006FB03C File Offset: 0x006F923C
		internal void HandleItemAddedOrUpdated(SPItemEventProperties properties)
		{
			SPListItem listItem = properties.ListItem;
			bool eventFiringEnabled = base.EventFiringEnabled;
			string text = string.Empty;
			try
			{
				string text2 = null;
				text = SPResourcePath.GetDecodedUrlOrDefault(listItem.File.Path);
				using (Stream stream = listItem.File.OpenBinaryStream())
				{
					text2 = SPCorporateCuratedGalleryHelper.CalculateHash(stream);
				}
				string text3 = listItem[GuidConstants.OfficeExtensionManifestHashFieldID] as string;
				if (!string.Equals(text3, text2, StringComparison.Ordinal))
				{
					ULS.SendTraceTag(2097416U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Agave manifest '{0}' has been changed. Promoting properties from the manifest.", new object[] { text });
					SPOfficeExtensionCatalogEventReceiver.PromoteProperties(listItem);
					listItem[GuidConstants.OfficeExtensionManifestHashFieldID] = text2;
					listItem[GuidConstants.OfficeExtensionIsValidFieldID] = true;
					base.EventFiringEnabled = false;
					listItem.SystemUpdate();
					ULS.SendTraceTag(2097417U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully promoted properties from agave manifest '{0}'.", new object[] { text });
				}
				else
				{
					ULS.SendTraceTag(2097418U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Agave manifest '{0}' is not changed. Skip property promotion.", new object[] { text });
				}
			}
			catch (Exception ex)
			{
				if (!(ex is XmlException) && !(ex is XmlSchemaValidationException))
				{
					ULS.SendTraceTag(2097419U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Failed to promote properties from Agave manifest '{0}': {1}", new object[] { text, ex.Message });
					throw;
				}
				ULS.SendTraceTag(1442576U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Agave manifest '{0}': {1}", new object[] { text, ex.Message });
			}
			finally
			{
				if (base.EventFiringEnabled != eventFiringEnabled)
				{
					base.EventFiringEnabled = eventFiringEnabled;
				}
			}
		}
	}
}
