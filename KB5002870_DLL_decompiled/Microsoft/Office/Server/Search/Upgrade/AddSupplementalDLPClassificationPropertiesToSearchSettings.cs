using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class AddSupplementalDLPClassificationPropertiesToSearchSettings : SearchSettingsDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private string[] dlpManagedProperties = new string[3] { "ClassificationType", "SiteGroup", "PolicyTags" };

	private string[][] dlpMappedManagedProperties = new string[7][]
	{
		new string[2] { "SiteTemplate", "ows_SiteTemplate" },
		new string[2] { "SiteTemplateId", "ows_SiteTemplateId" },
		new string[2] { "IRMProtected", "ows_IRMProtected" },
		new string[2] { "IRMTemplateName", "ows_IRMTemplateName" },
		new string[2] { "Restricted", "ows_Restricted" },
		new string[2] { "ViewableByExternalUsers", "ows_ViewableByExternalUsers" },
		new string[2] { "ViewableByAnonymousUsers", "ows_ViewableByAnonymousUsers" }
	};

	public override string Description => "Add Supplemental DLP managed properties SiteTemplate, SiteTemplateId, SiteGroup, IRMProtected, IRMTemplateName, Restricted, ViewableByExternalUsers, ViewableByAnonymousUsers, PolicyTags.  Updating ClassificationType.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6587714u, string.Format(CultureInfo.InvariantCulture, "Create DLP Supplemental properties in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[] array = dlpManagedProperties;
		foreach (string text in array)
		{
			((SPAction)this).Log.DebugTag(6587715u, string.Format(CultureInfo.InvariantCulture, "Upgrading DLP Property '{0}'.", new object[1] { text }));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(text);
		}
		string[][] array2 = dlpMappedManagedProperties;
		foreach (string[] array3 in array2)
		{
			((SPAction)this).Log.DebugTag(6587716u, string.Format(CultureInfo.InvariantCulture, "Adding DLP Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array3[0],
				array3[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(array3[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array3[1]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(array3[0]);
		}
	}
}
