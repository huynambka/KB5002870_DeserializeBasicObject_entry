using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ScriptBlock : Control
{
	private bool _writeEnabled;

	public bool WriteEnabled
	{
		get
		{
			return _writeEnabled;
		}
		set
		{
			_writeEnabled = value;
		}
	}

	internal bool IsHeadScript
	{
		get
		{
			for (Control parent = Parent; parent != null; parent = parent.Parent)
			{
				if (parent is HtmlHead)
				{
					return true;
				}
			}
			return false;
		}
	}

	public ScriptBlock()
	{
		_writeEnabled = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		DeltaPage deltaPage = null;
		if (Page is DeltaPage)
		{
			deltaPage = Page as DeltaPage;
		}
		if (deltaPage != null && deltaPage.RenderDelta)
		{
			TextWriter output = deltaPage.Output;
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			deltaPage.Output = htmlTextWriter.InnerWriter;
			string text = ClientID + Guid.NewGuid().ToString();
			if (WriteEnabled)
			{
				deltaPage.Output.Write("\n_spElementDocumentWrite = \"" + text + "\";\n");
			}
			RenderChildren(htmlTextWriter);
			if (WriteEnabled)
			{
				writer.InnerWriter.Write("<div id=\"" + text + "\" style=\"display:none\"></div>");
				deltaPage.Output.Write("\n_spElementDocumentWrite = null;\n");
			}
			deltaPage.Output = output;
			if (IsHeadScript)
			{
				deltaPage.RegisterHeadScriptBlock(this, typeof(ScriptBlock), text, stringWriter.ToString());
			}
			else
			{
				ScriptManager.RegisterStartupScript(this, typeof(ScriptBlock), text, stringWriter.ToString(), addScriptTags: true);
			}
			htmlTextWriter.Close();
			stringWriter.Close();
		}
		else
		{
			writer.InnerWriter.Write("<script type=\"text/javascript\">");
			writer.InnerWriter.WriteLine("// <![CDATA[ \n");
			RenderChildren(writer);
			writer.InnerWriter.WriteLine("// ]]>");
			writer.InnerWriter.Write("</script>");
		}
	}
}
