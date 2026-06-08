using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileHtmlFormAdapter : HtmlFormAdapter, ISPMobileHead
{
	private StringBuilder m_extraHeadElements;

	public void AddHeadElementMarkup(string headElement)
	{
		if (!string.IsNullOrEmpty(headElement))
		{
			if (m_extraHeadElements == null)
			{
				m_extraHeadElements = new StringBuilder();
			}
			m_extraHeadElements.Append(headElement);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RenderExtraHeadElements(HtmlMobileTextWriter writer)
	{
		base.RenderExtraHeadElements(writer);
		if (writer != null && m_extraHeadElements != null)
		{
			writer.WriteLine(m_extraHeadElements.ToString());
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Render(HtmlMobileTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		bool flag = base.Control.Action.Length == 0;
		string text = string.Empty;
		if (SPMobileUtility.IsFileUploadSupported(Device) && base.Control is SPMobileForm sPMobileForm && !string.IsNullOrEmpty(sPMobileForm.EncType))
		{
			text = sPMobileForm.EncType;
		}
		if (flag || !string.IsNullOrEmpty(text))
		{
			SPHtmlMobileFormTextWriter writer2 = new SPHtmlMobileFormTextWriter(writer.InnerWriter, Page.Device, flag, text);
			base.Render((HtmlMobileTextWriter)writer2);
		}
		else
		{
			base.Render(writer);
		}
	}
}
