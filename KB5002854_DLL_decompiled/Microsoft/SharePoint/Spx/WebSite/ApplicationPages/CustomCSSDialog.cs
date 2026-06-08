using System;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class CustomCSSDialog : WebHostingDialogBase
{
	private const string SuccessScript = "<html><head><script type='text/javascript'>function ReturnValueAndClose() {{ var ret = new Object(); ret.CustomCssEnabled='{0}';window.top.childDialog.ReturnValue=ret;window.top.childDialog.Ok(); }}</script></head><body onload='ReturnValueAndClose();'></body></html>";

	private const string CSSSelectionFailureScript = "<html><head><script type='text/javascript'>function ReturnFailure() {{ var ret = new Object(); ret.CustomCssEnabled='{0}';window.top.childDialog.ReturnValue=ret;alert('{2}'); }}</script></head><body onload='ReturnFailure();'></body></html>";

	private const string CSSDialogError = "<html><head><script type='text/javascript'>function ReturnFailure() {{ alert('{0}');window.top.close(); }}</script></head><body onload='ReturnFailure();'></body></html>";

	private const int MaxCssSize = 10000;

	protected string helpHookupScript = string.Empty;

	protected HtmlInputButton btnOK;

	protected HtmlInputCheckBox enableCustomCheck;

	protected HtmlTextArea customCSSArea;

	private string customCSSFileName = FileManager.ResourceFolderValue + "/custom.css";

	protected void Page_Load(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			SPWeb web = SPContext.Current.Web;
			btnOK.Value = Loc.Get("Button.OK");
			string property = PublicSite.GetProperty(web, "CustomCSSEnabled");
			enableCustomCheck.Checked = !string.IsNullOrEmpty(property) && Convert.ToBoolean(property, CultureInfo.InvariantCulture);
			SPFile file = web.GetFile(customCSSFileName);
			if (file.Exists)
			{
				StreamReader streamReader = new StreamReader(file.OpenBinaryStream());
				HtmlTextArea htmlTextArea = customCSSArea;
				string text = streamReader.ReadToEnd();
				char[] trimChars = new char[1];
				htmlTextArea.Value = text.Trim(trimChars);
			}
			if (string.IsNullOrEmpty(customCSSArea.Value))
			{
				customCSSArea.Value = Loc.Get("CCD.AddCustomCSSTip");
			}
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		string text = customCSSArea.Value.Trim();
		SPWeb web = SPContext.Current.Web;
		if (enableCustomCheck.Checked)
		{
			if (string.IsNullOrEmpty(text))
			{
				((Page)(object)this).Response.Write(string.Format(CultureInfo.InvariantCulture, "<html><head><script type='text/javascript'>function ReturnFailure() {{ var ret = new Object(); ret.CustomCssEnabled='{0}';window.top.childDialog.ReturnValue=ret;alert('{2}'); }}</script></head><body onload='ReturnFailure();'></body></html>", new object[2]
				{
					enableCustomCheck.Checked.ToString(),
					Loc.Get("CCD_EmptyCustomCSS")
				}));
				return;
			}
			SPUtility.ValidateFormDigest();
			if (text.Length > 10000)
			{
				text = text.Substring(0, 10000);
			}
			MemoryStream memoryStream = new MemoryStream(text.Length);
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			streamWriter.Write(text);
			streamWriter.Flush();
			FileManager val = new FileManager(web);
			val.AddResourceFile(customCSSFileName, true, (Stream)memoryStream);
			streamWriter.Close();
			memoryStream.Close();
			PublicSite.SetProperty(web, "CustomCSSModifiedDate", DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			SPFile file = web.GetFile(customCSSFileName);
			if (file.Exists)
			{
				file.Delete();
			}
		}
		PublicSite.SetProperty(web, "CustomCSSEnabled", enableCustomCheck.Checked.ToString());
		web.Properties.Update();
		((Page)(object)this).Response.Write(string.Format(CultureInfo.InvariantCulture, "<html><head><script type='text/javascript'>function ReturnValueAndClose() {{ var ret = new Object(); ret.CustomCssEnabled='{0}';window.top.childDialog.ReturnValue=ret;window.top.childDialog.Ok(); }}</script></head><body onload='ReturnValueAndClose();'></body></html>", new object[1] { enableCustomCheck.Checked.ToString() }));
		((Page)(object)this).Response.End();
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((AdminPageBase)this).OnInit(e);
	}
}
