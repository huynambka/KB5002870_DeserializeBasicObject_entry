using System;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserSolutionsPage : GlobalAdminPageBase
{
	protected RadioButton RadLocal;

	protected RadioButton RadRemote;

	protected ListBox LbBlockedSolutions;

	protected HtmlInputFile InputSolutionFile;

	protected TextBox TxtMessage;

	protected HtmlInputHidden HdnOperation;

	protected InputFormRequiredFieldValidator ReqInputFile;

	protected InputFormCustomValidator CusInputFile;

	private SPBlockedSolution newSolution;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			SPUserCodeService local = SPUserCodeService.Local;
			RadLocal.Checked = local.UseLocalServerOnly;
			RadRemote.Checked = !local.UseLocalServerOnly;
			PopulateBlockedSolutionsList();
		}
	}

	public override void Validate()
	{
		if (HdnOperation.Value == "block")
		{
			((WebControl)(object)ReqInputFile).Enabled = true;
			((WebControl)(object)CusInputFile).Enabled = true;
		}
		else
		{
			((WebControl)(object)ReqInputFile).Enabled = false;
			((WebControl)(object)CusInputFile).Enabled = false;
		}
		base.Validate();
	}

	protected void ValidateFile(object source, ServerValidateEventArgs args)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		HttpPostedFile postedFile = InputSolutionFile.PostedFile;
		string fileName = postedFile.FileName;
		if (postedFile.ContentLength <= 0 || string.IsNullOrEmpty(fileName))
		{
			args.IsValid = false;
			((BaseValidator)(object)CusInputFile).ErrorMessage = SPResource.GetString("UserSolutionsFileEmpty", new object[0]);
			return;
		}
		try
		{
			byte[] array = new byte[postedFile.ContentLength];
			postedFile.InputStream.Read(array, 0, array.Length);
			string solutionSignatureFromFile = SPUserCodeService.GetSolutionSignatureFromFile(array);
			newSolution = new SPBlockedSolution(fileName, solutionSignatureFromFile, TxtMessage.Text);
			if (SPUserCodeService.Local.BlockedSolutions.Contains(newSolution))
			{
				args.IsValid = false;
				((BaseValidator)(object)CusInputFile).ErrorMessage = SPResource.GetString("UserSolutionsAlreadyBlocked", new object[0]);
			}
			else
			{
				args.IsValid = true;
			}
		}
		catch (ArgumentException ex)
		{
			args.IsValid = false;
			((BaseValidator)(object)CusInputFile).ErrorMessage = ex.Message;
		}
	}

	protected void BtnBlock_Click(object sender, EventArgs e)
	{
		if (base.IsValid && newSolution != null)
		{
			SPUserCodeService.Local.BlockedSolutions.Add(newSolution);
			TxtMessage.Text = string.Empty;
			PopulateBlockedSolutionsList();
		}
	}

	protected void BtnRemove_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			string selectedValue = LbBlockedSolutions.SelectedValue;
			SPUserCodeService.Local.BlockedSolutions.Remove(selectedValue);
			PopulateBlockedSolutionsList();
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			SPUserCodeService local = SPUserCodeService.Local;
			local.UseLocalServerOnly = RadLocal.Checked;
			((SPPersistedObject)local).Update();
			RedirectOnOK();
		}
	}

	private void PopulateBlockedSolutionsList()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentCulture;
		dataTable.Columns.Add(new DataColumn("Signature-Message", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Signature", typeof(string)));
		SPBlockedSolutionCollection blockedSolutions = SPUserCodeService.Local.BlockedSolutions;
		foreach (SPBlockedSolution item in blockedSolutions)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = item.FileName + " - " + item.Signature + " - " + item.Message;
			dataRow[1] = item.Signature;
			dataTable.Rows.Add(dataRow);
		}
		LbBlockedSolutions.DataSource = dataTable;
		LbBlockedSolutions.DataTextField = "Signature-Message";
		LbBlockedSolutions.DataValueField = "Signature";
		LbBlockedSolutions.DataBind();
	}
}
