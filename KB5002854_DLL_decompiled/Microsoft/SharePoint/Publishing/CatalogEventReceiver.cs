using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class CatalogEventReceiver : SPListEventReceiver
{
	public override void FieldAdded(SPListEventProperties properties)
	{
		((SPListEventReceiver)this).FieldAdded(properties);
		if (properties == null || properties.Field == null || properties.Field.TypeAsString != "TaxonomyFieldType" || properties.List == null || properties.Web == null)
		{
			ULS.SendTraceTag(2152034u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CatalogEventReceiver: Early return from FieldAdded. Not enough information passed in. Either the field info or web info was missing.");
			return;
		}
		PublishingCatalogUtility.GetCatalogConfiguration(properties.List, out var catalogSettings, out var _);
		if (catalogSettings == null)
		{
			ULS.SendTraceTag(2152035u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogEventReceiver: Field {0} Added. Skipping list {1}. List is not a catalog or does not contain defaults.", properties.Field.Title, properties.List.Title);
			return;
		}
		SPField listField = properties.Field;
		List<CatalogTaxonomyFieldSettings> list = null;
		list = ((catalogSettings.TaxonomyFieldMap != null) ? new List<CatalogTaxonomyFieldSettings>(catalogSettings.TaxonomyFieldMap) : new List<CatalogTaxonomyFieldSettings>());
		CatalogTaxonomyFieldSettings catalogTaxonomyFieldSettings = list.Find((CatalogTaxonomyFieldSettings taxFieldSetting) => taxFieldSetting.FieldId == listField.Id);
		if (catalogTaxonomyFieldSettings == null)
		{
			if (!(listField is TaxonomyField taxonomyField))
			{
				ULS.SendTraceTag(2152064u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogEventReceiver:Field {0} passed in was not a managed metadata field.", listField.Title);
				return;
			}
			CatalogTaxonomyFieldSettings catalogTaxonomyFieldSettings2 = new CatalogTaxonomyFieldSettings();
			catalogTaxonomyFieldSettings2.SetTaxonomyFieldProperties(taxonomyField, SearchUtilities.GetFieldManagedPropertyName((SPField)(object)taxonomyField));
			list.Add(catalogTaxonomyFieldSettings2);
			PublishingCatalogUtility.SetCatalogConfiguration(properties.List, catalogSettings.FurlFields, list);
			ULS.SendTraceTag(2152065u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogEventReceiver: Field {0} Added. Catalog {1} taxonomy fields list was updated..", properties.Field.Title, properties.List.Title);
		}
		else
		{
			ULS.SendTraceTag(2152066u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CatalogEventReceiver: Taxonomy fields list was not updated for Catalog {0}. It already knows about field {1}", properties.List.Title, properties.Field.Title);
		}
	}

	public override void FieldDeleted(SPListEventProperties properties)
	{
		((SPListEventReceiver)this).FieldDeleted(properties);
		if (properties == null || string.IsNullOrEmpty(properties.FieldName) || properties.List == null)
		{
			ULS.SendTraceTag(2152067u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CatalogEventReceiver: Early return from FieldAdded. Not enough information passed in. Either the field info or list info was missing.");
		}
		else
		{
			if (!Guid.TryParse(properties.FieldName, out var result))
			{
				return;
			}
			PublishingCatalogUtility.GetCatalogConfiguration(properties.List, out var catalogSettings, out var _);
			if (catalogSettings == null || catalogSettings.TaxonomyFieldMap == null)
			{
				return;
			}
			List<CatalogTaxonomyFieldSettings> list = new List<CatalogTaxonomyFieldSettings>();
			foreach (CatalogTaxonomyFieldSettings item in catalogSettings.TaxonomyFieldMap)
			{
				if (item.FieldId != result)
				{
					list.Add(item);
				}
			}
			PublishingCatalogUtility.SetCatalogConfiguration(properties.List, catalogSettings.FurlFields, list);
			ULS.SendTraceTag(2152068u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogEventREceiver: Field {0} removed. Catalog {1} taxonomy fields list was updated. New configuration {2}", properties.FieldName, properties.List.Title, (string)properties.List.RootFolder.GetProperty((object)"PublishingCatalogSettings"));
		}
	}
}
