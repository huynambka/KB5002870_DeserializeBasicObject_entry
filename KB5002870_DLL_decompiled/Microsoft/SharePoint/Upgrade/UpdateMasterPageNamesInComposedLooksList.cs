using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.29.0")]
internal class UpdateMasterPageNamesInComposedLooksList : SPWebWssAction
{
	private SPList m_composedLooksList;

	public override string Description => "Upgrade action that updates the composed looks list with new master page file names.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458708u, "Get composed looks list");
		m_composedLooksList = Web.GetCatalog(SPListTemplateType.DesignCatalog);
		if (m_composedLooksList != null)
		{
			ReplaceMasterPageInLooks("overlay.master", "seattle.master");
			ReplaceMasterPageInLooks("v15.master", "seattle.master");
			ReplaceMasterPageInLooks("belltown.master", "oslo.master");
		}
		else
		{
			base.Log.WarningTag(2458709u, "Could not find composed looks list on this web.");
		}
	}

	private void ReplaceMasterPageInLooks(string oldMasterPageFileName, string newMasterPageFileName)
	{
		SPListItemCollection looksWithMasterPage = GetLooksWithMasterPage(oldMasterPageFileName);
		foreach (SPListItem item in looksWithMasterPage)
		{
			if (item["MasterPageUrl"] is string text)
			{
				try
				{
					item["MasterPageUrl"] = text.Replace(oldMasterPageFileName, newMasterPageFileName);
					item.Update();
				}
				catch (SPException exception)
				{
					base.Log.WarningTag(2458710u, "Failed to update one composed look to use '{0}' instead of '{1}'", exception, newMasterPageFileName, oldMasterPageFileName);
				}
			}
		}
	}

	private SPListItemCollection GetLooksWithMasterPage(string masterPageFileName)
	{
		if (m_composedLooksList == null)
		{
			throw new InvalidOperationException("m_composedLooksList is null");
		}
		if (string.IsNullOrEmpty(masterPageFileName))
		{
			throw new ArgumentNullException("masterPageFileName");
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>                   \r\n                    <Contains>\r\n                        <FieldRef Name='MasterPageUrl'/><Value Type='URL'>{0}</Value>\r\n                    </Contains>\r\n                </Where>", new object[1] { masterPageFileName });
		sPQuery.RowLimit = 0u;
		return m_composedLooksList.GetItems(sPQuery);
	}
}
