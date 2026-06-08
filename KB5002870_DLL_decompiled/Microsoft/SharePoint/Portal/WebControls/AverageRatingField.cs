using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Portal.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AverageRatingField : SPFieldNumber
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			((SPField)this).Description = string.Empty;
			BaseFieldControl val = (BaseFieldControl)(object)new AverageRatingFieldControl();
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	public override SPMobileBaseFieldControl FieldRenderingMobileControl => (SPMobileBaseFieldControl)(object)new MobileAverageRatingField();

	public AverageRatingField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public AverageRatingField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return ((SPFieldNumber)this).GetFieldValue(value);
	}

	public override string GetValidatedString(object value)
	{
		return Convert.ToString(value, CultureInfo.InvariantCulture);
	}
}
