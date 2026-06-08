using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PublishRankingModel : Page
{
	protected const string pageTitle = "Ranking model destination";

	protected const string destinationChoiceMsg = "Select where you want to publish the model to";

	protected const string currentWebMsg = "Current site (available by default)";

	protected const string siteCollectionMsg = "Current site collection";

	protected const string ssaLevelMsg = "All site collections";

	protected const string tenantMsg = "Current tenant";

	protected const string anotherWebMsg = "Another web at Url";

	protected const string doneMsg = "Publish";

	protected const string cancelMsg = "Cancel";

	protected const string successMsg = "Ranking model successfully published";

	protected const string returnMsg = "Return to ranking model listing";

	protected const string okMsg = "OK";

	protected const string unexpectedErrorMsg = "Unexpected error";

	protected const string invalidTenantAdminUrl = "Invalid tenant admin site URL";

	protected const string tenantAdminSiteMsg = "Provide the tenant admin site URL: ";

	protected const string modelIDParameter = "modelID";

	protected Label labelDestinationChoiceMsg;

	protected RadioButton radiobuttonCurrentWeb;

	protected RadioButton radiobuttonSiteCollection;

	protected RadioButton radiobuttonGlobalSSA;

	protected RadioButton radiobuttonGlobalTenant;

	protected TextBox txtboxTenantAdminSite;

	protected Label labelTenantAdminSite;

	protected Button buttonPublish;

	protected TextBox txtBoxSuccessMsg;

	protected Button buttonReturn;

	protected PageLevelError pageLevelError;

	protected Button buttonOK;

	private SearchServiceApplicationProxy _searchAppProxy;

	protected Guid _rankingModelId;

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>  \r\nfunction TenantAdminInfo(option)\r\n{\r\n    var button0 = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(radiobuttonSiteCollection.ClientID));
		stringBuilder.Append("');\r\n    var button1 = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(radiobuttonGlobalTenant.ClientID));
		stringBuilder.Append("');\r\n    var button2 = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(radiobuttonGlobalSSA.ClientID));
		stringBuilder.Append("');\r\n    var txtBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxTenantAdminSite.ClientID));
		stringBuilder.Append("');\r\n    var labelBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(labelTenantAdminSite.ClientID));
		stringBuilder.Append("');\r\n    if (option == 0)\r\n    {\r\n        button0.checked = true;\r\n        button1.checked = false;\r\n        button2.checked = false;\r\n        txtBox.style.display = 'none';\r\n        labelBox.style.display = 'none';\r\n    }\r\n    else if (option == 1)\r\n    {\r\n        button0.checked = false;\r\n        button1.checked = true;\r\n        button2.checked = false;\r\n        txtBox.style.display = 'inline';\r\n        labelBox.style.display = 'inline';\r\n        txtBox.value = '';\r\n    }\r\n    else if (option == 2)\r\n    {\r\n        button2.checked = true;\r\n        button0.checked = false;\r\n        button1.checked = false;\r\n        txtBox.style.display = 'none';\r\n        labelBox.style.display = 'none';\r\n    }    \r\n}\r\n                </script>\r\n");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__PublishRankingModel__", stringBuilder.ToString());
	}

	protected override void OnLoad(EventArgs e)
	{
		RegisterScripts();
		txtboxTenantAdminSite.Attributes.Add("style", "display:none");
		labelTenantAdminSite.Attributes.Add("style", "display:none");
		labelTenantAdminSite.Text = "Provide the tenant admin site URL: ";
		radiobuttonSiteCollection.Attributes.Add("onclick", "javascript:TenantAdminInfo(0);return true;");
		radiobuttonGlobalTenant.Attributes.Add("onclick", "javascript:TenantAdminInfo(1);return true;");
		radiobuttonGlobalSSA.Attributes.Add("onclick", "javascript:TenantAdminInfo(2);return true;");
	}

	protected override void OnInit(EventArgs e)
	{
		_rankingModelId = Guid.Empty;
		if (!Guid.TryParse(base.Request.QueryString["modelID"], out _rankingModelId))
		{
			throw new InvalidDataException();
		}
		_searchAppProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		Page.Header.Title = "Ranking model destination";
		labelDestinationChoiceMsg.Text = "Select where you want to publish the model to";
		labelDestinationChoiceMsg.Font.Bold = true;
		labelDestinationChoiceMsg.Font.Size = 10;
		radiobuttonCurrentWeb.Text = "Current site (available by default)";
		radiobuttonCurrentWeb.Checked = true;
		radiobuttonCurrentWeb.Enabled = false;
		radiobuttonSiteCollection.Text = "Current site collection";
		radiobuttonSiteCollection.Checked = true;
		radiobuttonGlobalSSA.Text = "All site collections";
		radiobuttonGlobalSSA.Checked = false;
		radiobuttonGlobalTenant.Text = "Current tenant";
		radiobuttonGlobalTenant.Checked = false;
		if (IsTenantised())
		{
			radiobuttonGlobalSSA.Attributes.Add("style", "display:none");
		}
		else
		{
			radiobuttonGlobalTenant.Attributes.Add("style", "display:none");
		}
		buttonPublish.Click += buttonPublish_Click;
		buttonPublish.Text = "Publish";
		txtBoxSuccessMsg.Visible = false;
		txtBoxSuccessMsg.Enabled = true;
		txtBoxSuccessMsg.ReadOnly = true;
		buttonReturn.Text = "Cancel";
		buttonReturn.Click += buttonReturn_Click;
		((Control)(object)pageLevelError).Visible = false;
		buttonOK.Visible = false;
		buttonOK.Text = "OK";
		buttonOK.Click += buttonOK_Click;
	}

	private bool IsTenantised()
	{
		Guid tenantId = RankerTuningUtils.TenantId;
		if (tenantId != RankerTuningConstants.DefaultTenantId)
		{
			return tenantId != Guid.Empty;
		}
		return false;
	}

	private void buttonReturn_Click(object sender, EventArgs e)
	{
		string text = "ModelSelection.aspx";
		SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
	}

	private void buttonPublish_Click(object sender, EventArgs e)
	{
		try
		{
			string errorMsg;
			SearchObjectOwner ownerForChoice = GetOwnerForChoice(out errorMsg);
			if (ownerForChoice == null)
			{
				DisplayError(string.IsNullOrEmpty(errorMsg) ? "Unexpected error" : errorMsg);
				return;
			}
			RemoteRanking remoteRanking = new RemoteRanking(_searchAppProxy, ownerForChoice, RankingFilter.Administration);
			RemoteRankingTuner remoteRankingTuner = new RemoteRankingTuner(_searchAppProxy, RankerTuningUtils.SearchObjectOwner);
			Microsoft.Office.Server.Search.Administration.RankingModel rankingModel = remoteRankingTuner.GetAllRankingModels(includeDrafts: false).Find((Microsoft.Office.Server.Search.Administration.RankingModel x) => x.ID == _rankingModelId);
			if (rankingModel == null)
			{
				SPUtility.TransferToErrorPage("Unexpected error");
			}
			RankingModelParser rankingModelParser = new RankingModelParser(rankingModel.RankingModelXML, remoteRankingTuner.FriendlyNameToPidMap(), RankerTuningConstants.RestrictToLinearModels);
			Guid newModelID = Guid.NewGuid();
			string internalModelXML = rankingModelParser.NewTunableModelFromRanker(newModelID);
			string rankingModelXml = RankingModelParser.UpdateRankingModelNameAndDescription(internalModelXML, rankingModel.Name, rankingModel.Description);
			Microsoft.Office.Server.Search.Administration.RankingModel rankingModel2 = remoteRanking.RankingModels.CreateFromXML(rankingModelXml);
			txtBoxSuccessMsg.Height = Unit.Point(150);
			txtBoxSuccessMsg.Width = Unit.Point(300);
			txtBoxSuccessMsg.TextMode = TextBoxMode.MultiLine;
			txtBoxSuccessMsg.Wrap = false;
			txtBoxSuccessMsg.Visible = true;
			txtBoxSuccessMsg.Text = string.Format("{0}\nNew model Details:\n\tModelName: {1}\n\tModeGuid: {2}", "Ranking model successfully published", rankingModel2.Name, rankingModel2.ID);
			buttonReturn.Text = "Return to ranking model listing";
			radiobuttonSiteCollection.Checked = true;
			radiobuttonGlobalSSA.Checked = false;
			radiobuttonGlobalTenant.Checked = false;
		}
		catch (Exception ex)
		{
			DisplayError(ex.Message);
		}
	}

	private SearchObjectOwner GetOwnerForChoice(out string errorMsg)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		errorMsg = string.Empty;
		if (radiobuttonSiteCollection.Checked)
		{
			return new SearchObjectOwner(SearchObjectLevel.SPSite, SPContext.Current.Web);
		}
		if (radiobuttonGlobalSSA.Checked)
		{
			return new SearchObjectOwner(SearchObjectLevel.Ssa, SPContext.Current.Web);
		}
		if (radiobuttonGlobalTenant.Checked)
		{
			string text = txtboxTenantAdminSite.Text;
			if (string.IsNullOrEmpty(text))
			{
				errorMsg = "Invalid tenant admin site URL";
				return null;
			}
			SPSite val = new SPSite(text);
			if ((int)val.AdministrationSiteType != 1)
			{
				errorMsg = "Invalid tenant admin site URL";
				return null;
			}
			return new SearchObjectOwner(SearchObjectLevel.SPSiteSubscription, val.RootWeb);
		}
		return null;
	}

	private void buttonOK_Click(object sender, EventArgs e)
	{
		((Control)(object)pageLevelError).Visible = false;
		buttonOK.Visible = false;
		radiobuttonSiteCollection.Enabled = true;
		radiobuttonGlobalSSA.Enabled = true;
		radiobuttonGlobalTenant.Enabled = true;
		radiobuttonSiteCollection.Checked = true;
		radiobuttonGlobalSSA.Checked = false;
		radiobuttonGlobalTenant.Checked = false;
		txtBoxSuccessMsg.Visible = false;
	}

	private void DisplayError(string message)
	{
		((Control)(object)pageLevelError).Visible = true;
		pageLevelError.ErrorText = message;
		buttonOK.Visible = true;
		radiobuttonSiteCollection.Enabled = false;
		radiobuttonGlobalSSA.Enabled = false;
		radiobuttonGlobalTenant.Enabled = false;
		radiobuttonSiteCollection.Checked = true;
		radiobuttonGlobalSSA.Checked = false;
		radiobuttonGlobalTenant.Checked = false;
	}
}
