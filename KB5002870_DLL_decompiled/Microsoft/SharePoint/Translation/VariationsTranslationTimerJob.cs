using System;
using System.Collections.Generic;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class VariationsTranslationTimerJob : Microsoft.Office.TranslationServices.VariationsTranslationTimerJob.IVariationsTranslationTimerJob
{
	public void ExportItems(SPList list, IEnumerable<int> itemIds, IEnumerable<string> addressesToEmail)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		CommonUtilities.ConfirmNotNull((object)itemIds, "itemIds");
		foreach (int itemId in itemIds)
		{
			if (itemId <= 0)
			{
				throw new ArgumentOutOfRangeException("itemIds");
			}
		}
		if (addressesToEmail != null)
		{
			foreach (string item in addressesToEmail)
			{
				CommonUtilities.ValidateEmailAddresses(item);
			}
		}
		List<string> emailContacts = ((addressesToEmail != null) ? new List<string>(addressesToEmail) : null);
		TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(list.ParentWeb.Site);
		TranslatableWeb translatableWeb = TranslatableWeb.GetTranslatableWeb(list.ParentWeb, translatableSite);
		TranslatableList translatableList = TranslatableList.GetTranslatableList(list, translatableWeb);
		translatableList.RequireVendorTranslationEnabled();
		TranslationExportTimerJobDefinition.EnqueueExplicitWorkItem(emailContacts, TranslationType.Vendor, translatableWeb.SiteSourceCulture, translatableWeb.VendorTranslationLanguage, list, new List<int>(itemIds));
	}

	public void ExportItemsRequiringTranslation(SPList list, IEnumerable<string> addressesToEmail)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		if (addressesToEmail != null)
		{
			foreach (string item in addressesToEmail)
			{
				CommonUtilities.ValidateEmailAddresses(item);
			}
		}
		List<string> emailContacts = ((addressesToEmail != null) ? new List<string>(addressesToEmail) : null);
		TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(list.ParentWeb.Site);
		TranslatableWeb translatableWeb = TranslatableWeb.GetTranslatableWeb(list.ParentWeb, translatableSite);
		TranslatableList translatableList = TranslatableList.GetTranslatableList(list, translatableWeb);
		translatableList.RequireVendorTranslationEnabled();
		TranslationExportTimerJobDefinition.EnqueueInferWorkItem(emailContacts, TranslationType.Vendor, translatableWeb.SiteSourceCulture, translatableWeb.VendorTranslationLanguage, list);
	}

	public void MachineTranslateItems(SPList list, IEnumerable<int> itemIds, IEnumerable<string> addressesToEmail)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		CommonUtilities.ConfirmNotNull((object)itemIds, "itemIds");
		foreach (int itemId in itemIds)
		{
			if (itemId <= 0)
			{
				throw new ArgumentOutOfRangeException("itemIds");
			}
		}
		if (addressesToEmail != null)
		{
			foreach (string item in addressesToEmail)
			{
				CommonUtilities.ValidateEmailAddresses(item);
			}
		}
		List<string> emailContacts = ((addressesToEmail != null) ? new List<string>(addressesToEmail) : null);
		TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(list.ParentWeb.Site);
		TranslatableWeb translatableWeb = TranslatableWeb.GetTranslatableWeb(list.ParentWeb, translatableSite);
		TranslatableList translatableList = TranslatableList.GetTranslatableList(list, translatableWeb);
		translatableList.RequireMachineTranslationEnabled();
		TranslationExportTimerJobDefinition.EnqueueExplicitWorkItem(emailContacts, TranslationType.Machine, translatableWeb.SiteSourceCulture, translatableWeb.MachineTranslationLanguage, list, new List<int>(itemIds));
	}

	public void MachineTranslateItemsRequiringTranslation(SPList list, IEnumerable<string> addressesToEmail)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		if (addressesToEmail != null)
		{
			foreach (string item in addressesToEmail)
			{
				CommonUtilities.ValidateEmailAddresses(item);
			}
		}
		List<string> emailContacts = ((addressesToEmail != null) ? new List<string>(addressesToEmail) : null);
		TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(list.ParentWeb.Site);
		TranslatableWeb translatableWeb = TranslatableWeb.GetTranslatableWeb(list.ParentWeb, translatableSite);
		TranslatableList translatableList = TranslatableList.GetTranslatableList(list, translatableWeb);
		translatableList.RequireMachineTranslationEnabled();
		TranslationExportTimerJobDefinition.EnqueueInferWorkItem(emailContacts, TranslationType.Machine, translatableWeb.SiteSourceCulture, translatableWeb.MachineTranslationLanguage, list);
	}

	public void ImportTranslationPackage(string translatorName, SPWeb targetWeb, int packageId, IEnumerable<string> addressesToEmail)
	{
		CommonUtilities.ConfirmNotNull((object)targetWeb, "targetWeb");
		if (packageId <= 0)
		{
			throw new ArgumentOutOfRangeException("packageId");
		}
		if (addressesToEmail != null)
		{
			foreach (string item in addressesToEmail)
			{
				CommonUtilities.ValidateEmailAddresses(item);
			}
		}
		List<string> emailContacts = ((addressesToEmail != null) ? new List<string>(addressesToEmail) : null);
		TranslationImportTimerJobDefinition.EnqueueWorkItem(emailContacts, translatorName, targetWeb.Site, targetWeb, new List<int>(new int[1] { packageId }));
	}
}
