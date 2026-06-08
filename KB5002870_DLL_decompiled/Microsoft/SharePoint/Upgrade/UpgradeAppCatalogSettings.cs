using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class UpgradeAppCatalogSettings : SPSubscriptionSettingsDatabaseAction
{
	private const string AppCatalogSettingsQueryFormat = "\r\n            UPDATE \r\n                [dbo].[PropertySet] \r\n            SET \r\n                [Xml].modify(\r\n                    'replace value of (/entries/entry[@name=\"{0}\"]/@name)[1]\r\n                    with (\"{1}\")')";

	public override string Description => "Update app catalog settings";

	public override void Upgrade()
	{
		RenameProperty("__HostSiteId", "__AppCatSiteId");
		RenameProperty("__CorporateCatalogId", "__AppCatListId");
	}

	private void RenameProperty(string oldPropertyName, string newPropertyName)
	{
		string sqlscript = string.Format(CultureInfo.InvariantCulture, "\r\n            UPDATE \r\n                [dbo].[PropertySet] \r\n            SET \r\n                [Xml].modify(\r\n                    'replace value of (/entries/entry[@name=\"{0}\"]/@name)[1]\r\n                    with (\"{1}\")')", new object[2] { oldPropertyName, newPropertyName });
		ExecuteDataDefinitionMethod(SqlSession, sqlscript);
		base.Log.DebugTag(2458579u, string.Format(CultureInfo.InvariantCulture, "Successfully changed property name from {0} to {1}.", new object[2] { oldPropertyName, newPropertyName }));
	}
}
