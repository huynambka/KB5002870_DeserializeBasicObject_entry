using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

public class AlternateUrlCollectionSelector : PersistedObjectContextSelector<SPAlternateUrlCollection>
{
	protected override string NavigateUrl => "/_admin/SelectAlternateUrlCollection.aspx";

	protected override string TypeName => SPResource.GetString("AlternateUrlCollectionTypeName", new object[0]);

	protected override string Key => "CollectionId";

	public AlternateUrlCollectionSelector()
	{
		((ContextSelector<SPAlternateUrlCollection>)(object)this).DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight", new object[0]), NumberFormatInfo.InvariantInfo);
		((ContextSelector<SPAlternateUrlCollection>)(object)this).DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth", new object[0]), NumberFormatInfo.InvariantInfo);
	}
}
