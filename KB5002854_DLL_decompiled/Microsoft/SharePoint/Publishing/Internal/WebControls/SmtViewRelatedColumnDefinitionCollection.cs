using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtViewRelatedColumnDefinitionCollection : SmtColumnDefinitionCollection
{
	internal SmtViewRelatedColumnDefinitionCollection()
	{
		ULS.SendTraceTag(876114785u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtViewRelatedColumnDefinitionCollection.ctor");
		Initialize();
	}

	private void Initialize()
	{
		string text = "TypeId";
		base.InternalNames.Add(text, text);
		base.FldTypes.Add(text, (SPFieldType)2);
		base.Filterable.Add(text, value: true);
		base.Sortable.Add(text, value: true);
		string key = Resources.GetString("SmtOLContainerTypeName");
		base.InternalNames.Add(key, "TypeImage");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: true);
		base.Sortable.Add(key, value: true);
		string key2 = Resources.GetString("SmtOLRelationshipName");
		base.InternalNames.Add(key2, "Category");
		base.FldTypes.Add(key2, (SPFieldType)2);
		base.Filterable.Add(key2, value: true);
		base.Sortable.Add(key2, value: true);
		string text2 = Resources.GetString("SmtOLContainerTitleName");
		base.InternalNames.Add(text2, "Title");
		base.FldTypes.Add(text2, (SPFieldType)2);
		base.Filterable.Add(text2, value: true);
		base.Sortable.Add(text2, value: true);
		base.MenuColumn = text2;
		checked
		{
			base.MenuColumnNumber = base.MandatoryColumnCount - 1 + 4;
			string key3 = Resources.GetString("SmtOLRelatedParentName");
			base.InternalNames.Add(key3, "Target");
			base.FldTypes.Add(key3, (SPFieldType)2);
			base.Filterable.Add(key3, value: true);
			base.Sortable.Add(key3, value: true);
			base.NavColumnNumber = base.MandatoryColumnCount - 1 + 5;
			string text3 = "ParentID";
			base.InternalNames.Add(text3, text3);
			base.FldTypes.Add(text3, (SPFieldType)2);
			base.Filterable.Add(text3, value: false);
			base.Sortable.Add(text3, value: false);
			string key4 = Resources.GetString("SmtOLContainerDateModifiedName");
			base.InternalNames.Add(key4, "LastModified");
			base.FldTypes.Add(key4, (SPFieldType)2);
			base.Filterable.Add(key4, value: true);
			base.Sortable.Add(key4, value: true);
		}
	}
}
