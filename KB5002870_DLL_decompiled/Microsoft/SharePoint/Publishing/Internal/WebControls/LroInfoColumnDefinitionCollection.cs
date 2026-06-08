namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class LroInfoColumnDefinitionCollection : SmtColumnDefinitionCollection
{
	internal LroInfoColumnDefinitionCollection()
	{
		Initialize();
	}

	private void Initialize()
	{
		string text = "Job Title";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		text = "Target";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		base.NavColumnNumber = checked(base.MandatoryColumnCount - 1 + 2);
		text = "ParentID";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		text = "Source Urls";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		text = "Target Url";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		text = "Successful Urls";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		text = "Failed Urls";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		text = Resources.GetString("SmtMoveRecoveryTitle");
		base.InternalNames.Add(text, "Recovery");
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: false);
	}
}
