using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileFieldProperty : SPMobileFieldMetaData
{
	private string m_PropertyName = string.Empty;

	protected override string TextLengthLimitKey => "mobile_fieldtitlelimit";

	protected override bool IsEllipsisRenderingText
	{
		get
		{
			string property = Field.GetProperty(PropertyName);
			return !string.IsNullOrEmpty(property) && TextLengthLimit > 0 && property.Length > TextLengthLimit;
		}
	}

	public string PropertyName
	{
		get
		{
			return m_PropertyName;
		}
		set
		{
			m_PropertyName = value;
		}
	}

	public override string DisplayName
	{
		get
		{
			if (Field == null || string.IsNullOrEmpty(PropertyName))
			{
				return string.Empty;
			}
			string text = Field.GetProperty(PropertyName);
			if (NeedEllipsisRendering)
			{
				text = GetEllipsisString(text);
			}
			return text;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		LiteralText literalText = new LiteralText();
		literalText.Text = DisplayName;
		literalText.BreakAfter = BreakAfter;
		Controls.Add(literalText);
	}
}
