using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IManagedPropertySearchableSettingsPage
{
	SchemaManager SchemaMgr { get; }

	ManagedDataType Type { get; set; }

	ManagedPropertyInfo Property { get; set; }

	Page Page { get; }

	Button OkButton { get; set; }

	Button CancelButton { get; set; }

	DropDownList FullTextIndexDropDownList { get; }

	DropDownList WeightGroupDropDownList { get; }

	string ManagedPropertyName { get; }
}
