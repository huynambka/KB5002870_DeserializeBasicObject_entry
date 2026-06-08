using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormClientButtonAtBottom : Button
{
	public string ClientOnClickScript = string.Empty;

	public LocStringId TextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextLocId"];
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
			ViewState["TextLocId"] = value;
			base.Text = StringResourceManager.GetString(value);
		}
	}

	public int TextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextLocId;
		}
		set
		{
			TextLocId = (LocStringId)value;
		}
	}

	public LocStringId AccessKeyLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["AccessKeyLocId"];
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
			ViewState["AccessKeyLocId"] = value;
			AccessKey = StringResourceManager.GetString(value);
		}
	}

	public int AccessKeyLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)AccessKeyLocId;
		}
		set
		{
			AccessKeyLocId = (LocStringId)value;
		}
	}

	public bool ButtonType
	{
		get
		{
			object obj = ViewState["ButtonType"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ButtonType"] = value;
		}
	}

	public InputFormClientButtonAtBottom()
	{
		CssClass = "";
		base.Attributes.Add("DisableOnPost", "true");
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (SearchCommon.IsIE55Plus(Page.Request.Browser))
		{
			if (CssClass == null || CssClass.Length < 1)
			{
				CssClass = "ms-ButtonHeightWidth2";
			}
			else
			{
				CssClass += " ms-ButtonHeightWidth2";
			}
		}
		else
		{
			base.Text = StringUtils.AddButtonLabelPadding(base.Text);
		}
		base.Render(output);
		output.Write("&nbsp;");
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (ButtonType)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "button");
		}
		if (ClientOnClickScript != null && ClientOnClickScript.Length > 0)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, ClientOnClickScript.Replace("%POSTBACK%", Page.ClientScript.GetPostBackEventReference(this, "")));
		}
		base.AddAttributesToRender(writer);
	}
}
