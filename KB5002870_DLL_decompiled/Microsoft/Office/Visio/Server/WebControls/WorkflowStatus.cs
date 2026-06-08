using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Visio.Server.WebControls;

public class WorkflowStatus : UserControl
{
	protected HtmlInputHidden WFInstanceID;

	private VisioWebAccess visioWebAccess1;

	private string workflowInstanceId;

	private string diagramPath;

	private SPWorkflowActivityDetails[] activityDetails;

	public VisioWebAccess VisioWebAccess1
	{
		get
		{
			return visioWebAccess1;
		}
		set
		{
			visioWebAccess1 = value;
		}
	}

	public string WorkflowInstanceId
	{
		get
		{
			return workflowInstanceId;
		}
		set
		{
			workflowInstanceId = value;
		}
	}

	public string DiagramPath
	{
		get
		{
			return diagramPath;
		}
		set
		{
			diagramPath = value;
		}
	}

	public SPWorkflowActivityDetails[] ActivityDetailsArray
	{
		get
		{
			return activityDetails;
		}
		set
		{
			activityDetails = value;
		}
	}

	private string DomObjectID => "WebPart" + ((WebPart)VisioWebAccess1).Qualifier;

	protected override void OnLoad(EventArgs e)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		base.OnLoad(e);
		string value = base.Request.QueryString["WorkflowInstanceName"];
		string text = base.Request.QueryString["WorkflowInstanceID"];
		if (string.IsNullOrEmpty(text))
		{
			text = WFInstanceID.Value;
		}
		else
		{
			WFInstanceID.Value = base.Request.QueryString["WorkflowInstanceID"];
		}
		if (!string.IsNullOrEmpty(value) || string.IsNullOrEmpty(text))
		{
			return;
		}
		bool result = false;
		SPWorkflow val;
		SPWorkflowAssociation parentAssociation;
		try
		{
			Guid guid = new Guid(text);
			val = new SPWorkflow(SPContext.Current.Web, guid);
			parentAssociation = val.ParentAssociation;
		}
		catch
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "BadWorkflowInstanceIdParameterInURL", new object[0]));
		}
		DiagramPath = string.Empty;
		string text2 = (string)parentAssociation.BaseTemplate["PreviewHref"];
		if (!string.IsNullOrEmpty(text2))
		{
			string text3;
			string relativeUri;
			if (text2.StartsWith("/", StringComparison.Ordinal))
			{
				text3 = SPContext.Current.Site.RootWeb.Url;
				relativeUri = text2.Substring(1);
			}
			else
			{
				text3 = SPContext.Current.Web.Url;
				relativeUri = text2;
			}
			if (!text3.EndsWith("/", StringComparison.Ordinal))
			{
				text3 += '/';
			}
			DiagramPath = new Uri(new Uri(text3), relativeUri).ToString();
		}
		result = parentAssociation.BaseTemplate["ShowPreview"] != null && bool.TryParse(parentAssociation.BaseTemplate["ShowPreview"].ToString(), out result) && result;
		try
		{
			VisioGraphicsServiceApplicationProxy proxy = VisioProxyContext.Default.Proxy;
			if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
			{
				result = false;
				((Control)(object)VisioWebAccess1).Visible = false;
			}
		}
		catch
		{
			result = false;
			((Control)(object)VisioWebAccess1).Visible = false;
		}
		((Part)(object)VisioWebAccess1).Title = StringResourceManager.GetString("WorkflowVisualizationWebPartTitle");
		((Part)(object)VisioWebAccess1).Description = StringResourceManager.GetString("WorkflowVisualizationWebPartDescription");
		((WebControl)(object)VisioWebAccess1).Enabled = result;
		VisioWebAccess1.ShowZoomControl = true;
		VisioWebAccess1.ShowOpenInVisio = true;
		VisioWebAccess1.ShowPageNavigation = false;
		VisioWebAccess1.ShowRefresh = false;
		ActivityDetailsArray = val.GetActivityDetails();
		ScriptLink.Register(Page, "VisioWebAccess/WorkflowStatus.js", false, false);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		VisioWebAccess1.DiagramPath = DiagramPath;
		AddActivityDetailsGenerationScript();
	}

	private static void AddOfficeTaskDetailsGenerationScript(StringBuilder script, SPWorkflowActivityDetails ad, int officeTaskCount)
	{
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		StringReader stringReader = new StringReader(ad.ExtendedActivityDetails);
		checked
		{
			try
			{
				using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				stringReader = null;
				xmlTextReader.XmlResolver = null;
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				script.Append("var approvalLines = new Array(); \n");
				int num = 0;
				while (xmlTextReader.Read())
				{
					XmlNodeType nodeType = xmlTextReader.NodeType;
					if (nodeType != XmlNodeType.Element || (!xmlTextReader.Name.Equals("Serial") && !xmlTextReader.Name.Equals("Parallel")))
					{
						continue;
					}
					int value = ((!xmlTextReader.Name.Equals("Serial")) ? 1 : 0);
					string attribute = xmlTextReader.GetAttribute("TasksRemaining");
					int num2 = 0;
					script.Append("var taskSequence = new Array(); \n");
					xmlTextReader.Read();
					while (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name.Equals("Task"))
					{
						string value2 = SPHttpUtility.UrlKeyValueDecode(xmlTextReader.GetAttribute("Name"));
						string text = SPHttpUtility.UrlKeyValueDecode(xmlTextReader.GetAttribute("AssignedTo"));
						if (text == null)
						{
							text = string.Empty;
						}
						string attribute2 = xmlTextReader.GetAttribute("Status");
						script.Append("taskSequence[");
						script.Append(num2);
						script.Append("] = new TaskDetails('");
						script.Append(value2);
						script.Append("',' ");
						script.Append("','");
						script.Append(SPHttpUtility.HtmlEncode(Regex.Escape(text)));
						script.Append("','");
						script.Append(attribute2);
						script.Append("'); \n");
						num2++;
						xmlTextReader.Read();
					}
					script.Append("approvalLines[");
					script.Append(num);
					script.Append("] = new OfficeTaskApprovalLine('");
					script.Append(value);
					script.Append("','");
					script.Append(attribute);
					script.Append("',taskSequence); \n");
					num++;
				}
			}
			finally
			{
				stringReader?.Dispose();
			}
			script.Append("officeTaskDetails[");
			script.Append(officeTaskCount);
			script.Append("] = new OfficeTaskActivityDetails('");
			script.Append(ad.Name);
			script.Append("','");
			script.Append(ad.Status);
			script.Append("','");
			script.Append(ad.ShapeId);
			script.Append("',approvalLines); \n");
		}
	}

	private void AddActivityDetailsGenerationScript()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		string text = "WorkflowVWAActivityDetailsScript";
		if (SPPageContentManager.IsClientScriptBlockRegistered(Page, text))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("vwaControlName= \"");
		stringBuilder.Append(DomObjectID);
		stringBuilder.Append("\"; \n");
		checked
		{
			if (ActivityDetailsArray != null)
			{
				stringBuilder.Append(" var statusDetails; \n");
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				for (int i = 0; i < ActivityDetailsArray.Length; i++)
				{
					SPWorkflowActivityDetails val = ActivityDetailsArray[i];
					if (val != null)
					{
						if (!string.IsNullOrEmpty(val.ShapeId))
						{
							num3++;
						}
						if (val.ExtendedActivityDetails != null && !string.IsNullOrEmpty(val.ExtendedActivityDetails))
						{
							AddOfficeTaskDetailsGenerationScript(stringBuilder, val, num);
							num++;
							continue;
						}
						stringBuilder.Append("statusDetails = new ActivityDetails('");
						stringBuilder.Append(val.Name);
						stringBuilder.Append("','");
						stringBuilder.Append(val.Status);
						stringBuilder.Append("','");
						stringBuilder.Append(val.ShapeId);
						stringBuilder.Append("'); \n");
						stringBuilder.Append("wfActivityDetails[");
						stringBuilder.Append(num2);
						stringBuilder.Append("] = statusDetails; \n");
						num2++;
					}
				}
				stringBuilder.Append("var shapeCount = ");
				stringBuilder.Append(num3);
			}
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), text, stringBuilder.ToString());
		}
	}
}
