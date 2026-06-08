using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class GroupPermissions : SPControl, ICallbackEventHandler
{
	private const string Script = "\r\nfunction GroupPermissionCallback(result,ctx)\r\n{\r\n    var strUrl = result;\r\n    open(strUrl, '_blank');\r\n}\r\n\r\n";

	private GridView m_gv;

	private string m_callbackArgument;

	private static readonly Guid s_supportPoundPercent = new Guid("994E8F2D-AA15-492D-AE7B-88D1FA45F0B7");

	public int GroupId
	{
		get
		{
			object obj = ViewState["GroupId"];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}
		set
		{
			ViewState["GroupId"] = value;
		}
	}

	internal static bool DoesCurrentUserHavePermission(SPWeb web, SPGroup group)
	{
		if (group.ContainsCurrentUser || group.CanCurrentUserEditMembership)
		{
			return true;
		}
		return false;
	}

	private DataTable CreateDataTable()
	{
		SPWeb web = SPContext.Current.Web;
		SPSite site = web.Site;
		SPGroup byID = web.SiteGroups.GetByID(GroupId);
		if (!DoesCurrentUserHavePermission(web, byID))
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw ex;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("ScopeUrl", typeof(string));
		dataTable.Columns.Add("Role", typeof(string));
		StringBuilder stringBuilder = new StringBuilder();
		string text = null;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetGroupSecurityScopes(site.ID, GroupId))
		{
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				int num = 0;
				string text2 = sqlDataReader.GetString(num++);
				if (text != null && !SPUtility.StsCompareStrings(text2, text))
				{
					AddRow(dataTable, text, stringBuilder.ToString());
					stringBuilder.Length = 0;
				}
				string localizedString = SPUtility.GetLocalizedString(sqlDataReader.GetString(num++), null, (uint)CultureInfo.CurrentUICulture.LCID);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(localizedString);
				text = text2;
			}
		}
		if (stringBuilder.Length > 0)
		{
			AddRow(dataTable, text, stringBuilder.ToString());
		}
		return dataTable;
	}

	private void AddRow(DataTable dt, string url, string role)
	{
		DataRow dataRow = dt.NewRow();
		url = "/" + url;
		SPSite site = SPContext.Current.Site;
		string text = "<a href=\"javascript:\" scopeUrl=\"";
		text += SPHttpUtility.HtmlEncode(url);
		text += "\" onclick=\"var ctx=this; var url=this.getAttribute('scopeUrl');";
		string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "url", "GroupPermissionCallback", "ctx", useAsync: true);
		text += SPHttpUtility.NoEncode(callbackEventReference);
		text += "; return false;\"><span dir=\"ltr\">";
		text += SPHttpUtility.HtmlEncode(site.MakeFullUrl(url));
		text += "</span></a>";
		dataRow["ScopeUrl"] = text;
		dataRow["Role"] = SPHttpUtility.HtmlEncode(role);
		dt.Rows.Add(dataRow);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
		if (GroupId > 0)
		{
			DataTable dataSource = CreateDataTable();
			m_gv.DataSource = dataSource;
			m_gv.DataBind();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "GroupPermissionCallback", "\r\nfunction GroupPermissionCallback(result,ctx)\r\n{\r\n    var strUrl = result;\r\n    open(strUrl, '_blank');\r\n}\r\n\r\n");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		m_gv = new SPGridView();
		m_gv.ID = "SecurityScopes";
		m_gv.AutoGenerateColumns = false;
		BoundField boundField = new BoundField();
		boundField.HtmlEncode = false;
		boundField.HeaderText = SPResource.GetString("ScopeUrl");
		boundField.DataField = "ScopeUrl";
		m_gv.Columns.Add(boundField);
		BoundField boundField2 = new BoundField();
		boundField2.HeaderText = SPResource.GetString("PermissionLevel");
		boundField2.DataField = "Role";
		boundField2.HtmlEncode = false;
		m_gv.Columns.Add(boundField2);
		m_gv.AllowPaging = false;
		m_gv.Width = Unit.Percentage(100.0);
		Controls.Add(m_gv);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string ICallbackEventHandler.GetCallbackResult()
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(m_callbackArgument))
		{
			result = GetNavigateUrl(m_callbackArgument);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		m_callbackArgument = eventArgument;
	}

	private string GetNavigateUrl(string eventArgument)
	{
		SPSite site = SPContext.Current.Site;
		SPWeb sPWeb = site.OpenWeb(eventArgument, requireExactUrl: false);
		object obj = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_supportPoundPercent, "11/30/2016", "Support PoundPercent for GroupPermissions")) ? sPWeb.GetObject(eventArgument) : sPWeb.GetObject(SPResourcePath.FromDecodedUrl(eventArgument)));
		string result = eventArgument;
		if (obj is SPListItem sPListItem)
		{
			result = sPListItem.ParentList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl + "?ID=" + sPListItem.ID.ToString(CultureInfo.InvariantCulture);
		}
		return result;
	}
}
