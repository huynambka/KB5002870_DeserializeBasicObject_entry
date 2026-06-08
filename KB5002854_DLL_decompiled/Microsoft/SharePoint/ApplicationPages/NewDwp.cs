using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewDwp : LayoutsPageBase
{
	public int numOfWebParts;

	protected Button btnPopulate;

	protected Table tblNewDwp;

	protected Label lbErrorMessage;

	protected CheckBox cbOverwrite;

	protected HtmlInputHidden hdnCount;

	private int maxFilenameLengthNoExt = 124;

	private DataTable dt;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2050;

	protected void SubmitBtn_Click(object sender, EventArgs e)
	{
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsValid || ((Control)(object)this).Context == null)
		{
			return;
		}
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		if (contextSite == null)
		{
			return;
		}
		SPWeb val = contextSite.OpenWeb("");
		if (val == null)
		{
			return;
		}
		SPUtility.EnsureAuthentication(val);
		SPList catalog = contextSite.GetCatalog((SPListTemplateType)113);
		if (catalog == null)
		{
			return;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		numOfWebParts = int.Parse(hdnCount.Value);
		for (int i = 0; i < numOfWebParts; i++)
		{
			if (!SPRequestParameterUtility.HasParameter(((Page)this).Request, "cb" + i, (SPRequestParameterSource)1))
			{
				continue;
			}
			text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "tb" + i, (SPRequestParameterSource)1);
			if (text.Length == 0)
			{
				lbErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NewWebPartFileNameEmptyError", new object[0]));
				return;
			}
			text2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ext" + i, (SPRequestParameterSource)1);
			text3 = text + text2;
			if (text3.Length > 128)
			{
				lbErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NewWebPartFileLengthError", new object[1] { text3 }));
				return;
			}
			try
			{
				if (SPUtilityInternal.IndexOfIllegalCharInUrlLeafName(text3) >= 0)
				{
					lbErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("FileNameContainsInvalidCharsError", new object[1] { text3 }));
					return;
				}
			}
			catch
			{
				lbErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("FileNameContainsInvalidCharsError", new object[1] { text3 }));
				return;
			}
			if (!cbOverwrite.Checked)
			{
				SPQuery val2 = new SPQuery();
				val2.ViewFields = "<FieldRef Name=\"FileLeafRef\"/>";
				val2.Query = "<Where><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">" + text3 + "</Value></Eq></Where>";
				SPListItemCollection items = catalog.GetItems(val2);
				if (((SPBaseCollection)items).Count > 0)
				{
					lbErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NewWebPartFileAlreadyExistsError", new object[1] { text3 }));
					return;
				}
			}
		}
		SPFileCollection files = val.Files;
		for (int j = 0; j < numOfWebParts; j++)
		{
			if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "cb" + j, (SPRequestParameterSource)1))
			{
				text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "tb" + j, (SPRequestParameterSource)1);
				text2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ext" + j, (SPRequestParameterSource)1);
				text3 = text + text2;
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "hdn" + j, (SPRequestParameterSource)1);
				int num = value.IndexOf(",");
				string text4 = value.Substring(0, num);
				string text5 = value.Substring(num + 1);
				text5 = text5.TrimStart();
				string s = string.Empty;
				if (text2 == ".dwp")
				{
					s = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<WebPart xmlns=\"http://schemas.microsoft.com/WebPart/v2\">\r\n\t<Assembly>";
					s += text5;
					s += "</Assembly>\r\n\t<TypeName>";
					s += text4;
					s += "</TypeName>\r\n\t<Title>";
					s += text;
					s += "</Title>\r\n</WebPart>";
				}
				else if (text2 == ".webpart")
				{
					s = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n\t<webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n\t\t<metaData>\r\n\t\t\t<type name=\"";
					s += value;
					s += "\" />\r\n\t\t\t<importErrorMessage>";
					s += SPHttpUtility.HtmlEncode(SPResource.GetString("CannotImportThisWebPart", new object[0]));
					s += "</importErrorMessage>\r\n\t\t</metaData>\r\n\t\t<data>\r\n\t\t\t<properties>\r\n\t\t\t\t<property name=\"Title\" type=\"string\">";
					s += text;
					s += "</property>\r\n\t\t\t</properties>\r\n\t\t</data>\r\n\t</webPart>\r\n</webParts>";
				}
				if (SharePointHandler.IsSafeControl(text5, text4, val))
				{
					string text6 = "_catalogs/wp/" + text3;
					UTF8Encoding uTF8Encoding = new UTF8Encoding();
					byte[] bytes = uTF8Encoding.GetBytes(s);
					byte[] array = new byte[bytes.Length + 3];
					array[0] = 239;
					array[1] = 187;
					array[2] = 191;
					bytes.CopyTo(array, 3);
					files.Add(text6, array, cbOverwrite.Checked);
				}
			}
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((LayoutsPageBase)this).SendResponseForPopUI();
		}
		else
		{
			SPUtility.Redirect(catalog.DefaultViewUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		if (contextSite != null)
		{
			SPList catalog = contextSite.GetCatalog((SPListTemplateType)113);
			if (catalog != null)
			{
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)catalog;
				lbErrorMessage.Text = string.Empty;
			}
		}
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Invalid comparison between Unknown and I4
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Invalid comparison between Unknown and I4
		dt = new DataTable();
		dt.Columns.Add(new DataColumn("Checked", typeof(bool)));
		dt.Columns.Add(new DataColumn("TypeName", typeof(string)));
		dt.Columns.Add(new DataColumn("FileName", typeof(string)));
		dt.Columns.Add(new DataColumn("FileExtension", typeof(string)));
		dt.Columns.Add(new DataColumn("AssemblyName", typeof(string)));
		dt.Columns.Add(new DataColumn("AssemblyQualifiedTypeName", typeof(string)));
		if (!((Control)(object)this).Page.IsPostBack)
		{
			Hashtable hashtable = new Hashtable();
			SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
			SPWeb val = contextSite.OpenWeb("");
			IEnumerable safeControls = SharePointHandler.GetSafeControls(val);
			foreach (Type item in safeControls)
			{
				if (!(item == typeof(ListViewWebPart)) && !(item == typeof(ListFormWebPart)) && !hashtable.ContainsKey(item) && item.IsSubclassOf(typeof(WebPart)))
				{
					EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(item, (SerializationTarget)1);
					DataRow dataRow = dt.NewRow();
					dataRow["Checked"] = false;
					dataRow["TypeName"] = item.FullName;
					dataRow["FileName"] = item.FullName.Substring(item.Namespace.Length + 1);
					if ((int)effectiveWebPartType == 1)
					{
						dataRow["FileExtension"] = ".dwp";
					}
					else if ((int)effectiveWebPartType == 2)
					{
						dataRow["FileExtension"] = ".webpart";
					}
					dataRow["AssemblyName"] = item.Assembly.FullName;
					dataRow["AssemblyQualifiedTypeName"] = item.AssemblyQualifiedName;
					dt.Rows.Add(dataRow);
					hashtable[item] = null;
				}
			}
			if (dt.Rows.Count > 0)
			{
				DataRow[] drs = dt.Select(null, "TypeName ASC");
				CreateTableUI(drs);
			}
			else
			{
				btnPopulate.Enabled = false;
				lbErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("NewWebPartNoSafeControls", new object[0]));
			}
		}
		else
		{
			numOfWebParts = int.Parse(hdnCount.Value);
			for (int i = 0; i < numOfWebParts; i++)
			{
				bool flag = SPRequestParameterUtility.HasParameter(((Page)this).Request, "cb" + i, (SPRequestParameterSource)1);
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "tb" + i, (SPRequestParameterSource)1);
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ext" + i, (SPRequestParameterSource)1);
				string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "hdn" + i, (SPRequestParameterSource)1);
				int num = value3.IndexOf(",");
				string value4 = value3.Substring(0, num);
				string text = value3.Substring(num + 1);
				text = text.TrimStart();
				DataRow dataRow2 = dt.NewRow();
				dataRow2["Checked"] = flag;
				dataRow2["TypeName"] = value4;
				dataRow2["FileName"] = value;
				dataRow2["FileExtension"] = value2;
				dataRow2["AssemblyName"] = text;
				dataRow2["AssemblyQualifiedTypeName"] = value3;
				dt.Rows.Add(dataRow2);
			}
			DataRow[] drs2 = dt.Select(null, "TypeName ASC");
			CreateTableUI(drs2);
		}
	}

	private void CreateTableUI(DataRow[] drs)
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.Scope = TableHeaderScope.Column;
		tableHeaderCell.Controls.Add(new LiteralControl("<input type=\"checkbox\" name=\"cbSelectMaster\" id=\"onetidSelectAll\" title=\"" + SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("newdwp_selectall", new object[0])) + "\" onclick=\"DoSelectChange()\" />"));
		TableHeaderCell tableHeaderCell2 = new TableHeaderCell();
		tableHeaderCell2.Scope = TableHeaderScope.Column;
		tableHeaderCell2.CssClass = "ms-vh";
		tableHeaderCell2.Wrap = false;
		tableHeaderCell2.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("newdwp_typename", new object[0]));
		TableHeaderCell tableHeaderCell3 = new TableHeaderCell();
		tableHeaderCell3.Scope = TableHeaderScope.Column;
		tableHeaderCell3.CssClass = "ms-vh";
		tableHeaderCell3.Wrap = false;
		tableHeaderCell3.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("newdwp_filename", new object[0]));
		TableHeaderCell tableHeaderCell4 = new TableHeaderCell();
		tableHeaderCell4.Scope = TableHeaderScope.Column;
		tableHeaderCell4.CssClass = "ms-vh";
		tableHeaderCell4.Wrap = false;
		tableHeaderCell4.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("newdwp_assemblyname", new object[0]));
		tableHeaderRow.Controls.Add(tableHeaderCell);
		tableHeaderRow.Controls.Add(tableHeaderCell2);
		tableHeaderRow.Controls.Add(tableHeaderCell3);
		tableHeaderRow.Controls.Add(tableHeaderCell4);
		tblNewDwp.Controls.Add(tableHeaderRow);
		int num = 0;
		string text = SPResource.GetString("FileName", new object[0]);
		string text2 = SPResource.GetString("SelectWebPart", new object[0]);
		foreach (DataRow dataRow in drs)
		{
			string text3 = (string)dataRow["TypeName"];
			string text4 = (string)dataRow["FileName"];
			string text5 = (string)dataRow["FileExtension"];
			string text6 = (string)dataRow["AssemblyName"];
			string text7 = (string)dataRow["AssemblyQualifiedTypeName"];
			TableCell tableCell = new TableCell();
			string text8 = null;
			if ((bool)dataRow["Checked"])
			{
				text8 = " checked=\"checked\"";
			}
			LiteralControl child = new LiteralControl("<input type=\"checkbox\" id=\"cb" + num + "\" name=\"cb" + num + "\" title=\"" + SPHttpUtility.HtmlEncode(text2) + "\"" + text8 + " />");
			LiteralControl child2 = new LiteralControl("<input type=\"hidden\" id=\"hdn" + num + "\" name=\"hdn" + num + "\" value=\"" + SPHttpUtility.HtmlEncode(text7) + "\" />");
			tableCell.Controls.Add(child);
			tableCell.Controls.Add(child2);
			TableCell tableCell2 = new TableCell();
			tableCell2.CssClass = "ms-propertysheet";
			tableCell2.Controls.Add(new LiteralControl("<label for=\"cb" + num + "\">" + SPHttpUtility.HtmlEncode(text3) + "</label>"));
			TableCell tableCell3 = new TableCell();
			string text9 = null;
			text9 = ((text4.Length <= maxFilenameLengthNoExt) ? text4 : text4.Substring(0, maxFilenameLengthNoExt));
			LiteralControl child3 = new LiteralControl("<input type=\"text\" id=\"tb" + num + "\" name=\"tb" + num + "\" title=\"" + SPHttpUtility.HtmlEncode(text) + "\" value=\"" + SPHttpUtility.HtmlEncode(text9) + "\" style=\"UserInput\" />");
			tableCell3.Controls.Add(child3);
			LiteralControl child4 = new LiteralControl("<input type=\"hidden\" id=\"ext" + num + "\" name=\"ext" + num + "\" value=\"" + SPHttpUtility.HtmlEncode(text5) + "\" />");
			LiteralControl literalControl = new LiteralControl();
			literalControl.ID = "ext" + num;
			tableCell3.Controls.Add(literalControl);
			tableCell3.Controls.Add(child4);
			tableCell3.CssClass = "ms-propertysheet";
			tableCell3.Attributes["dir"] = "ltr";
			tableCell3.Wrap = false;
			TableCell tableCell4 = new TableCell();
			tableCell4.CssClass = "ms-propertysheet";
			tableCell4.Text = SPHttpUtility.HtmlEncode(text6);
			TableRow tableRow = new TableRow();
			tableRow.Controls.Add(tableCell);
			tableRow.Controls.Add(tableCell2);
			tableRow.Controls.Add(tableCell3);
			tableRow.Controls.Add(tableCell4);
			tableRow.ID = "row" + num;
			tblNewDwp.Controls.Add(tableRow);
			literalControl.Text = "<label for=\"tb" + num + "\" id=\"" + literalControl.ClientID + "\">" + SPHttpUtility.HtmlEncode(text5) + "</label>";
			num++;
		}
		numOfWebParts = num;
		hdnCount.Value = num.ToString();
		btnPopulate.Enabled = true;
	}
}
