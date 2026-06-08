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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C3 RID: 8899
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class GroupPermissions : SPControl, ICallbackEventHandler
	{
		// Token: 0x170067F6 RID: 26614
		// (get) Token: 0x06015D7D RID: 89469 RVA: 0x0085EA48 File Offset: 0x0085CC48
		// (set) Token: 0x06015D7E RID: 89470 RVA: 0x0085EA71 File Offset: 0x0085CC71
		public int GroupId
		{
			get
			{
				object obj = this.ViewState["GroupId"];
				if (obj == null)
				{
					return -1;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["GroupId"] = value;
			}
		}

		// Token: 0x06015D7F RID: 89471 RVA: 0x0085EA89 File Offset: 0x0085CC89
		internal static bool DoesCurrentUserHavePermission(SPWeb web, SPGroup group)
		{
			return group.ContainsCurrentUser || group.CanCurrentUserEditMembership;
		}

		// Token: 0x06015D80 RID: 89472 RVA: 0x0085EAA0 File Offset: 0x0085CCA0
		private DataTable CreateDataTable()
		{
			SPWeb web = SPContext.Current.Web;
			SPSite site = web.Site;
			SPGroup byID = web.SiteGroups.GetByID(this.GroupId);
			if (!GroupPermissions.DoesCurrentUserHavePermission(web, byID))
			{
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add("ScopeUrl", typeof(string));
			dataTable.Columns.Add("Role", typeof(string));
			StringBuilder stringBuilder = new StringBuilder();
			string text = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetGroupSecurityScopes(new Guid?(site.ID), new int?(this.GroupId)))
			{
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						int num = 0;
						string @string = sqlDataReader.GetString(num++);
						if (text != null && !SPUtility.StsCompareStrings(@string, text))
						{
							this.AddRow(dataTable, text, stringBuilder.ToString());
							stringBuilder.Length = 0;
						}
						string localizedString = SPUtility.GetLocalizedString(sqlDataReader.GetString(num++), null, (uint)CultureInfo.CurrentUICulture.LCID);
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(localizedString);
						text = @string;
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				this.AddRow(dataTable, text, stringBuilder.ToString());
			}
			return dataTable;
		}

		// Token: 0x06015D81 RID: 89473 RVA: 0x0085EC58 File Offset: 0x0085CE58
		private void AddRow(DataTable dt, string url, string role)
		{
			DataRow dataRow = dt.NewRow();
			url = "/" + url;
			SPSite site = SPContext.Current.Site;
			string text = "<a href=\"javascript:\" scopeUrl=\"";
			text += SPHttpUtility.HtmlEncode(url);
			text += "\" onclick=\"var ctx=this; var url=this.getAttribute('scopeUrl');";
			string callbackEventReference = this.Page.ClientScript.GetCallbackEventReference(this, "url", "GroupPermissionCallback", "ctx", true);
			text += SPHttpUtility.NoEncode(callbackEventReference);
			text += "; return false;\"><span dir=\"ltr\">";
			text += SPHttpUtility.HtmlEncode(site.MakeFullUrl(url));
			text += "</span></a>";
			dataRow["ScopeUrl"] = text;
			dataRow["Role"] = SPHttpUtility.HtmlEncode(role);
			dt.Rows.Add(dataRow);
		}

		// Token: 0x06015D82 RID: 89474 RVA: 0x0085ED28 File Offset: 0x0085CF28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.EnsureChildControls();
			if (this.GroupId > 0)
			{
				DataTable dataTable = this.CreateDataTable();
				this.m_gv.DataSource = dataTable;
				this.m_gv.DataBind();
			}
		}

		// Token: 0x06015D83 RID: 89475 RVA: 0x0085ED69 File Offset: 0x0085CF69
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "GroupPermissionCallback", "\r\nfunction GroupPermissionCallback(result,ctx)\r\n{\r\n    var strUrl = result;\r\n    open(strUrl, '_blank');\r\n}\r\n\r\n");
		}

		// Token: 0x06015D84 RID: 89476 RVA: 0x0085ED90 File Offset: 0x0085CF90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.m_gv = new SPGridView();
			this.m_gv.ID = "SecurityScopes";
			this.m_gv.AutoGenerateColumns = false;
			BoundField boundField = new BoundField();
			boundField.HtmlEncode = false;
			boundField.HeaderText = SPResource.GetString("ScopeUrl", new object[0]);
			boundField.DataField = "ScopeUrl";
			this.m_gv.Columns.Add(boundField);
			BoundField boundField2 = new BoundField();
			boundField2.HeaderText = SPResource.GetString("PermissionLevel", new object[0]);
			boundField2.DataField = "Role";
			boundField2.HtmlEncode = false;
			this.m_gv.Columns.Add(boundField2);
			this.m_gv.AllowPaging = false;
			this.m_gv.Width = Unit.Percentage(100.0);
			this.Controls.Add(this.m_gv);
		}

		// Token: 0x06015D85 RID: 89477 RVA: 0x0085EE84 File Offset: 0x0085D084
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		string ICallbackEventHandler.GetCallbackResult()
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.m_callbackArgument))
			{
				text = this.GetNavigateUrl(this.m_callbackArgument);
			}
			return text;
		}

		// Token: 0x06015D86 RID: 89478 RVA: 0x0085EEB2 File Offset: 0x0085D0B2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
		{
			this.m_callbackArgument = eventArgument;
		}

		// Token: 0x06015D87 RID: 89479 RVA: 0x0085EEBC File Offset: 0x0085D0BC
		private string GetNavigateUrl(string eventArgument)
		{
			SPSite site = SPContext.Current.Site;
			SPWeb spweb = site.OpenWeb(eventArgument, false);
			object obj;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(GroupPermissions.s_supportPoundPercent, "11/30/2016", "Support PoundPercent for GroupPermissions"))
			{
				obj = spweb.GetObject(SPResourcePath.FromDecodedUrl(eventArgument));
			}
			else
			{
				obj = spweb.GetObject(eventArgument);
			}
			string text = eventArgument;
			SPListItem splistItem = obj as SPListItem;
			if (splistItem != null)
			{
				text = splistItem.ParentList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl + "?ID=" + splistItem.ID.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x0400E09F RID: 57503
		private const string Script = "\r\nfunction GroupPermissionCallback(result,ctx)\r\n{\r\n    var strUrl = result;\r\n    open(strUrl, '_blank');\r\n}\r\n\r\n";

		// Token: 0x0400E0A0 RID: 57504
		private GridView m_gv;

		// Token: 0x0400E0A1 RID: 57505
		private string m_callbackArgument;

		// Token: 0x0400E0A2 RID: 57506
		private static readonly Guid s_supportPoundPercent = new Guid("994E8F2D-AA15-492D-AE7B-88D1FA45F0B7");
	}
}
