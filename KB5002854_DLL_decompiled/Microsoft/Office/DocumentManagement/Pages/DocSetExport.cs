using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocSetExport : LayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList list = contextWeb.Lists.GetList(new Guid(((Page)this).Request.QueryString.GetValues("List")[0]), true);
		SPListItem itemById = list.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString.GetValues("ID")[0], CultureInfo.InvariantCulture));
		SPFolder folder = itemById.Folder;
		((Page)this).Response.ContentType = "application/octet-stream";
		((Page)this).Response.Clear();
		string value = "Attachment; Filename=\"" + SPHttpUtility.UrlEncodeFilenameForHttpHeader(folder.Name + ".zip") + "\"";
		((Page)this).Response.AppendHeader("Content-Disposition", value);
		((Page)this).Response.BufferOutput = true;
		DocumentSet documentSet = DocumentSet.GetDocumentSet(folder, itemById);
		documentSet.Export(((Page)this).Response.OutputStream);
		((Page)this).Response.End();
	}
}
