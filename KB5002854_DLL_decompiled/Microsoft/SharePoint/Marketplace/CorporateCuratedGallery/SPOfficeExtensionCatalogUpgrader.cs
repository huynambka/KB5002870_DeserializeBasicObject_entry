using System;
using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPOfficeExtensionCatalogUpgrader
{
	private SPList officeExtensionCatalog;

	private SPLog log;

	internal SPOfficeExtensionCatalogUpgrader(SPList officeExtensionCatalog, SPLog log)
		: this(officeExtensionCatalog, validateListTemplate: true, log)
	{
	}

	internal SPOfficeExtensionCatalogUpgrader(SPList officeExtensionCatalog, bool validateListTemplate, SPLog log)
	{
		if (officeExtensionCatalog == null)
		{
			throw new ArgumentNullException("officeExtensionCatalog");
		}
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		this.log = log;
		if (validateListTemplate && officeExtensionCatalog.TemplateFeatureId != GuidConstants.OfficeExtensionCatalogFeatureID)
		{
			this.log.ErrorTag(2474080u, "List {0} was not created from the Office Extension Catalog list template", officeExtensionCatalog.Title);
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_ListMustBeOfficeExtensionCatalog"));
		}
		this.officeExtensionCatalog = officeExtensionCatalog;
	}

	internal void EnsureFieldsAndViews()
	{
		string[] viewFieldsToBeRemoved = new string[11]
		{
			"DocIcon", "LinkFilename", "OEID", "OETitle", "OEVersion", "OEType", "OEDefaultLocale", "OEDefaultWidth", "OEDefaultHeight", "OERevoked",
			"OEIDIssuer"
		};
		string[] viewFieldsToBeAdded = new string[10] { "DocIcon", "OETitle", "LinkFilename", "OEVersion", "Edit", "OEID", "OEType", "OEDefaultLocale", "OERevoked", "Modified" };
		SPCorporateCuratedGalleryHelper.UpdateViewFields(officeExtensionCatalog, 1, viewFieldsToBeRemoved, viewFieldsToBeAdded, log);
	}

	internal void EnsureIsValidFieldInViews()
	{
		SPCorporateCuratedGalleryHelper.UpdateViewFields(officeExtensionCatalog, 1, new string[0], new string[1] { "OEIsValid" }, log);
	}
}
