using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtContainerColumnDefinitionCollection : SmtColumnDefinitionCollection
{
	internal SmtContainerColumnDefinitionCollection()
	{
		ULS.SendTraceTag(876114744u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtContainerColumnDefinitionCollection.ctor");
		Initialize();
	}

	private void Initialize()
	{
		string key = Resources.GetString("SmtOLContainerTypeId");
		base.InternalNames.Add(key, "TypeId");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: true);
		base.Sortable.Add(key, value: true);
		string key2 = Resources.GetString("SmtOLContainerTypeName");
		base.InternalNames.Add(key2, "TypeImage");
		base.FldTypes.Add(key2, (SPFieldType)2);
		base.Filterable.Add(key2, value: true);
		base.Sortable.Add(key2, value: true);
		string text = Resources.GetString("SmtOLContainerTitleName");
		base.InternalNames.Add(text, "Title");
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		base.MenuColumn = text;
		base.MenuColumnNumber = checked(base.MandatoryColumnCount - 1 + 3);
		string key3 = Resources.GetString("SmtOLContainerDateModifiedName");
		base.InternalNames.Add(key3, "LastModified");
		base.FldTypes.Add(key3, (SPFieldType)2);
		base.Filterable.Add(key3, value: true);
		base.Sortable.Add(key3, value: true);
		string key4 = Resources.GetString("SmtCreatedBy");
		base.InternalNames.Add(key4, "CreatedBy");
		base.FldTypes.Add(key4, (SPFieldType)2);
		base.Filterable.Add(key4, value: true);
		base.Sortable.Add(key4, value: true);
		string key5 = Resources.GetString("SmtWorkFlowItemLink");
		base.InternalNames.Add(key5, "ItemLink");
		base.Filterable.Add(key5, value: false);
		base.Sortable.Add(key5, value: false);
	}
}
