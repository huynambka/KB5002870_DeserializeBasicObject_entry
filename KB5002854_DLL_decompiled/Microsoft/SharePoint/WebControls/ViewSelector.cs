using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ViewSelector : SPControl
{
	private string m_strList;

	public string List
	{
		get
		{
			if (m_strList == null)
			{
				Guid listId = SPContext.Current.ListId;
				if (listId != Guid.Empty)
				{
					m_strList = listId.ToString("B");
				}
			}
			return m_strList;
		}
		set
		{
			m_strList = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("ViewSelector Control Render"))
		{
			if (Context == null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			SPRequest request = contextWeb.Request;
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "ShowWebPart");
			SPStringCallback sPStringCallback = new SPStringCallback();
			string originalString = SPAlternateUrl.ContextUri.OriginalString;
			if (value != null)
			{
				request.SetVar(originalString, "ShowWebPart", value);
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder");
			if (value2 != null)
			{
				request.SetVar(originalString, "RootFolder", value2);
			}
			string value3 = SPRequestParameterUtility.GetValue<string>(Context.Request, "TopicsView");
			if (value3 != null)
			{
				request.SetVar(originalString, "TopicsView", value3);
			}
			string text = SPRequestParameterUtility.GetValue<string>(Context.Request, "FolderCTID");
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
			request.RenderListProperty(base.PageUri.ToString(), List, "ViewSelector", (ISPDataCallback)(object)sPStringCallback);
			output.Write(sPStringCallback.StringResult);
		}
	}
}
