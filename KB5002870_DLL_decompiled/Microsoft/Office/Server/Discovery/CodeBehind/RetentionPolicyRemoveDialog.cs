using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class RetentionPolicyRemoveDialog : LayoutsPageBase
{
	protected Literal policyName;

	protected HtmlButton okButton;

	protected HtmlGenericControl usedInAssociationsMessage;

	protected Label errorMessage;

	private int PolicyListItemId
	{
		get
		{
			if (int.TryParse(((Page)this).Request.QueryString["ID"], out var result))
			{
				return result;
			}
			throw new InvalidOperationException("Policy ID parameter expected");
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		okButton.ServerClick += okButton_Click;
		using SPPolicyStore sPPolicyStore = new SPPolicyStore(SPContext.Current.Web);
		policyName.Text = GetPolicyDefinition(sPPolicyStore).Name;
		usedInAssociationsMessage.Visible = sPPolicyStore.HasPolicyAssociations(PolicyListItemId);
	}

	private SPPolicyDefinition GetPolicyDefinition(SPPolicyStore store)
	{
		SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)store.GetPolicyDefinition(PolicyListItemId);
		if (sPPolicyDefinition == null)
		{
			throw new InvalidOperationException("Policy with such ID not found");
		}
		return sPPolicyDefinition;
	}

	private void okButton_Click(object sender, EventArgs e)
	{
		//IL_003f: Expected O, but got Unknown
		using (SPPolicyStore sPPolicyStore = new SPPolicyStore(SPContext.Current.Web))
		{
			HttpContext.Current.Items.Add("ForceDelete", true);
			try
			{
				sPPolicyStore.DeletePolicyDefinition(GetPolicyDefinition(sPPolicyStore).Identity);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				errorMessage.Text = ((((Exception)(object)ex2).InnerException is SPException) ? ((Exception)(object)ex2).InnerException.Message : ((Exception)(object)ex2).Message);
				return;
			}
			finally
			{
				HttpContext.Current.Items.Remove("ForceDelete");
			}
		}
		Close();
	}

	private void Close()
	{
		string text = "\r\n            function closeTemplatePickerDialog()\r\n            {\r\n                SP.UI.ModalDialog.commonModalDialogClose(SP.UI.DialogResult.OK);\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('closeTemplatePickerDialog');\r\n            ";
		SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__dialogCloseScript", text);
	}
}
