using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPHtmlMobileFormTextWriter : HtmlMobileTextWriter
{
	private const string actionAttributeStart = " action=\"";

	private const string actionQueryStringStart = "?";

	private const string actionQueryStringEnd = "\"";

	private const string formTagEnd = ">\r\n";

	private string m_encType = string.Empty;

	private bool m_encodeActionAttribute;

	private bool m_beginRenderingActionAttribute;

	private bool m_beginRenderingActionQueryString;

	public SPHtmlMobileFormTextWriter(TextWriter writer, MobileCapabilities device, bool encodeActionAttribute, string encType)
		: base(writer, device)
	{
		m_encType = encType;
		m_encodeActionAttribute = encodeActionAttribute;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void WriteBeginTag(string tag)
	{
		if (tag == null)
		{
			throw new ArgumentNullException("tag");
		}
		base.WriteBeginTag(tag);
		if (tag.Equals("form") && !string.IsNullOrEmpty(m_encType))
		{
			WriteAttribute("enctype", m_encType);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Write(string text)
	{
		if (m_encodeActionAttribute && !string.IsNullOrEmpty(text))
		{
			if (m_beginRenderingActionAttribute)
			{
				if (text.Equals("?"))
				{
					m_beginRenderingActionQueryString = true;
				}
				else if (m_beginRenderingActionQueryString && text.Equals("\""))
				{
					m_beginRenderingActionQueryString = false;
				}
				else if (m_beginRenderingActionQueryString)
				{
					text = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text));
				}
				else if (text.Equals(">\r\n"))
				{
					m_beginRenderingActionAttribute = false;
				}
			}
			else if (text.Equals(" action=\""))
			{
				m_beginRenderingActionAttribute = true;
			}
		}
		base.Write(text);
	}
}
