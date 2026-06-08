using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPOfficeExtensionCatalogEventReceiver : SPItemEventReceiver
{
	public override void ItemAdding(SPItemEventProperties properties)
	{
		base.ItemAdding(properties);
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		base.ItemAdded(properties);
		HandleItemAddedOrUpdated(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		base.ItemUpdating(properties);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		base.ItemUpdated(properties);
		HandleItemAddedOrUpdated(properties);
	}

	internal static void PromoteProperties(SPListItem item)
	{
		using Stream stream = item.File.OpenBinaryStream();
		SPOfficeExtensionManifestBase sPOfficeExtensionManifestBase = ((!SPOfficeExtensionManifest1_1.IsOwnVersion(stream)) ? ((SPOfficeExtensionManifestBase)new SPOfficeExtensionManifest(stream)) : ((SPOfficeExtensionManifestBase)new SPOfficeExtensionManifest1_1(stream)));
		item[GuidConstants.OfficeExtensionIDFieldID] = sPOfficeExtensionManifestBase.ID;
		item[GuidConstants.OfficeExtensionAlternateIdFieldID] = sPOfficeExtensionManifestBase.AlternateId;
		item[GuidConstants.OfficeExtensionTitleFieldID] = sPOfficeExtensionManifestBase.Title;
		item[GuidConstants.OfficeExtensionTitleXMLFieldID] = sPOfficeExtensionManifestBase.TitleXML;
		item[GuidConstants.OfficeExtensionTypeFieldID] = sPOfficeExtensionManifestBase.Type;
		item[GuidConstants.OfficeExtensionIconURLFieldID] = sPOfficeExtensionManifestBase.IconURL;
		item[GuidConstants.OfficeExtensionIconURLXMLFieldID] = sPOfficeExtensionManifestBase.IconURLXML;
		item[GuidConstants.OfficeExtensionVersionFieldID] = sPOfficeExtensionManifestBase.VersionString;
		item[GuidConstants.OfficeExtensionDescriptionFieldID] = sPOfficeExtensionManifestBase.Description;
		item[GuidConstants.OfficeExtensionDescriptionXMLFieldID] = sPOfficeExtensionManifestBase.DescriptionXML;
		item[GuidConstants.OfficeExtensionDefaultLocaleFieldID] = sPOfficeExtensionManifestBase.DefaultLocale;
		item[GuidConstants.OfficeExtensionRequestedWidthFieldID] = sPOfficeExtensionManifestBase.RequestedWidth;
		item[GuidConstants.OfficeExtensionRequestedHeightFieldID] = sPOfficeExtensionManifestBase.RequestedHeight;
		item[GuidConstants.OfficeExtensionCapabilitiesXMLFieldID] = sPOfficeExtensionManifestBase.CapabilitiesXML;
		item[GuidConstants.OfficeExtensionProviderNameFieldID] = sPOfficeExtensionManifestBase.ProviderName;
		item[GuidConstants.OfficeExtensionTargetLanguagesXMLFieldID] = sPOfficeExtensionManifestBase.TargetLanguagesXML;
	}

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
			string a = listItem[GuidConstants.OfficeExtensionManifestHashFieldID] as string;
			if (!string.Equals(a, text2, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(2097416u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Agave manifest '{0}' has been changed. Promoting properties from the manifest.", text);
				PromoteProperties(listItem);
				listItem[GuidConstants.OfficeExtensionManifestHashFieldID] = text2;
				listItem[GuidConstants.OfficeExtensionIsValidFieldID] = true;
				base.EventFiringEnabled = false;
				listItem.SystemUpdate();
				ULS.SendTraceTag(2097417u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully promoted properties from agave manifest '{0}'.", text);
			}
			else
			{
				ULS.SendTraceTag(2097418u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Agave manifest '{0}' is not changed. Skip property promotion.", text);
			}
		}
		catch (Exception ex)
		{
			if (ex is XmlException || ex is XmlSchemaValidationException)
			{
				ULS.SendTraceTag(1442576u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Agave manifest '{0}': {1}", text, ex.Message);
				return;
			}
			ULS.SendTraceTag(2097419u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Failed to promote properties from Agave manifest '{0}': {1}", text, ex.Message);
			throw;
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
