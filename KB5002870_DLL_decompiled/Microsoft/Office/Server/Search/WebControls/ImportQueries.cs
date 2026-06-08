using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ImportQueries : Page
{
	protected const string importQueriesMsg = "Import queries";

	protected const string cancelMsg = "Cancel";

	protected Button buttonAddQueries;

	protected Button buttonCancel;

	protected HtmlInputFile inputQueryFile;

	protected TextBox txtboxInput;

	protected bool _queriesLoaded;

	public ImportQueries()
	{
		_queriesLoaded = false;
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>  \r\nfunction Cancel()\r\n{               \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(0, null);\r\n    }      \r\n}     \r\n                </script>\r\n");
		base.ClientScript.RegisterClientScriptBlock(GetType(), "__ImportQueries__", stringBuilder.ToString());
	}

	protected override void OnInit(EventArgs e)
	{
		RegisterScripts();
		txtboxInput.TextMode = TextBoxMode.MultiLine;
		txtboxInput.ReadOnly = true;
		txtboxInput.Attributes.Add("style", "display:none");
		buttonAddQueries.Text = "Import queries";
		buttonAddQueries.Click += buttonAddQueries_Click;
		buttonCancel.Text = "Cancel";
		buttonCancel.Attributes.Add("onclick", "javascript:Cancel();return false;");
	}

	protected void buttonAddQueries_Click(object sender, EventArgs e)
	{
		if (inputQueryFile.PostedFile != null && !string.IsNullOrEmpty(inputQueryFile.PostedFile.FileName))
		{
			StreamReader streamReader = new StreamReader(inputQueryFile.PostedFile.InputStream);
			string s = streamReader.ReadToEnd();
			inputQueryFile.PostedFile.InputStream.Close();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.ProhibitDtd = true;
			XmlReaderSettings settings = xmlReaderSettings;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(XmlReader.Create(new StringReader(s), settings));
			txtboxInput.ReadOnly = false;
			txtboxInput.Text = xmlDocument.OuterXml;
			txtboxInput.ReadOnly = true;
			_queriesLoaded = true;
		}
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		base.OnPreRenderComplete(e);
		if (_queriesLoaded)
		{
			CreateChildControls();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript'>  \r\n    var retVal = null;\r\n    var allQ = document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxInput.ClientID));
			stringBuilder.Append("');\r\n    if (allQ != null)    \r\n    {\r\n        retVal = allQ.value;\r\n    }    \r\n    if(window.frameElement != null)\r\n    {\r\n        window.frameElement.commonModalDialogClose(1, retVal);\r\n    }    \r\n </script>");
			base.ClientScript.RegisterStartupScript(GetType(), "_ImportedQueries_", stringBuilder.ToString(), addScriptTags: false);
		}
	}
}
