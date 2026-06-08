using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class InputCsvFile : LayoutsPageBase
{
	protected Literal dialogTitle;

	protected Literal statusDescription;

	protected Literal inputInstructions;

	private string errorMessage;

	private bool okClicked;

	private bool allTermsAdded = true;

	protected string ErrorMessage
	{
		get
		{
			if (errorMessage == null)
			{
				return string.Empty;
			}
			return errorMessage;
		}
	}

	protected string OkClicked
	{
		get
		{
			if (okClicked)
			{
				return "true";
			}
			return "false";
		}
	}

	protected string AllTermsAdded
	{
		get
		{
			if (allTermsAdded)
			{
				return "true";
			}
			return "false";
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(912814703u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "InputCsvFile.OnLoad");
		if (((Page)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("TSMTDataCorruption"));
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Core.js", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TreeControl.js", false, true);
		if (!((Page)this).IsPostBack)
		{
			dialogTitle.Text = SPHttpUtility.HtmlEncode(Resources.GetString("Import_Dialog_Title"));
			statusDescription.Text = SPHttpUtility.HtmlEncode(Resources.GetString("Import_Dialog_WaitMessage"));
			inputInstructions.Text = SPHttpUtility.HtmlEncode(Resources.GetString("Import_Dialog_Instructions"));
		}
		else
		{
			string text = ((Page)this).Request.Params.Get("__EVENTTARGET");
			if (text == "ctl00_OkButton")
			{
				okClicked = true;
				ImportTermSet();
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void ImportTermSet()
	{
		HttpFileCollection files = ((Page)this).Request.Files;
		if (files.Count <= 0)
		{
			return;
		}
		HttpPostedFile httpPostedFile = files[0];
		if (httpPostedFile.FileName.Length <= 0 || httpPostedFile.ContentLength <= 0)
		{
			return;
		}
		Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "sspId").Value;
		Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "groupId").Value;
		StreamReader streamReader = null;
		TermSet termSet = null;
		string empty = string.Empty;
		try
		{
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site, updateCache: true);
			TermStore termStore = taxonomySession.TermStores[value];
			Group obj = termStore.GetGroup(value2);
			ImportManager importManager = new ImportManager(termStore);
			TermStoreManager.IfNullRaiseStoreChangeExp(obj);
			streamReader = new StreamReader(httpPostedFile.InputStream);
			termSet = importManager.ImportTermSet(obj, streamReader, out allTermsAdded, out empty);
		}
		catch
		{
			errorMessage = SPEncode.ScriptEncode(Resources.GetString("ErrorFailedToCreateTermSet"));
		}
		finally
		{
			streamReader?.Close();
		}
		if (!string.IsNullOrEmpty(empty))
		{
			errorMessage = SPEncode.ScriptEncode(empty);
		}
		else if (termSet == null)
		{
			errorMessage = SPEncode.ScriptEncode(Resources.GetString("ErrorFailedToCreateTermSet"));
		}
	}
}
