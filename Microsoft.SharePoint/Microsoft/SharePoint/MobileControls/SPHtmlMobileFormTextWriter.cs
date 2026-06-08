using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002656 RID: 9814
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPHtmlMobileFormTextWriter : HtmlMobileTextWriter
	{
		// Token: 0x06017CC5 RID: 97477 RVA: 0x00906446 File Offset: 0x00904646
		public SPHtmlMobileFormTextWriter(TextWriter writer, MobileCapabilities device, bool encodeActionAttribute, string encType)
			: base(writer, device)
		{
			this.m_encType = encType;
			this.m_encodeActionAttribute = encodeActionAttribute;
		}

		// Token: 0x06017CC6 RID: 97478 RVA: 0x0090646C File Offset: 0x0090466C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void WriteBeginTag(string tag)
		{
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			base.WriteBeginTag(tag);
			if (tag.Equals("form") && !string.IsNullOrEmpty(this.m_encType))
			{
				this.WriteAttribute("enctype", this.m_encType);
			}
		}

		// Token: 0x06017CC7 RID: 97479 RVA: 0x009064BC File Offset: 0x009046BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Write(string text)
		{
			if (this.m_encodeActionAttribute && !string.IsNullOrEmpty(text))
			{
				if (this.m_beginRenderingActionAttribute)
				{
					if (text.Equals("?"))
					{
						this.m_beginRenderingActionQueryString = true;
					}
					else if (this.m_beginRenderingActionQueryString && text.Equals("\""))
					{
						this.m_beginRenderingActionQueryString = false;
					}
					else if (this.m_beginRenderingActionQueryString)
					{
						text = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text));
					}
					else if (text.Equals(">\r\n"))
					{
						this.m_beginRenderingActionAttribute = false;
					}
				}
				else if (text.Equals(" action=\""))
				{
					this.m_beginRenderingActionAttribute = true;
				}
			}
			base.Write(text);
		}

		// Token: 0x0400F30C RID: 62220
		private const string actionAttributeStart = " action=\"";

		// Token: 0x0400F30D RID: 62221
		private const string actionQueryStringStart = "?";

		// Token: 0x0400F30E RID: 62222
		private const string actionQueryStringEnd = "\"";

		// Token: 0x0400F30F RID: 62223
		private const string formTagEnd = ">\r\n";

		// Token: 0x0400F310 RID: 62224
		private string m_encType = string.Empty;

		// Token: 0x0400F311 RID: 62225
		private bool m_encodeActionAttribute;

		// Token: 0x0400F312 RID: 62226
		private bool m_beginRenderingActionAttribute;

		// Token: 0x0400F313 RID: 62227
		private bool m_beginRenderingActionQueryString;
	}
}
