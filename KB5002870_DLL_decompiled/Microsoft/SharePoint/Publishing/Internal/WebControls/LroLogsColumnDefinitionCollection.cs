namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class LroLogsColumnDefinitionCollection : SmtColumnDefinitionCollection
{
	internal LroLogsColumnDefinitionCollection()
	{
		Initialize();
	}

	private void Initialize()
	{
		string key = Resources.GetString("SmtOLContainerTitleName");
		base.InternalNames.Add(key, "Title");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: true);
		base.Sortable.Add(key, value: true);
		base.MenuColumnNumber = 1;
		key = Resources.GetString("LroUserIdColumnHeading");
		base.InternalNames.Add(key, "User Name");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: true);
		base.Sortable.Add(key, value: true);
		key = Resources.GetString("LroDateColumnHeading");
		base.InternalNames.Add(key, "Created");
		base.FldTypes.Add(key, (SPFieldType)4);
		base.Filterable.Add(key, value: false);
		base.Sortable.Add(key, value: true);
		key = Resources.GetString("LroStatusColumnHeading");
		base.InternalNames.Add(key, "Status Description");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: false);
		base.Sortable.Add(key, value: false);
		key = Resources.GetString("LroSourceUrlsColumnHeading");
		base.InternalNames.Add(key, "Source Urls");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: true);
		base.Sortable.Add(key, value: true);
		key = Resources.GetString("LroTargetColumnHeading");
		base.InternalNames.Add(key, "Target");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: true);
		base.Sortable.Add(key, value: true);
		key = Resources.GetString("LroErrorsColumnHeading");
		base.InternalNames.Add(key, "Errors Encountered");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: false);
		base.Sortable.Add(key, value: false);
		key = "Sucesses Encountered";
		string key2 = Resources.GetString("SmtMoveRecoveryTitle");
		base.InternalNames.Add(key2, key);
		base.FldTypes.Add(key2, (SPFieldType)2);
		base.Filterable.Add(key2, value: false);
		base.Sortable.Add(key2, value: false);
	}
}
