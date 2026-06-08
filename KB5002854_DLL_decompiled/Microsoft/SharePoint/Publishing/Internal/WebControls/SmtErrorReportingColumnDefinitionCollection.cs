using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtErrorReportingColumnDefinitionCollection : SmtColumnDefinitionCollection
{
	internal SmtErrorReportingColumnDefinitionCollection()
	{
		ULS.SendTraceTag(913275192u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtErrorReportingColumnDefinitionCollection.ctor");
		Initialize();
	}

	private void Initialize()
	{
		base.InternalNames.Clear();
		base.FldTypes.Clear();
		base.Filterable.Clear();
		base.Sortable.Clear();
		string key = Resources.GetString("SmtErrorInfoMessage");
		base.InternalNames.Add(key, "Title");
		base.FldTypes.Add(key, (SPFieldType)2);
		base.Filterable.Add(key, value: false);
		base.Sortable.Add(key, value: false);
		base.MenuColumn = string.Empty;
		base.MenuColumnNumber = 0;
		base.MandatoryColumnCount = 0;
	}
}
