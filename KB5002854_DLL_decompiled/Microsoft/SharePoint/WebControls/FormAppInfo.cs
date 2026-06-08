using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FormAppInfo : FormComponent
{
	private string m_fieldName;

	public override bool ComponentRequiresPostback => false;

	public string FieldName
	{
		get
		{
			return m_fieldName;
		}
		set
		{
			if (value != "AppAuthor" && value != "AppEditor")
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_fieldName = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (!(base.Item is SPListItem sPListItem) || string.IsNullOrEmpty(FieldName))
		{
			return;
		}
		SPField fieldByInternalName = sPListItem.Fields.GetFieldByInternalName(FieldName, bThrowException: false);
		if (fieldByInternalName != null)
		{
			object fieldValue = sPListItem.GetFieldValue(FieldName);
			if (fieldValue is SPFieldLookupValue { LookupValue: var lookupValue })
			{
				output.Write(SPHttpUtility.HtmlEncode(lookupValue));
			}
		}
	}
}
