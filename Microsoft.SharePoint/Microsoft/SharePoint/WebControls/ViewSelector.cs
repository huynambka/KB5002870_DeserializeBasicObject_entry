using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002236 RID: 8758
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ViewSelector : SPControl
	{
		// Token: 0x060157B7 RID: 87991 RVA: 0x0084156C File Offset: 0x0083F76C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ViewSelector Control Render"))
			{
				if (this.Context != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					SPRequest request = contextWeb.Request;
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ShowWebPart");
					SPStringCallback spstringCallback = new SPStringCallback();
					string originalString = SPAlternateUrl.ContextUri.OriginalString;
					if (value != null)
					{
						request.SetVar(originalString, "ShowWebPart", value);
					}
					string value2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder");
					if (value2 != null)
					{
						request.SetVar(originalString, "RootFolder", value2);
					}
					string value3 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "TopicsView");
					if (value3 != null)
					{
						request.SetVar(originalString, "TopicsView", value3);
					}
					string text = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "FolderCTID");
					if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value2))
					{
						SPList list = SPContext.Current.List;
						if (list.ContentTypesEnabled)
						{
							text = list.GetContentTypeIdByUrl(value2).ToString();
						}
					}
					if (text != null)
					{
						request.SetVar(originalString, "FolderCTID", text);
					}
					request.RenderListProperty(base.PageUri.ToString(), this.List, "ViewSelector", spstringCallback);
					output.Write(spstringCallback.StringResult);
				}
			}
		}

		// Token: 0x1700660D RID: 26125
		// (get) Token: 0x060157B8 RID: 87992 RVA: 0x008416F0 File Offset: 0x0083F8F0
		// (set) Token: 0x060157B9 RID: 87993 RVA: 0x00841735 File Offset: 0x0083F935
		public string List
		{
			get
			{
				if (this.m_strList == null)
				{
					Guid listId = SPContext.Current.ListId;
					if (listId != Guid.Empty)
					{
						this.m_strList = listId.ToString("B");
					}
				}
				return this.m_strList;
			}
			set
			{
				this.m_strList = value;
			}
		}

		// Token: 0x0400DE6A RID: 56938
		private string m_strList;
	}
}
