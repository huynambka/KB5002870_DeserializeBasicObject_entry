using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

internal struct TermSetRoleMapping
{
	internal string Key;

	internal CheckBox CheckBox;

	internal TermSetRoleMapping(string customPropertyKey, CheckBox control)
	{
		Key = customPropertyKey;
		CheckBox = control;
	}
}
