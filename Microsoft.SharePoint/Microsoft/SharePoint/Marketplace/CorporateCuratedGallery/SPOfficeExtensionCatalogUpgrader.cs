using System;
using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB0 RID: 7344
	internal class SPOfficeExtensionCatalogUpgrader
	{
		// Token: 0x0601230C RID: 74508 RVA: 0x006FE702 File Offset: 0x006FC902
		internal SPOfficeExtensionCatalogUpgrader(SPList officeExtensionCatalog, SPLog log)
			: this(officeExtensionCatalog, true, log)
		{
		}

		// Token: 0x0601230D RID: 74509 RVA: 0x006FE710 File Offset: 0x006FC910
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
				this.log.ErrorTag(2474080U, "List {0} was not created from the Office Extension Catalog list template", new object[] { officeExtensionCatalog.Title });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_ListMustBeOfficeExtensionCatalog", new object[0]));
			}
			this.officeExtensionCatalog = officeExtensionCatalog;
		}

		// Token: 0x0601230E RID: 74510 RVA: 0x006FE7A4 File Offset: 0x006FC9A4
		internal void EnsureFieldsAndViews()
		{
			string[] array = new string[]
			{
				"DocIcon", "LinkFilename", "OEID", "OETitle", "OEVersion", "OEType", "OEDefaultLocale", "OEDefaultWidth", "OEDefaultHeight", "OERevoked",
				"OEIDIssuer"
			};
			string[] array2 = new string[] { "DocIcon", "OETitle", "LinkFilename", "OEVersion", "Edit", "OEID", "OEType", "OEDefaultLocale", "OERevoked", "Modified" };
			SPCorporateCuratedGalleryHelper.UpdateViewFields(this.officeExtensionCatalog, 1, array, array2, this.log);
		}

		// Token: 0x0601230F RID: 74511 RVA: 0x006FE884 File Offset: 0x006FCA84
		internal void EnsureIsValidFieldInViews()
		{
			SPCorporateCuratedGalleryHelper.UpdateViewFields(this.officeExtensionCatalog, 1, new string[0], new string[] { "OEIsValid" }, this.log);
		}

		// Token: 0x0400BD25 RID: 48421
		private SPList officeExtensionCatalog;

		// Token: 0x0400BD26 RID: 48422
		private SPLog log;
	}
}
