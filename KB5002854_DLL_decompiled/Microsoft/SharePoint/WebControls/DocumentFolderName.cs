using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocumentFolderName : FormComponent
{
	private ClusteredDirectionalSeparatorArrow m_separatorArrow;

	public override bool ComponentRequiresPostback => false;

	public bool AppendSeparatorArrow
	{
		get
		{
			object obj = ViewState["AppendSeparatorArrow"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AppendSeparatorArrow"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (AppendSeparatorArrow)
		{
			m_separatorArrow = new ClusteredDirectionalSeparatorArrow();
			Controls.Add(m_separatorArrow);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("DocumentFolderName Control Render"))
		{
			EnsureChildControls();
			if (ListItem != null)
			{
				SPFile file = ListItem.File;
				output.Write("<a href='");
				SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(file.ParentFolder.ServerRelativePath), allowHashParameter: false), output);
				output.Write("'>");
				if (string.Compare(SPResourcePath.GetDecodedUrlOrDefault(file.ParentFolder.ServerRelativePath), ListItem.ParentList.RootFolderUrl, StringComparison.OrdinalIgnoreCase) == 0)
				{
					SPHttpUtility.HtmlEncode(ListItem.ParentList.Title, output);
				}
				else
				{
					SPHttpUtility.HtmlEncode(file.ParentFolder.Name, output);
				}
				output.Write("</a>");
				if (m_separatorArrow != null)
				{
					m_separatorArrow.RenderControl(output);
				}
			}
		}
	}
}
