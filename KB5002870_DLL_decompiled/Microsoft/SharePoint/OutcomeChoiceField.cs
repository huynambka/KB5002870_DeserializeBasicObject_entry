using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OutcomeChoiceField : SPFieldChoice
{
	public override string JSLink => "choicebuttonfieldtemplate.js";

	public OutcomeChoiceField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public OutcomeChoiceField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal OutcomeChoiceField(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		IDictionary dictionary = new Dictionary<string, object>();
		dictionary.Add("CompletedValue", SPUtility.GetLocalizedString("$Resources:core,Tasks_Completed;", "core", (uint)base.Fields.Web.UICulture.LCID));
		dictionary.Add("FieldValue", base.GetFieldValueForClientRender(item, mode));
		return dictionary;
	}
}
