using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtPictureLibraryColumnDefinitionCollection : SmtColumnDefinitionCollection
{
	internal SmtPictureLibraryColumnDefinitionCollection()
	{
		ULS.SendTraceTag(876114745u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtPictureLibraryColumnDefinitionCollection.ctor");
		string text = "col1";
		base.FldTypes.Add(text, (SPFieldType)0);
		base.InternalNames.Add(text, text);
		base.Filterable.Add(text, value: false);
		base.Sortable.Add(text, value: false);
		string text2 = "col2";
		base.FldTypes.Add(text2, (SPFieldType)0);
		base.InternalNames.Add(text2, text2);
		base.Filterable.Add(text2, value: false);
		base.Sortable.Add(text2, value: false);
		string text3 = "col3";
		base.FldTypes.Add(text3, (SPFieldType)0);
		base.InternalNames.Add(text3, text3);
		base.Filterable.Add(text3, value: false);
		base.Sortable.Add(text3, value: false);
		string text4 = "col4";
		base.FldTypes.Add(text4, (SPFieldType)0);
		base.InternalNames.Add(text4, text4);
		base.Filterable.Add(text4, value: false);
		base.Sortable.Add(text4, value: false);
		base.MandatoryColumnCount = 0;
		base.MenuColumn = string.Empty;
		base.MenuColumnNumber = -1;
		ClearMandatoryColumns();
	}
}
