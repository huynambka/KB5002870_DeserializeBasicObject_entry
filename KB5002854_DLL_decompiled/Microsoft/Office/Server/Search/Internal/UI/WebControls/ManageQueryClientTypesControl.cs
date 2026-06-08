using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageQueryClientTypesControl : UserControl, IPostBackEventHandler
{
	protected Label queryThrottlingStatus;

	protected ToolBar clientTypesToolBar;

	protected ToolBarButton clientTypeNewButton;

	protected SPGridView clientTypesGridView;

	protected MenuTemplate clientTypesMenu;

	private QueryClientTypeManager _manager;

	internal SearchObjectOwner Owner { get; set; }

	internal ISearchServiceApplication SearchApp { get; set; }

	internal string EditPage { get; set; }

	private QueryClientTypeManager Manager
	{
		get
		{
			if (_manager == null)
			{
				if (Owner == null)
				{
					throw new InvalidOperationException("Owner property is not set to a valid SearchObjectOwner.");
				}
				if (Owner.Level == SearchObjectLevel.Ssa)
				{
					_manager = new QueryClientTypeManager(SearchApp as SearchServiceApplication);
				}
				else
				{
					_manager = new QueryClientTypeManager(SearchApp as SearchServiceApplicationProxy);
				}
			}
			return _manager;
		}
	}

	protected override void OnPreRender(EventArgs eventArgs)
	{
		base.OnPreRender(eventArgs);
		try
		{
			RegisterScripts();
			queryThrottlingStatus.Text = StringResourceManager.GetString(Manager.IsQueryThrottlingEnabled() ? LocStringId.ManageQueryClientTypes_QueryThrottlingStatus_Label_ON : LocStringId.ManageQueryClientTypes_QueryThrottlingStatus_Label_OFF);
			using DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add(new DataColumn("clientTypeGroupOrder"));
			dataTable.Columns.Add(new DataColumn("clientTypeGroupName"));
			dataTable.Columns.Add(new DataColumn("clientTypeId"));
			dataTable.Columns.Add(new DataColumn("clientTypeName"));
			dataTable.Columns.Add(new DataColumn("clientTypeThrottlingTier"));
			dataTable.Columns.Add(new DataColumn("clientTypeHiddenMenu"));
			dataTable.Columns.Add(new DataColumn("clientTypeEditUrl"));
			string value = StringResourceManager.GetString(LocStringId.ManageQueryClientTypes_SystemType_Label);
			string value2 = StringResourceManager.GetString(LocStringId.ManageQueryClientTypes_CustomType_Label);
			string value3 = Owner.Level.ToString();
			clientTypeNewButton.NavigateUrl = SearchAdminUtils.AppendQueryStringParameterToUrl(EditPage, "level", value3);
			foreach (QueryClientTypeMapping queryClientTypeMapping in Manager.GetQueryClientTypeMappings(Owner))
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["clientTypeId"] = queryClientTypeMapping.ClientTypeId;
				dataRow["clientTypeName"] = queryClientTypeMapping.ClientType;
				dataRow["clientTypeThrottlingTier"] = queryClientTypeMapping.ThrottlingTier.ToLocalizedString(CultureInfo.CurrentCulture);
				if (queryClientTypeMapping.IsRestricted)
				{
					dataRow["clientTypeGroupName"] = value;
					dataRow["clientTypeGroupOrder"] = 1;
					dataRow["clientTypeHiddenMenu"] = "deleteMenuItemTemplate";
				}
				else
				{
					dataRow["clientTypeGroupName"] = value2;
					dataRow["clientTypeGroupOrder"] = 2;
				}
				string strUrl = SearchAdminUtils.AppendQueryStringParameterToUrl(EditPage, "level", value3);
				strUrl = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl, "clienttypeid", queryClientTypeMapping.ClientTypeId.ToString());
				dataRow["clientTypeEditUrl"] = strUrl;
				dataTable.Rows.Add(dataRow);
			}
			DataView defaultView = dataTable.DefaultView;
			defaultView.Sort = "clientTypeGroupOrder ASC, clientTypeName ASC";
			((BaseDataBoundControl)(object)clientTypesGridView).DataSource = defaultView;
			((Control)(object)clientTypesGridView).DataBind();
			clientTypesGridView.DataBoundHasBeenRaised = true;
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return;
		}
		try
		{
			int num = eventArgument.IndexOf(';');
			if (num != -1)
			{
				string text = eventArgument.Substring(0, num);
				string args = eventArgument.Substring(num + 1);
				string text2;
				if ((text2 = text) != null && text2 == "DeleteClientType")
				{
					OnDeleteClientType(args);
				}
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			SPUtility.HandleAccessDenied((Exception)ex);
		}
		SPUtility.Redirect(base.Request.UrlReferrer.AbsoluteUri, (SPRedirectFlags)64, HttpContext.Current);
	}

	private void OnDeleteClientType(string args)
	{
		if (!string.IsNullOrWhiteSpace(args))
		{
			string[] array = args.Split(';');
			if (array.Length == 1 && int.TryParse(array[0], out var result))
			{
				QueryClientTypeMapping queryClientTypeMapping = Manager.GetQueryClientTypeMapping(result, Owner);
				Manager.DeleteQueryClientTypeMapping(queryClientTypeMapping);
				return;
			}
		}
		throw new InvalidOperationException("DeleteClientType action doesn't have correct number of arguments");
	}

	private void RegisterScripts()
	{
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n<script language='javascript'>");
		stringBuilder.Append("\r\nfunction ConfirmDelete(action)\r\n{\r\n    var deleteConfirmationMessagePattern =  \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.ManageQueryClientTypes_DeleteType_Prompt)));
		stringBuilder.Append("\"\r\n    if(confirm(deleteConfirmationMessagePattern))\r\n    {\r\n        ");
		stringBuilder.Append(postBackEventReference.Replace("'%1'", "action"));
		stringBuilder.Append(";\r\n    }\r\n}\r\n");
		stringBuilder.Append("\r\n</script>");
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "__ManageQueryClientTypesScripts__", stringBuilder.ToString());
	}
}
