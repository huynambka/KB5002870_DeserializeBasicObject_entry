using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileFormattedString : MobileControl
{
	private string m_FormatText = string.Empty;

	public string FormatText
	{
		get
		{
			return m_FormatText;
		}
		set
		{
			m_FormatText = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		string[] array = new string[Controls.Count];
		StringBuilder stringBuilder = new StringBuilder();
		HtmlTextWriter htmlTextWriter = base.MobilePage.Adapter.CreateTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		int num = 0;
		foreach (Control control in Controls)
		{
			if (!(control is LiteralControl))
			{
				stringBuilder.Length = 0;
				control.RenderControl(htmlTextWriter);
				htmlTextWriter.Flush();
				array[num] = stringBuilder.ToString();
				num++;
			}
		}
		string value = string.Format(CultureInfo.InvariantCulture, FormatText, array);
		output.Write(value);
	}
}
