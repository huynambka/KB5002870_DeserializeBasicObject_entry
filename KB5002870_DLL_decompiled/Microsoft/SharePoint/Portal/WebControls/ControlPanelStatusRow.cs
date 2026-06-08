using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ControlPanelStatusRow : Control
{
	protected const int MaxColumns = 4;

	public bool AllowScriptInUrl;

	public string LabelImageUrl = string.Empty;

	public string LabelNavigateUrl = string.Empty;

	public string LabelClientOnClickScript = string.Empty;

	public string LabelColor = string.Empty;

	public string Value1ImageUrl = string.Empty;

	public string Value1NavigateUrl = string.Empty;

	public string Value1ClientOnClickScript = string.Empty;

	public string Value1Color = string.Empty;

	public bool EncodeValue1 = true;

	public string Value2ImageUrl = string.Empty;

	public string Value2NavigateUrl = string.Empty;

	public string Value2ClientOnClickScript = string.Empty;

	public string Value2Color = string.Empty;

	public bool EncodeValue2 = true;

	public string Value3ImageUrl = string.Empty;

	public string Value3NavigateUrl = string.Empty;

	public string Value3ClientOnClickScript = string.Empty;

	public string Value3Color = string.Empty;

	public bool EncodeValue3 = true;

	public string Label
	{
		get
		{
			object obj = ViewState["Label"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Label"] = value;
		}
	}

	public LocStringId LabelLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["LabelLocId"];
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
			ViewState["LabelLocId"] = value;
			Label = StringResourceManager.GetString(value);
		}
	}

	public int LabelLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)LabelLocId;
		}
		set
		{
			LabelLocId = (LocStringId)value;
		}
	}

	public string LabelImageUrlFileName
	{
		get
		{
			object obj = ViewState["LabelImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["LabelImageUrlFileName"] = value;
			LabelImageUrlFileContext = LabelImageUrlFileContext;
		}
	}

	public ResourceFileContext LabelImageUrlFileContext
	{
		get
		{
			object obj = ViewState["LabelImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["LabelImageUrlFileContext"] = value;
			if (LabelImageUrlFileName != null && LabelImageUrlFileName.Length > 0)
			{
				LabelImageUrl = ResourceFilePath.GetResourceFileUrl(value, LabelImageUrlFileName);
			}
			else
			{
				LabelImageUrl = string.Empty;
			}
		}
	}

	public string LabelNavigateUrlFileName
	{
		get
		{
			object obj = ViewState["LabelNavigateUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["LabelNavigateUrlFileName"] = value;
			LabelNavigateUrlFileContext = LabelNavigateUrlFileContext;
		}
	}

	public ResourceFileContext LabelNavigateUrlFileContext
	{
		get
		{
			object obj = ViewState["LabelNavigateUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["LabelNavigateUrlFileContext"] = value;
			if (LabelNavigateUrlFileName != null && LabelNavigateUrlFileName.Length > 0)
			{
				LabelNavigateUrl = ResourceFilePath.GetResourceFileUrl(value, LabelNavigateUrlFileName);
			}
			else
			{
				LabelNavigateUrl = string.Empty;
			}
		}
	}

	public string Value1
	{
		get
		{
			object obj = ViewState["Value1"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value1"] = value;
		}
	}

	public LocStringId Value1LocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["Value1LocId"];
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
			ViewState["Value1LocId"] = value;
			Value1 = StringResourceManager.GetString(value);
		}
	}

	public int Value1LocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)Value1LocId;
		}
		set
		{
			Value1LocId = (LocStringId)value;
		}
	}

	public string Value1ImageUrlFileName
	{
		get
		{
			object obj = ViewState["Value1ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value1ImageUrlFileName"] = value;
			Value1ImageUrlFileContext = Value1ImageUrlFileContext;
		}
	}

	public ResourceFileContext Value1ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["Value1ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["Value1ImageUrlFileContext"] = value;
			if (Value1ImageUrlFileName != null && Value1ImageUrlFileName.Length > 0)
			{
				Value1ImageUrl = ResourceFilePath.GetResourceFileUrl(value, Value1ImageUrlFileName);
			}
			else
			{
				Value1ImageUrl = string.Empty;
			}
		}
	}

	public string Value1NavigateUrlFileName
	{
		get
		{
			object obj = ViewState["Value1NavigateUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value1NavigateUrlFileName"] = value;
			Value1NavigateUrlFileContext = Value1NavigateUrlFileContext;
		}
	}

	public ResourceFileContext Value1NavigateUrlFileContext
	{
		get
		{
			object obj = ViewState["Value1NavigateUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["Value1NavigateUrlFileContext"] = value;
			if (Value1NavigateUrlFileName != null && Value1NavigateUrlFileName.Length > 0)
			{
				Value1NavigateUrl = ResourceFilePath.GetResourceFileUrl(value, Value1NavigateUrlFileName);
			}
			else
			{
				Value1NavigateUrl = string.Empty;
			}
		}
	}

	public string Value2
	{
		get
		{
			object obj = ViewState["Value2"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value2"] = value;
		}
	}

	public LocStringId Value2LocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["Value2LocId"];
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
			ViewState["Value2LocId"] = value;
			Value2 = StringResourceManager.GetString(value);
		}
	}

	public int Value2LocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)Value2LocId;
		}
		set
		{
			Value2LocId = (LocStringId)value;
		}
	}

	public string Value2ImageUrlFileName
	{
		get
		{
			object obj = ViewState["Value2ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value2ImageUrlFileName"] = value;
			Value2ImageUrlFileContext = Value2ImageUrlFileContext;
		}
	}

	public ResourceFileContext Value2ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["Value2ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["Value2ImageUrlFileContext"] = value;
			if (Value2ImageUrlFileName != null && Value2ImageUrlFileName.Length > 0)
			{
				Value2ImageUrl = ResourceFilePath.GetResourceFileUrl(value, Value2ImageUrlFileName);
			}
			else
			{
				Value2ImageUrl = string.Empty;
			}
		}
	}

	public string Value2NavigateUrlFileName
	{
		get
		{
			object obj = ViewState["Value2NavigateUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value2NavigateUrlFileName"] = value;
			Value2NavigateUrlFileContext = Value2NavigateUrlFileContext;
		}
	}

	public ResourceFileContext Value2NavigateUrlFileContext
	{
		get
		{
			object obj = ViewState["Value2NavigateUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["Value2NavigateUrlFileContext"] = value;
			if (Value2NavigateUrlFileName != null && Value2NavigateUrlFileName.Length > 0)
			{
				Value2NavigateUrl = ResourceFilePath.GetResourceFileUrl(value, Value2NavigateUrlFileName);
			}
			else
			{
				Value2NavigateUrl = string.Empty;
			}
		}
	}

	public string Value3
	{
		get
		{
			object obj = ViewState["Value3"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value3"] = value;
		}
	}

	public LocStringId Value3LocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["Value3LocId"];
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
			ViewState["Value3LocId"] = value;
			Value3 = StringResourceManager.GetString(value);
		}
	}

	public int Value3LocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)Value3LocId;
		}
		set
		{
			Value3LocId = (LocStringId)value;
		}
	}

	public string Value3ImageUrlFileName
	{
		get
		{
			object obj = ViewState["Value3ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value3ImageUrlFileName"] = value;
			Value3ImageUrlFileContext = Value3ImageUrlFileContext;
		}
	}

	public ResourceFileContext Value3ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["Value3ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["Value3ImageUrlFileContext"] = value;
			if (Value3ImageUrlFileName != null && Value3ImageUrlFileName.Length > 0)
			{
				Value3ImageUrl = ResourceFilePath.GetResourceFileUrl(value, Value3ImageUrlFileName);
			}
			else
			{
				Value3ImageUrl = string.Empty;
			}
		}
	}

	public string Value3NavigateUrlFileName
	{
		get
		{
			object obj = ViewState["Value3NavigateUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Value3NavigateUrlFileName"] = value;
			Value3NavigateUrlFileContext = Value3NavigateUrlFileContext;
		}
	}

	public ResourceFileContext Value3NavigateUrlFileContext
	{
		get
		{
			object obj = ViewState["Value3NavigateUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["Value3NavigateUrlFileContext"] = value;
			if (Value3NavigateUrlFileName != null && Value3NavigateUrlFileName.Length > 0)
			{
				Value3NavigateUrl = ResourceFilePath.GetResourceFileUrl(value, Value3NavigateUrlFileName);
			}
			else
			{
				Value3NavigateUrl = string.Empty;
			}
		}
	}

	public string GetValueColumnID(int columnIndex)
	{
		return ID + "_" + columnIndex.ToString(CultureInfo.InvariantCulture);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!(Parent is ControlPanelStatusTable controlPanelStatusTable))
		{
			throw new InvalidOperationException("The parent\tcontrol\tof a ControlPanelStatusRow control must\tbe a ControlPanelStatusTable control.");
		}
		if (!controlPanelStatusTable.Visible || !Visible)
		{
			return;
		}
		int num = 0;
		if (ShouldShowTableCell(Value3, Value3ImageUrl))
		{
			num = 4;
		}
		else if (ShouldShowTableCell(Value2, Value2ImageUrl))
		{
			num = 3;
		}
		else if (ShouldShowTableCell(Value1, Value1ImageUrl))
		{
			num = 2;
		}
		else if (ShouldShowTableCell(Label, LabelImageUrl))
		{
			num = 1;
		}
		if (num <= 0)
		{
			return;
		}
		output.Write("<tr><td>&nbsp;</td>");
		WriteTableCell(output, Label, LabelColor, LabelImageUrl, LabelNavigateUrl, LabelClientOnClickScript, "ms-formlabel", "ms-propertysheet", fUseNonLinkTH: true, 1, num, fEncode: true);
		if (num > 1)
		{
			WriteTableCell(output, Value1, Value1Color, Value1ImageUrl, Value1NavigateUrl, Value1ClientOnClickScript, "ms-propertysheet", "ms-propertysheet", fUseNonLinkTH: false, 2, num, EncodeValue1);
			if (num > 2)
			{
				WriteTableCell(output, Value2, Value2Color, Value2ImageUrl, Value2NavigateUrl, Value2ClientOnClickScript, "ms-propertysheet", "ms-propertysheet", fUseNonLinkTH: false, 3, num, EncodeValue2);
				if (num > 3)
				{
					WriteTableCell(output, Value3, Value3Color, Value3ImageUrl, Value3NavigateUrl, Value3ClientOnClickScript, "ms-propertysheet", "ms-propertysheet", fUseNonLinkTH: false, 4, num, EncodeValue3);
				}
			}
		}
		output.Write("</tr>");
	}

	private bool ShouldShowTableCell(string strText, string strImageUrl)
	{
		if (strText != null || !string.IsNullOrEmpty(strImageUrl))
		{
			return true;
		}
		return false;
	}

	private void WriteTableCell(HtmlTextWriter output, string strText, string strColor, string strImageUrl, string strNavigateUrl, string strOnclickScript, string strNonLinkClassName, string strLinkClassName, bool fUseNonLinkTH, int nThisColumn, int cColumnsToShow, bool fEncode)
	{
		string value = "td";
		string text = null;
		if (strNavigateUrl != null && strNavigateUrl.Length > 0)
		{
			text = strLinkClassName;
		}
		else
		{
			if (fUseNonLinkTH)
			{
				value = "th scope='row'";
			}
			text = strNonLinkClassName;
		}
		output.Write('<');
		output.Write(value);
		output.Write(" valign=top");
		checked
		{
			if (1 == nThisColumn)
			{
				HttpEncodingUtility.HtmlAttributeEncode("id", ID, output);
			}
			else
			{
				HttpEncodingUtility.HtmlAttributeEncode("id", GetValueColumnID(nThisColumn - 1), output);
			}
			HttpEncodingUtility.HtmlAttributeEncode("class", text, output);
			if (nThisColumn == cColumnsToShow && cColumnsToShow < 4)
			{
				int num = 4 - nThisColumn + 1;
				output.Write(" colspan=");
				output.Write(num.ToString(NumberFormatInfo.CurrentInfo));
			}
			output.Write('>');
			if (strNavigateUrl != null && strNavigateUrl.Length > 0)
			{
				output.Write("<a ");
				output.Write(' ');
				output.Write("href");
				output.Write("=\"");
				if (AllowScriptInUrl)
				{
					HttpEncodingUtility.HtmlAttributeEncode(strNavigateUrl, output);
				}
				else
				{
					SPHttpUtility.HtmlUrlAttributeEncode(strNavigateUrl, (TextWriter)output);
				}
				output.Write('"');
				if (strOnclickScript != null && strOnclickScript.Length > 0)
				{
					HttpEncodingUtility.HtmlAttributeEncode("onclick", strOnclickScript, output);
				}
				output.Write('>');
			}
			if (strImageUrl != null && strImageUrl.Length > 0)
			{
				output.Write("<img alt=\"\"\tborder=0 ");
				HttpEncodingUtility.HtmlUrlAttributeEncode("src", strImageUrl, output);
				output.Write('>');
			}
			if (strColor != null && strColor.Length > 0)
			{
				output.Write("<font\t");
				HttpEncodingUtility.HtmlAttributeEncode("color", strColor, output);
				output.Write('>');
			}
			if (fEncode)
			{
				SPHttpUtility.HtmlEncode(strText, (TextWriter)output);
			}
			else
			{
				output.Write(strText);
			}
			if (strColor != null && strColor.Length > 0)
			{
				output.Write("</font>");
			}
			if (strNavigateUrl != null && strNavigateUrl.Length > 0)
			{
				output.Write("</a>");
			}
			output.Write("</");
			output.Write(value);
			output.Write('>');
		}
	}
}
