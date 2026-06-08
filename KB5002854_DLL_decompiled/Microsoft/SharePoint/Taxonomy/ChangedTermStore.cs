using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "DB44A214-C48A-4607-8C77-4AC9EE96C263", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChangedTermStore : ChangedItem
{
	private bool isDefaultLanguageChanged;

	private int changedLanguage;

	private bool isFullFarmRestore;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsDefaultLanguageChanged => isDefaultLanguageChanged;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int ChangedLanguage => changedLanguage;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsFullFarmRestore => isFullFarmRestore;

	internal ChangedTermStore(IDataReader dataReader)
		: base(dataReader)
	{
	}

	internal override void Initialize(string changeData)
	{
		switch (base.Operation)
		{
		case ChangedOperationType.Add:
			TryParseLanguageChanges(changeData);
			break;
		case ChangedOperationType.Delete:
			TryParseLanguageChanges(changeData);
			break;
		case ChangedOperationType.Edit:
			TryParseLanguageChanges(changeData);
			break;
		case ChangedOperationType.Restore:
		{
			int result = 0;
			if (!int.TryParse(changeData, out result))
			{
				isFullFarmRestore = result == 1;
			}
			break;
		}
		case ChangedOperationType.Move:
		case ChangedOperationType.Copy:
		case ChangedOperationType.PathChange:
		case ChangedOperationType.Merge:
		case ChangedOperationType.Import:
			break;
		}
	}

	private void TryParseLanguageChanges(string changeData)
	{
		if (!int.TryParse(changeData, out changedLanguage))
		{
			changedLanguage = 0;
		}
		else if (base.Operation == ChangedOperationType.Edit)
		{
			isDefaultLanguageChanged = true;
		}
	}
}
