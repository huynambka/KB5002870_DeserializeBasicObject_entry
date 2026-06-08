using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CatalogTaxonomyFieldSettings
{
	public string FieldDisplayName { get; set; }

	public string FieldManagedPropertyName { get; set; }

	public Guid FieldId { get; set; }

	public Guid TermSetId { get; set; }

	public bool IsSelected { get; set; }

	public Guid TermStoreId { get; set; }

	public Guid TermId { get; set; }

	internal void SetTaxonomyFieldProperties(TaxonomyField taxFld, string fieldManagedPropertyName)
	{
		if (taxFld != null && !string.IsNullOrEmpty(fieldManagedPropertyName))
		{
			FieldManagedPropertyName = fieldManagedPropertyName;
			FieldDisplayName = ((SPField)taxFld).Title;
			FieldId = ((SPField)taxFld).Id;
			TermStoreId = taxFld.SspId;
			TermSetId = taxFld.TermSetId;
			TermId = taxFld.AnchorId;
		}
	}
}
