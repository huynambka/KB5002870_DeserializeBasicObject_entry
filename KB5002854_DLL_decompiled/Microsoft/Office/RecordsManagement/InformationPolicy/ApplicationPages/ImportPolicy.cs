using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ImportPolicy : LayoutsPageBase
{
	protected override bool RequireSiteAdministrator => true;

	public void ImportBtn_Click(object sender, EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPSite site = contextWeb.Site;
		string text = null;
		try
		{
			HttpFileCollection files = ((Page)this).Request.Files;
			HttpPostedFile httpPostedFile = files[0];
			StreamReader streamReader = new StreamReader(httpPostedFile.InputStream);
			text = streamReader.ReadToEnd();
			streamReader.Dispose();
		}
		catch (Exception ex)
		{
			if (ex is NullReferenceException || ex is SEHException)
			{
				throw;
			}
			throw new InvalidOperationException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "importpolicy_cannotopen"));
		}
		try
		{
			Policy.ValidateManifest(text);
		}
		catch (Exception ex2)
		{
			if (ex2 is NullReferenceException || ex2 is SEHException)
			{
				throw;
			}
			throw new InvalidOperationException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "importpolicy_invalidmanifest"));
		}
		try
		{
			PolicyCollection.Add(site, text);
		}
		catch (Exception ex3)
		{
			if (ex3 is NullReferenceException || ex3 is SEHException)
			{
				throw;
			}
			throw new InvalidOperationException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "importpolicy_policyexists"));
		}
		SPUtility.Redirect("policylist.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
	}
}
