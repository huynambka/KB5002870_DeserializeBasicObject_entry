using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.RankerTuning;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddQueryToSet : Page
{
	protected const string modelIDParameter = "modelId";

	protected const string userQueryParameter = "userQuery";

	protected const string existingQuerySetMsg = "Existing judgment set";

	protected const string newQuerySetMsg = "New judgment set";

	protected const string addQueryMsg = "Add query";

	protected const string cancelMsg = "Cancel";

	protected RadioButton radiobuttonExistingQuerySet;

	protected DropDownList ddlExistingQuerySets;

	protected RadioButton radiobuttonNewQuerySet;

	protected TextBox txtboxNewQuerySet;

	protected Button buttonAddQuery;

	protected Button buttonCancelSampling;

	protected TextBox txtboxQueryString;

	protected Guid _rankingModelId;

	protected static string radioButtonGroupName = "adhocQueryAddOptions";

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>  \r\nfunction AddQuery()\r\n{\r\n    var arrRetVal = new Array();\r\n    arrRetVal[0] = '-1';  \r\n    var radioButton = document.getElementById('");
		stringBuilder.Append(radiobuttonExistingQuerySet.ClientID);
		stringBuilder.Append("');    \r\n    if (radioButton.checked)\r\n    {            \r\n        arrRetVal[0] = 1;\r\n        var dropDownList = document.getElementById('");
		stringBuilder.Append(ddlExistingQuerySets.ClientID);
		stringBuilder.Append("');\r\n        arrRetVal[1] = dropDownList.options[dropDownList.selectedIndex].text\r\n    }\r\n    else\r\n    {\r\n        arrRetVal[0] = 0;\r\n        var txtBox = document.getElementById('");
		stringBuilder.Append(txtboxNewQuerySet.ClientID);
		stringBuilder.Append("');\r\n        arrRetVal[1] = txtBox.value;\r\n    }\r\n    var queryStringBox = document.getElementById('");
		stringBuilder.Append(txtboxQueryString.ClientID);
		stringBuilder.Append("');   \r\n    arrRetVal[2] = queryStringBox.value;\r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(1, arrRetVal);\r\n    }\r\n}\r\nfunction Cancel()\r\n{               \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(-1, null);\r\n    }      \r\n}     \r\n                </script>\r\n");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__AddQueryToSet__", stringBuilder.ToString());
	}

	protected override void OnInit(EventArgs e)
	{
		_rankingModelId = Guid.Parse(base.Request.QueryString["modelId"]);
		radiobuttonExistingQuerySet.Text = "Existing judgment set";
		radiobuttonExistingQuerySet.Checked = true;
		radiobuttonNewQuerySet.Text = "New judgment set";
		radiobuttonNewQuerySet.Checked = false;
		radiobuttonExistingQuerySet.GroupName = radioButtonGroupName;
		radiobuttonNewQuerySet.GroupName = radioButtonGroupName;
		buttonAddQuery.Text = "Add query";
		buttonAddQuery.Attributes.Add("onclick", "javascript:AddQuery();return false;");
		buttonCancelSampling.Text = "Cancel";
		buttonCancelSampling.Attributes.Add("onclick", "javascript:Cancel();return false;");
		txtboxQueryString.Attributes.Add("style", "display:none");
		string text = base.Request.QueryString["userQuery"];
		txtboxQueryString.Text = text;
	}

	protected override void OnLoad(EventArgs e)
	{
		RegisterScripts();
		SearchServiceApplicationProxy proxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		RemoteRankingTuner remoteRankingTuner = new RemoteRankingTuner(proxy, RankerTuningUtils.SearchObjectOwner);
		bool flag = false;
		List<QuerySet> allQuerySets = remoteRankingTuner.GetAllQuerySets(_rankingModelId);
		foreach (QuerySet item in allQuerySets)
		{
			if (string.Compare(RankerTuningConstants.ClicksOnHeadQueriesSetName, item.Name) != 0)
			{
				List<TuningQuery> queriesInQuerySet = remoteRankingTuner.GetQueriesInQuerySet(item.QuerySetId);
				if (queriesInQuerySet.Count > 0)
				{
					ddlExistingQuerySets.Items.Add(new ListItem(item.Name, ddlExistingQuerySets.Items.Count.ToString()));
					flag = true;
				}
			}
		}
		if (!flag)
		{
			radiobuttonExistingQuerySet.Enabled = false;
			ddlExistingQuerySets.Enabled = false;
			radiobuttonNewQuerySet.Checked = true;
		}
	}
}
