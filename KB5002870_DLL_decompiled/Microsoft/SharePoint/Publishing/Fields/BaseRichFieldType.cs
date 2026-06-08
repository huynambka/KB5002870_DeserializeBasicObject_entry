using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseRichFieldType : SPFieldMultiLineText
{
	public BaseRichFieldType(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public BaseRichFieldType(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
		((SPFieldMultiLineText)this).RichText = true;
		((SPFieldMultiLineText)this).SetRichTextMode((SPRichTextMode)3);
	}
}
