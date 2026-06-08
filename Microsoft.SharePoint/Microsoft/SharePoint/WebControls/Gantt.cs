using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C9 RID: 9161
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class Gantt : Control, IPostBackEventHandler
	{
		// Token: 0x0601682F RID: 92207 RVA: 0x0089C7D0 File Offset: 0x0089A9D0
		public Gantt(string ID, SPList dataSourceList, SPView dataSourceView, GanttIntrinsicFields fields)
		{
			this._uiversion = SPContext.GetContext(this.Context).Web.UIVersion;
			if (this._uiversion > 3)
			{
				GanttV4 ganttV = new GanttV4(ID, dataSourceList, dataSourceView, fields);
				this._impl = ganttV;
				this.Controls.Add(ganttV);
				return;
			}
			GanttV3 ganttV2 = new GanttV3(ID, dataSourceList, dataSourceView, fields.Title, fields.StartDate, fields.EndDate, fields.PercentComplete);
			this._impl = ganttV2;
			this.Controls.Add(ganttV2);
		}

		// Token: 0x06016830 RID: 92208 RVA: 0x0089C860 File Offset: 0x0089AA60
		public Gantt(string ID, SPList dataSourceList, SPView dataSourceView, string taskTitleColumnName, string startDateColumnName, string finishDateColumnName, string percentCompleteColumnName)
			: this(ID, dataSourceList, dataSourceView, new GanttIntrinsicFields
			{
				Title = taskTitleColumnName,
				StartDate = startDateColumnName,
				EndDate = finishDateColumnName,
				PercentComplete = percentCompleteColumnName
			})
		{
		}

		// Token: 0x17006BE2 RID: 27618
		// (set) Token: 0x06016831 RID: 92209 RVA: 0x0089C89D File Offset: 0x0089AA9D
		public SPListItemCollection DataSourceItemCollection
		{
			set
			{
				this._impl.DataSourceItemCollection = value;
			}
		}

		// Token: 0x17006BE3 RID: 27619
		// (get) Token: 0x06016832 RID: 92210 RVA: 0x0089C8AB File Offset: 0x0089AAAB
		// (set) Token: 0x06016833 RID: 92211 RVA: 0x0089C8B8 File Offset: 0x0089AAB8
		public DataTable DataSource
		{
			get
			{
				return this._impl.DataSource;
			}
			set
			{
				this._impl.DataSource = value;
			}
		}

		// Token: 0x17006BE4 RID: 27620
		// (get) Token: 0x06016834 RID: 92212 RVA: 0x0089C8C6 File Offset: 0x0089AAC6
		public SPList DataSourceList
		{
			get
			{
				return this._impl.DataSourceList;
			}
		}

		// Token: 0x06016835 RID: 92213 RVA: 0x0089C8D4 File Offset: 0x0089AAD4
		private void RegisterV4Flag()
		{
			if (SPContext.GetContext(this.Context).Web.UIVersion > 3 && this.Page != null)
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(Gantt), "v4flag", "var _fV4UI = true;");
			}
		}

		// Token: 0x06016836 RID: 92214 RVA: 0x0089C920 File Offset: 0x0089AB20
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.RegisterV4Flag();
		}

		// Token: 0x06016837 RID: 92215 RVA: 0x0089C92F File Offset: 0x0089AB2F
		[Obsolete("This function has been deprecated.  The v4 version of the Gantt control uses AJAX instead of postbacks for data changes.")]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			if (this._uiversion > 3)
			{
				((GanttV3)this._impl).RaisePostBackEvent(eventArgument);
			}
		}

		// Token: 0x06016838 RID: 92216 RVA: 0x0089C94B File Offset: 0x0089AB4B
		[Obsolete("This function is no longer needed in the v4 version of the Gantt control.")]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected bool IsWorkingDay(DayOfWeek day)
		{
			return this._uiversion <= 3 && ((GanttV3)this._impl).IsWorkingDay(day);
		}

		// Token: 0x17006BE5 RID: 27621
		// (get) Token: 0x06016839 RID: 92217 RVA: 0x0089C969 File Offset: 0x0089AB69
		public bool RequiresData
		{
			get
			{
				return this._impl.RequiresData;
			}
		}

		// Token: 0x0400E652 RID: 58962
		private IGantt _impl;

		// Token: 0x0400E653 RID: 58963
		private int _uiversion;
	}
}
