using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class has been deprecated.")]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OWSForm : SPControl
{
	private string m_strFieldPrefix = "";

	private HtmlForm m_parentFrm;

	public string FieldPrefix
	{
		get
		{
			return m_strFieldPrefix;
		}
		set
		{
			m_strFieldPrefix = value;
		}
	}

	public string Name => "frm";

	public HtmlForm ParentForm
	{
		get
		{
			if (m_parentFrm != null)
			{
				return m_parentFrm;
			}
			for (Control parent = Parent; parent != null; parent = parent.Parent)
			{
				if (parent is HtmlForm)
				{
					m_parentFrm = (HtmlForm)parent;
					return m_parentFrm;
				}
			}
			return null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPControl.GetContextWeb(Context);
		ScriptLink.Register(this, Page, "bform.js", SPUtility.ContextCompatibilityLevel < 15);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("OWSForm Control Render"))
		{
			if (Context != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				if (ParentForm == null)
				{
					throw new SPException(SPResource.GetString("InvalidOWSFormUse"));
				}
				string valueToEncode = SPHttpUtility.UrlPathEncodeEx(contextWeb.Url, allowHashParameter: true);
				output.WriteLine("<script type=\"text/javascript\">");
				output.WriteLine("var " + Name + " = new OWSForm(\"" + ParentForm.ClientID + "\", true, \"" + SPHttpUtility.NoEncode(valueToEncode) + "/" + SPUtility.ContextLayoutsFolder + "/\");");
				output.WriteLine(Name + ".stImagesPath = \"" + SPHttpUtility.NoEncode(valueToEncode) + "/" + SPUtility.ContextLayoutsFolder + "/images/\";");
				output.WriteLine(Name + ".stFieldPrefix = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(FieldPrefix) + "\";");
				output.WriteLine("function SubmitForm()");
				output.WriteLine("{");
				output.WriteLine("\t" + SPHttpUtility.NoEncode(Name) + ".ValidateAndSubmit(true);");
				output.WriteLine("}");
				output.WriteLine("</script>");
				RenderChildren(output);
			}
		}
	}
}
