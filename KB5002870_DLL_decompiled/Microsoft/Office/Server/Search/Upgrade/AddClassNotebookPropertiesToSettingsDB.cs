using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.68.0")]
internal class AddClassNotebookPropertiesToSettingsDB : SearchSettingsDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[][] properties = new string[15][]
	{
		new string[2] { "NotebookType", "ows_NotebookType" },
		new string[2] { "FolderType", "ows_FolderType" },
		new string[2] { "DefaultSectionNames", "ows_DefaultSectionNames" },
		new string[2] { "CultureName", "ows_CultureName" },
		new string[2] { "AppVersion", "ows_AppVersion" },
		new string[2] { "Owner", "ows_Owner" },
		new string[2] { "Is_Collaboration_Space_Locked", "ows_Is_Collaboration_Space_Locked" },
		new string[2] { "Teachers", "ows_Teachers" },
		new string[2] { "Students", "ows_Students" },
		new string[2] { "Student_Groups", "ows_Student_Groups" },
		new string[2] { "Has_Teacher_Only_SectionGroup", "ows_Has_Teacher_Only_SectionGroup" },
		new string[2] { "Leaders", "ows_Leaders" },
		new string[2] { "Members", "ows_Members" },
		new string[2] { "Member_Groups", "ows_Member_Groups" },
		new string[2] { "Has_Leader_Only_SectionGroup", "ows_Has_Leader_Only_SectionGroup" }
	};

	public override string Description => "Add class notebook managed properties and map them to their corresponding crawl properties.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20797460u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = properties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(20797461u, string.Format(CultureInfo.InvariantCulture, "Adding Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array2[0],
				array2[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(array2[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array2[1]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(array2[0]);
		}
	}
}
