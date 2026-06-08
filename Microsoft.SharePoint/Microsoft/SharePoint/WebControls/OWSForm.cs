using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200223A RID: 8762
	[ParseChildren(false)]
	[Obsolete("This class has been deprecated.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class OWSForm : SPControl
	{
		// Token: 0x17006615 RID: 26133
		// (get) Token: 0x060157DA RID: 88026 RVA: 0x00841F48 File Offset: 0x00840148
		// (set) Token: 0x060157DB RID: 88027 RVA: 0x00841F50 File Offset: 0x00840150
		public string FieldPrefix
		{
			get
			{
				return this.m_strFieldPrefix;
			}
			set
			{
				this.m_strFieldPrefix = value;
			}
		}

		// Token: 0x17006616 RID: 26134
		// (get) Token: 0x060157DC RID: 88028 RVA: 0x00841F59 File Offset: 0x00840159
		public string Name
		{
			get
			{
				return "frm";
			}
		}

		// Token: 0x17006617 RID: 26135
		// (get) Token: 0x060157DD RID: 88029 RVA: 0x00841F60 File Offset: 0x00840160
		public HtmlForm ParentForm
		{
			get
			{
				if (this.m_parentFrm != null)
				{
					return this.m_parentFrm;
				}
				for (Control control = this.Parent; control != null; control = control.Parent)
				{
					if (control is HtmlForm)
					{
						this.m_parentFrm = (HtmlForm)control;
						return this.m_parentFrm;
					}
				}
				return null;
			}
		}

		// Token: 0x060157DE RID: 88030 RVA: 0x00841FAB File Offset: 0x008401AB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPControl.GetContextWeb(this.Context);
			ScriptLink.Register(this, this.Page, "bform.js", SPUtility.ContextCompatibilityLevel < 15);
		}

		// Token: 0x060157DF RID: 88031 RVA: 0x00841FDC File Offset: 0x008401DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("OWSForm Control Render"))
			{
				if (this.Context != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					if (this.ParentForm == null)
					{
						throw new SPException(SPResource.GetString("InvalidOWSFormUse", new object[0]));
					}
					string text = SPHttpUtility.UrlPathEncodeEx(contextWeb.Url, true);
					output.WriteLine("<script type=\"text/javascript\">");
					output.WriteLine(string.Concat(new string[]
					{
						"var ",
						this.Name,
						" = new OWSForm(\"",
						this.ParentForm.ClientID,
						"\", true, \"",
						SPHttpUtility.NoEncode(text),
						"/",
						SPUtility.ContextLayoutsFolder,
						"/\");"
					}));
					output.WriteLine(string.Concat(new string[]
					{
						this.Name,
						".stImagesPath = \"",
						SPHttpUtility.NoEncode(text),
						"/",
						SPUtility.ContextLayoutsFolder,
						"/images/\";"
					}));
					output.WriteLine(this.Name + ".stFieldPrefix = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.FieldPrefix) + "\";");
					output.WriteLine("function SubmitForm()");
					output.WriteLine("{");
					output.WriteLine("\t" + SPHttpUtility.NoEncode(this.Name) + ".ValidateAndSubmit(true);");
					output.WriteLine("}");
					output.WriteLine("</script>");
					this.RenderChildren(output);
				}
			}
		}

		// Token: 0x0400DE77 RID: 56951
		private string m_strFieldPrefix = "";

		// Token: 0x0400DE78 RID: 56952
		private HtmlForm m_parentFrm;
	}
}
