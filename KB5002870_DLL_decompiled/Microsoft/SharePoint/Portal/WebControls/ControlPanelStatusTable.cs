using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ControlPanelStatusTable : Control
{
	public const string ColumnHeadingClassName = "ms-formlabel";

	public const string LabelNonLinkClassName = "ms-formlabel";

	public const string LabelLinkClassName = "ms-propertysheet";

	public const string ValueNonLinkClassName = "ms-propertysheet";

	public const string ValueLinkClassName = "ms-propertysheet";

	public string LabelColumnHeading
	{
		get
		{
			object obj = ViewState["LabelColumnHeading"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["LabelColumnHeading"] = value;
		}
	}

	public LocStringId LabelColumnHeadingLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["LabelColumnHeadingLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["LabelColumnHeadingLocId"] = value;
			LabelColumnHeading = StringResourceManager.GetString(value);
		}
	}

	public int LabelColumnHeadingLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)LabelColumnHeadingLocId;
		}
		set
		{
			LabelColumnHeadingLocId = (LocStringId)value;
		}
	}

	public string Value1ColumnHeading
	{
		get
		{
			object obj = ViewState["Value1ColumnHeading"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value1ColumnHeading"] = value;
		}
	}

	public LocStringId Value1ColumnHeadingLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["Value1ColumnHeadingLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["Value1ColumnHeadingLocId"] = value;
			Value1ColumnHeading = StringResourceManager.GetString(value);
		}
	}

	public int Value1ColumnHeadingLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)Value1ColumnHeadingLocId;
		}
		set
		{
			Value1ColumnHeadingLocId = (LocStringId)value;
		}
	}

	public string Value2ColumnHeading
	{
		get
		{
			object obj = ViewState["Value2ColumnHeading"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value2ColumnHeading"] = value;
		}
	}

	public LocStringId Value2ColumnHeadingLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["Value2ColumnHeadingLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["Value2ColumnHeadingLocId"] = value;
			Value2ColumnHeading = StringResourceManager.GetString(value);
		}
	}

	public int Value2ColumnHeadingLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)Value2ColumnHeadingLocId;
		}
		set
		{
			Value2ColumnHeadingLocId = (LocStringId)value;
		}
	}

	public string Value3ColumnHeading
	{
		get
		{
			object obj = ViewState["Value3ColumnHeading"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value3ColumnHeading"] = value;
		}
	}

	public LocStringId Value3ColumnHeadingLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["Value3ColumnHeadingLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["Value3ColumnHeadingLocId"] = value;
			Value3ColumnHeading = StringResourceManager.GetString(value);
		}
	}

	public int Value3ColumnHeadingLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)Value3ColumnHeadingLocId;
		}
		set
		{
			Value3ColumnHeadingLocId = (LocStringId)value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		bool flag = false;
		foreach (Control control in Controls)
		{
			if (control.Visible && !(control is Literal) && !(control is LiteralControl))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Visible = false;
			return;
		}
		string text = LabelColumnHeading;
		string text2 = Value1ColumnHeading;
		string text3 = Value2ColumnHeading;
		string text4 = Value3ColumnHeading;
		if (text == null)
		{
			text = string.Empty;
		}
		if (text2 == null)
		{
			text2 = string.Empty;
		}
		if (text3 == null)
		{
			text3 = string.Empty;
		}
		if (text4 == null)
		{
			text4 = string.Empty;
		}
		text = text.Trim();
		text2 = text2.Trim();
		text3 = text3.Trim();
		text4 = text4.Trim();
		string value = string.Empty;
		if ("ms-formlabel".Length > 0)
		{
			value = " class=\"" + HttpEncodingUtility.HtmlAttributeEncode("ms-formlabel") + '"';
		}
		if (text.Length > 0 || text2.Length > 0 || text3.Length > 0 || text4.Length > 0)
		{
			output.Write("<tr><td>&nbsp;</td><th nowrap valign=top ");
			output.Write(value);
			output.Write(">");
			SPHttpUtility.HtmlEncode(text, (TextWriter)output);
			output.Write("</th>");
			if (text2.Length > 0 || text3.Length > 0 || text4.Length > 0)
			{
				output.Write("<th nowrap valign=top");
				output.Write(value);
				output.Write(">");
				SPHttpUtility.HtmlEncode(text2, (TextWriter)output);
				output.Write("</th>");
				if (text3.Length > 0 || text4.Length > 0)
				{
					output.Write("<th nowrap valign=top");
					output.Write(value);
					output.Write(">");
					SPHttpUtility.HtmlEncode(text3, (TextWriter)output);
					output.Write("</th>");
					if (text4.Length > 0)
					{
						output.Write("<th nowrap valign=top");
						output.Write(value);
						output.Write(">");
						SPHttpUtility.HtmlEncode(text4, (TextWriter)output);
						output.Write("</th>");
					}
				}
				output.Write("</tr>");
			}
		}
		base.Render(output);
		output.Write("<tr><td height=10>&nbsp;</td></tr>");
	}
}
