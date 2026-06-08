using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IFieldEditor
{
	bool DisplayAsNewSection { get; }

	void InitializeWithField(SPField field);

	void OnSaveChange(SPField field, bool isNewField);
}
