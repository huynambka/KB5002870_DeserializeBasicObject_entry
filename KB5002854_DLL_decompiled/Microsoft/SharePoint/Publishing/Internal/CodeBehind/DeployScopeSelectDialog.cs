using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DeployScopeSelectDialog : UnsecuredLayoutsPageBase
{
	private const string TreeNodeMultiSelectOnClickOkTemplate = "\tOnClickOK('{0}');";

	private const string SCRIPTID = "DeployJavaScriptID";

	private const string TreeNodeMultiSelectStartupTemplate = "\tdocument.getElementById('{0}').value = '{1}';";

	private const string ParseAndReplaceTreeNodeIdScript = "var SmtGlobalIDArray = new Array();\r\n   function Smt_BuildIdArray() \r\n   {\r\n     var a_tags = document.body.getElementsByTagName(\"a\"); \r\n     for(var i=0; i<a_tags.length; i++) \r\n      {\r\n        var smtId = a_tags[i].getAttribute(\"__smtNodeId\"); \r\n        if(smtId != null && smtId.length > 0)\r\n        { \r\n          if(SmtGlobalIDArray[smtId] == null) SmtGlobalIDArray[smtId] = a_tags[i].id;\r\n        } \r\n     } \r\n   }\r\n    function Smt_GetMenuFromClientId(smtId) \r\n   {\r\n     var clientId =  SmtGlobalIDArray[smtId];\r\n     if(clientId == null){ Smt_BuildIdArray();\r\n      clientId =  SmtGlobalIDArray[smtId];\r\n     }\r\n     return document.getElementById(clientId);\r\n   }\r\n ";

	internal const string PathIdQSKey = "PathId";

	internal const string JobIdQSKey = "JobId";

	private int scriptBlockCount;

	private DeployTreeView pickerTreeView;

	protected HtmlInputHidden selectedWebs;

	protected DeployTreeView PickerTreeView
	{
		get
		{
			return pickerTreeView;
		}
		set
		{
			pickerTreeView = value;
		}
	}

	public override void ProcessRequest(HttpContext context)
	{
		try
		{
			((Page)this).ProcessRequest(context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714779188u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.High, "DeployScopeSelectDialog.ProcessRequest() : caught exception '{0}'", ex.ToString());
			throw;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		PickerTreeView.MultiSelectStateChanged += OnMultiSelectStateChanged;
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OnOkButtonClick;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (!((Page)this).IsPostBack)
		{
			try
			{
				string g = ((Page)this).Request.QueryString["PathId"];
				ContentDeploymentPath instance = ContentDeploymentPath.GetInstance(new Guid(g));
				SPSite sPSite = new SPSite(instance.SourceSiteUrl);
				PickerTreeView.SPSite = sPSite;
			}
			catch (ArgumentNullException innerException)
			{
				throw new ContentDeploymentException(Resources.GetString("DeployScopePathIdRequired"), innerException);
			}
			catch (FormatException innerException2)
			{
				throw new ContentDeploymentException(Resources.GetString("DeployScopePathIdRequired"), innerException2);
			}
			string jobId = null;
			if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["JobId"]))
			{
				jobId = ((Page)this).Request.QueryString["JobId"];
			}
			PickerTreeView.ShowWebLists = false;
			PickerTreeView.ShowListFolders = false;
			string fromUserProfileStorage = CommonUtilities.GetFromUserProfileStorage<string>(DeployUtilities.GetSelectedWebsPropertyKey(jobId));
			selectedWebs.Value = ((fromUserProfileStorage == null) ? string.Empty : fromUserProfileStorage.ToString());
			PickerTreeView.InitializeSelectedWebs(CommonUtilities.ConvertToSPExportObjectCollection(fromUserProfileStorage));
		}
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		registerECBClientScript("var SmtGlobalIDArray = new Array();\r\n   function Smt_BuildIdArray() \r\n   {\r\n     var a_tags = document.body.getElementsByTagName(\"a\"); \r\n     for(var i=0; i<a_tags.length; i++) \r\n      {\r\n        var smtId = a_tags[i].getAttribute(\"__smtNodeId\"); \r\n        if(smtId != null && smtId.length > 0)\r\n        { \r\n          if(SmtGlobalIDArray[smtId] == null) SmtGlobalIDArray[smtId] = a_tags[i].id;\r\n        } \r\n     } \r\n   }\r\n    function Smt_GetMenuFromClientId(smtId) \r\n   {\r\n     var clientId =  SmtGlobalIDArray[smtId];\r\n     if(clientId == null){ Smt_BuildIdArray();\r\n      clientId =  SmtGlobalIDArray[smtId];\r\n     }\r\n     return document.getElementById(clientId);\r\n   }\r\n ");
	}

	protected void OnOkButtonClick(object sender, EventArgs e)
	{
		string text = selectedWebs.Value;
		Collection<SPExportObject> collection = CommonUtilities.ConvertToSPExportObjectCollection(text);
		SPWebCollection allWebs = PickerTreeView.SPSite.AllWebs;
		bool flag = false;
		checked
		{
			for (int num = collection.Count - 1; num >= 0; num--)
			{
				SPExportObject val = collection[num];
				SPWeb val2 = null;
				try
				{
					val2 = allWebs[((SPDeploymentObject)val).Id];
				}
				catch (Exception ex)
				{
					if (CommonUtilities.IsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(1108055u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeployScopeSelectDialog.OnOkButtonClick() : caught exception '{0}', removing web id {1} from scope", ex.ToString(), ((SPDeploymentObject)val).Id);
					collection.Remove(val);
					flag = true;
				}
				finally
				{
					if (val2 != null)
					{
						val2.Close();
					}
				}
			}
			if (flag)
			{
				text = CommonUtilities.ConvertSPExportObjectCollectionToString(collection);
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num2 = 0;
			foreach (SPExportObject item in collection)
			{
				if (num2 > 0)
				{
					stringBuilder.Append(DeployJobPage.selectedWebsListDelimiter);
				}
				stringBuilder.Append(item.Url);
				if (num2++ == 25)
				{
					break;
				}
			}
			string jobId = null;
			if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["JobId"]))
			{
				jobId = ((Page)this).Request.QueryString["JobId"];
			}
			CommonUtilities.SaveToUserProfileStorage(DeployUtilities.GetSelectedWebsPropertyKey(jobId), text);
			generateSelectionOnClickOkScript(stringBuilder.ToString());
		}
	}

	private void OnMultiSelectStateChanged(object sender, EventArgs e)
	{
		if (((Page)this).IsPostBack)
		{
			generateSelectionScript(CommonUtilities.ConvertSPExportObjectCollectionToString(PickerTreeView.SelectedWebs));
		}
	}

	private void generateSelectionScript(string selectedWebs)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\tdocument.getElementById('{0}').value = '{1}';", new object[2]
		{
			this.selectedWebs.ClientID,
			SPHttpUtility.EcmaScriptStringLiteralEncode(selectedWebs)
		});
		string text2 = "DeployJavaScriptID" + checked(++scriptBlockCount).ToString(CultureInfo.InvariantCulture);
		if (!SPPageContentManager.IsStartupScriptRegistered((Page)(object)this, text2))
		{
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), text2, text);
		}
	}

	private void generateSelectionOnClickOkScript(string selectedWebs)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "\tOnClickOK('{0}');", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(selectedWebs) });
		string text2 = "DeployJavaScriptID" + checked(++scriptBlockCount).ToString(CultureInfo.InvariantCulture);
		if (!SPPageContentManager.IsStartupScriptRegistered((Page)(object)this, text2))
		{
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), text2, text);
		}
	}

	private void registerECBClientScript(string script)
	{
		string text = "DeployJavaScriptID" + checked(++scriptBlockCount).ToString(CultureInfo.InvariantCulture);
		if (!SPPageContentManager.IsStartupScriptRegistered((Page)(object)this, text))
		{
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), text, script);
		}
	}
}
