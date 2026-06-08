using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002331 RID: 9009
	[NonVisualControl]
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class ScriptBlock : Control
	{
		// Token: 0x060161AB RID: 90539 RVA: 0x00875104 File Offset: 0x00873304
		public ScriptBlock()
		{
			this._writeEnabled = false;
		}

		// Token: 0x1700696A RID: 26986
		// (get) Token: 0x060161AC RID: 90540 RVA: 0x00875113 File Offset: 0x00873313
		// (set) Token: 0x060161AD RID: 90541 RVA: 0x0087511B File Offset: 0x0087331B
		public bool WriteEnabled
		{
			get
			{
				return this._writeEnabled;
			}
			set
			{
				this._writeEnabled = value;
			}
		}

		// Token: 0x1700696B RID: 26987
		// (get) Token: 0x060161AE RID: 90542 RVA: 0x00875124 File Offset: 0x00873324
		internal bool IsHeadScript
		{
			get
			{
				for (Control control = this.Parent; control != null; control = control.Parent)
				{
					if (control is HtmlHead)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060161AF RID: 90543 RVA: 0x00875150 File Offset: 0x00873350
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			DeltaPage deltaPage = null;
			if (this.Page is DeltaPage)
			{
				deltaPage = this.Page as DeltaPage;
			}
			if (deltaPage != null && deltaPage.RenderDelta)
			{
				TextWriter output = deltaPage.Output;
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				deltaPage.Output = htmlTextWriter.InnerWriter;
				string text = this.ClientID + Guid.NewGuid().ToString();
				if (this.WriteEnabled)
				{
					deltaPage.Output.Write("\n_spElementDocumentWrite = \"" + text + "\";\n");
				}
				this.RenderChildren(htmlTextWriter);
				if (this.WriteEnabled)
				{
					writer.InnerWriter.Write("<div id=\"" + text + "\" style=\"display:none\"></div>");
					deltaPage.Output.Write("\n_spElementDocumentWrite = null;\n");
				}
				deltaPage.Output = output;
				if (this.IsHeadScript)
				{
					deltaPage.RegisterHeadScriptBlock(this, typeof(ScriptBlock), text, stringWriter.ToString());
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, typeof(ScriptBlock), text, stringWriter.ToString(), true);
				}
				htmlTextWriter.Close();
				stringWriter.Close();
				return;
			}
			writer.InnerWriter.Write("<script type=\"text/javascript\">");
			writer.InnerWriter.WriteLine("// <![CDATA[ \n");
			this.RenderChildren(writer);
			writer.InnerWriter.WriteLine("// ]]>");
			writer.InnerWriter.Write("</script>");
		}

		// Token: 0x0400E2CE RID: 58062
		private bool _writeEnabled;
	}
}
