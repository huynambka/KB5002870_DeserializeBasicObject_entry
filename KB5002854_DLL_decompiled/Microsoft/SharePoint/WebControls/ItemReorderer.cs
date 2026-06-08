using System;
using System.Collections.Specialized;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class ItemReorderer : Control, IPostBackDataHandler
{
	private string m_group = "Default";

	private int m_order = -1;

	private string m_toolTip;

	public string Group
	{
		get
		{
			return m_group;
		}
		set
		{
			if (value == null || value.Length == 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_group = value;
		}
	}

	public int Order
	{
		get
		{
			return m_order;
		}
		set
		{
			if (value < -2 || value == 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_order = value;
		}
	}

	public string ToolTip
	{
		get
		{
			return m_toolTip;
		}
		set
		{
			m_toolTip = value;
		}
	}

	public void RaisePostDataChangedEvent()
	{
	}

	public bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		string text = values[UniqueID];
		if (text == null)
		{
			m_order = -1;
			return false;
		}
		if (!int.TryParse(text, out var result) || result <= 0)
		{
			ULS.SendTraceTag(946155891u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Item reorder error: invalid order {0}\n", new object[1] { text });
			throw new SPException(SPResource.GetString("UnknownError", new object[0]));
		}
		Order = result;
		return false;
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (ToolTip == null || ToolTip.Length == 0)
		{
			throw new ArgumentException("ToolTip");
		}
		ScriptLink.Register((Control)this, Page, "groupeditempicker.js", false);
		SPPageContentManager.RegisterArrayDeclaration(Page, "Ir_" + SPHttpUtility.EcmaScriptStringLiteralEncode(Group), "new Array(\"" + ClientID + "\"," + ((Order == -1) ? 10000 : Order) + ")");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Remove(0, stringBuilder.Length);
		stringBuilder.Append("IrInitialize(Ir_");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Group));
		stringBuilder.Append(");");
		SPPageContentManager.RegisterStartupScript(Page, typeof(ItemReorderer), "Ir_" + Group + "_cs", stringBuilder.ToString());
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.WriteBeginTag("select");
		writer.WriteAttribute("id", ClientID);
		writer.WriteAttribute("name", UniqueID);
		writer.WriteAttribute("title", SPHttpUtility.HtmlEncode(ToolTip));
		writer.WriteAttribute("onchange", "IrReorder(this, Ir_" + SPHttpUtility.EcmaScriptStringLiteralEncode(Group) + ")");
		writer.Write('>');
		writer.WriteEndTag("select");
		base.Render(writer);
	}
}
