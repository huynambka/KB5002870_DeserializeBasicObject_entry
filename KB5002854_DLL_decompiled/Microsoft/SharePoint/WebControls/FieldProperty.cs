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
public class FieldProperty : FieldMetadata
{
	private string m_propertyName;

	private string m_encode;

	public string PropertyName
	{
		get
		{
			return m_propertyName;
		}
		set
		{
			m_propertyName = value;
		}
	}

	public string Encode
	{
		get
		{
			return m_encode;
		}
		set
		{
			m_encode = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (string.IsNullOrEmpty(PropertyName))
		{
			throw new ArgumentException("PropertyName value is not specified.");
		}
		if (Encode == "HtmlEncodeAllowSimpleTextFormatting")
		{
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Field.GetProperty(PropertyName), output);
		}
		else if (base.List != null && base.List.BaseType == SPBaseType.Survey && PropertyName == "Title")
		{
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Field.GetProperty(PropertyName), output, allowHtmlTags: false);
		}
		else
		{
			SPHttpUtility.HtmlEncode(Field.GetProperty(PropertyName), output);
		}
	}
}
