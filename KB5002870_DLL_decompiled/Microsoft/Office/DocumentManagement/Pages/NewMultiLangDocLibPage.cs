using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class NewMultiLangDocLibPage : LayoutsPageBase
{
	protected const string XLATE_WORKFLOW_TEMPLATEID = "b4154df4-cc53-4c4f-adef-1ecf0b7417f6";

	private SPWorkflowTemplate m_wtTranslation;

	private SPListTemplate m_lt;

	protected SPWorkflowTemplate WorkflowTemplate
	{
		get
		{
			if (m_wtTranslation == null)
			{
				m_wtTranslation = ((UnsecuredLayoutsPageBase)this).Web.WorkflowTemplates[new Guid("b4154df4-cc53-4c4f-adef-1ecf0b7417f6")];
			}
			return m_wtTranslation;
		}
	}

	private bool FAddWorkflow
	{
		get
		{
			string text = ((Page)this).Request.Form["xlateWF"];
			if (!string.IsNullOrEmpty(text))
			{
				return text == "TRUE";
			}
			return false;
		}
	}

	protected SPListTemplate ListTemplate
	{
		get
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Invalid comparison between Unknown and I4
			if (m_lt == null)
			{
				string value = ((Page)this).Request.QueryString.GetValues("ListTemplate")[0];
				string g = ((Page)this).Request.QueryString.GetValues("FeatureId")[0];
				int num = Convert.ToInt32(value, NumberFormatInfo.InvariantInfo);
				Guid guid = new Guid(g);
				SPWeb web = SPContext.Current.Web;
				foreach (SPListTemplate item in (SPBaseCollection)web.ListTemplates)
				{
					SPListTemplate val = item;
					if ((int)val.Type == num && val.FeatureId == guid)
					{
						m_lt = val;
						break;
					}
				}
			}
			return m_lt;
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		((LayoutsPageBase)this).OnLoad(args);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		if (((Page)this).Request.HttpMethod == "POST")
		{
			Uri uri = default(Uri);
			SPList val = ((UnsecuredLayoutsPageBase)this).Web.Lists.CreateListFromRpc(((Page)this).Request.Form, ref uri);
			MultiLangEventReceiver.Register(val);
			if (FAddWorkflow)
			{
				string text = "List=" + SPHttpUtility.UrlKeyValueEncode(val.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture)) + "&BaseTemplateID=" + SPHttpUtility.UrlKeyValueEncode("b4154df4-cc53-4c4f-adef-1ecf0b7417f6");
				((Page)this).Server.Transfer("AddWrkfl.aspx?" + text, preserveForm: true);
			}
			else
			{
				SPUtility.Redirect(uri.ToString(), (SPRedirectFlags)16, ((Control)(object)this).Context);
			}
		}
	}
}
