using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SignatureEulaPage : Page
{
	private const string EulaFileName = "dsg_eula.htm";

	private string _eulaText;

	protected override void OnLoad(EventArgs e)
	{
		string text = "template\\layouts";
		string text2 = text + "\\IPFS.x86";
		string text3 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.LocalizedLayoutsSubfolderName);
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(text2, SPUtility.ContextCompatibilityLevel);
		if (!Directory.Exists(versionedGenericSetupPath))
		{
			versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(text, SPUtility.ContextCompatibilityLevel);
		}
		if (!text3.Equals("1033", StringComparison.Ordinal))
		{
			string scriptBlock = "g_strLcid = '" + text3 + "';";
			Page.ClientScript.RegisterStartupScript(typeof(SignatureEulaPage), "InitEulaPage", ScriptIncludes.CreateScriptBlock(scriptBlock));
		}
		string eulaFilePath = Path.Combine(Path.Combine(versionedGenericSetupPath, text3), "dsg_eula.htm");
		if (!File.Exists(eulaFilePath))
		{
			eulaFilePath = Path.Combine(versionedGenericSetupPath, "dsg_eula.htm");
		}
		SecurityContext.RunAsProcess(delegate
		{
			using StreamReader streamReader = new StreamReader(eulaFilePath);
			_eulaText = streamReader.ReadToEnd();
		});
	}

	protected override void Render(HtmlTextWriter writer)
	{
		foreach (Control control in Controls)
		{
			if (control.ID == "idEulaText" && control is HtmlGenericControl htmlGenericControl)
			{
				htmlGenericControl.InnerHtml = _eulaText;
				break;
			}
		}
		base.Render(writer);
	}
}
