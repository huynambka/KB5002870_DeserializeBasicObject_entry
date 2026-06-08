using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class WorkflowPageBase : LayoutsPageBase
{
	protected SPList m_list;

	protected SPListItem m_item;

	private static readonly string[] rgstrCanStartServer = new string[4] { "General", "List", "ContentType", "WebClientInit" };

	private static readonly string[] rgstrCanStartServerSite = new string[2] { "General", "Site" };

	protected bool FIsRunningWt(SPWorkflowAssociation wa, SPWorkflowCollection wc)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		if (wa == null)
		{
			return false;
		}
		if (wc == null)
		{
			return false;
		}
		foreach (SPWorkflow item in (SPBaseCollection)wc)
		{
			SPWorkflow val = item;
			if (val.AssociationId == wa.Id && (val.InternalState & 2) > 0)
			{
				return true;
			}
		}
		return false;
	}

	protected abstract bool FIsRunningWt(SPWorkflowAssociation wa);

	protected bool FCanStartWorkflow(SPWorkflowAssociation wa)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected I4, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected I4, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		if (wa == null)
		{
			return false;
		}
		if (!wa.Enabled || !wa.AllowManual)
		{
			return false;
		}
		if (m_list != null && !m_list.DoesUserHavePermissionsForUI(wa.PermissionsManual))
		{
			return false;
		}
		if (m_list == null && !((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions(wa.PermissionsManual))
		{
			return false;
		}
		if (m_item != null && FIsRunningWt(wa))
		{
			return false;
		}
		if (m_item != null && SPWorkflowNoCodeSupport.IsSignaturesRequiredAssociation(wa) && !SPWorkflowNoCodeSupport.IsSupportedFileTypeForSignaturesRequiredAssociation(m_item.File))
		{
			return false;
		}
		if (m_item == null && m_list == null && SPWorkflowNoCodeSupport.IsSignaturesRequiredAssociation(wa))
		{
			return false;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		arrayList.AddRange((m_list != null && m_item != null) ? rgstrCanStartServer : rgstrCanStartServerSite);
		if (m_item != null && m_item.ContentType != null)
		{
			_ = m_item.ContentType.Id;
			arrayList.Add("ContentType;" + m_item.ContentType.Id);
			SPContentTypeId id = m_item.ContentType.Id;
			SPContentTypeId parent = ((SPContentTypeId)(ref id)).Parent;
			while (((SPContentTypeId)(ref parent)).Length > 0)
			{
				SPContentType val = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes[parent];
				if (val != null)
				{
					arrayList.Add("ContentType;" + parent);
				}
				parent = ((SPContentTypeId)(ref parent)).Parent;
			}
		}
		if (m_list != null)
		{
			arrayList.Add("List;" + m_list.TemplateFeatureId);
			arrayList.Add("List;" + (int)m_list.BaseTemplate);
			arrayList.Add(string.Concat("List;", m_list.TemplateFeatureId, ";", (int)m_list.BaseTemplate));
		}
		else
		{
			arrayList.Add("Site;" + ((UnsecuredLayoutsPageBase)this).Web.WebTemplate);
		}
		foreach (string item in arrayList)
		{
			arrayList2.Add(item + ";Language:" + ((UnsecuredLayoutsPageBase)this).Web.Language);
		}
		string[] array = new string[arrayList.Count + arrayList2.Count];
		arrayList.CopyTo(array, 0);
		arrayList2.CopyTo(array, arrayList.Count);
		string text2 = (string)wa["InitiationCategories"];
		if (string.IsNullOrEmpty(text2))
		{
			text2 = (string)wa["AssociationCategories"];
		}
		return SPWorkflowTemplate.IsCategoryApplicable(text2, array);
	}

	protected void StartWorkflow(SPWorkflowAssociation wa)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (wa == null)
		{
			return;
		}
		string text = null;
		if (!SPUtility.DetermineRedirectUrl(((UnsecuredLayoutsPageBase)this).Web.Url, (SPRedirectFlags)16, ((Control)(object)this).Context, (string)null, ref text))
		{
			text = SPAlternateUrl.ContextUri.ToString();
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.LeadingHTML = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "IniWrkfl_PreGears");
			val.Begin();
			try
			{
				if (m_list == null && m_item == null)
				{
					((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.StartWorkflow((object)null, wa, wa.AssociationData, (SPWorkflowRunOptions)1);
				}
				else
				{
					((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.StartWorkflow(m_item, wa, wa.AssociationData);
				}
			}
			catch (Exception ex)
			{
				SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
				string text2 = ((ex2 != null && ex2.ErrorCode == -2130575205) ? SPResource.GetString("WorkflowFailedAlreadyRunningMessage", new object[0]) : ((ex2 != null && ex2.ErrorCode == -2130575339) ? SPResource.GetString("ListVersionMismatch", new object[0]) : (((ex2 == null || ex2.ErrorCode != -2130575338) && ex2.ErrorCode != -2130575306) ? SPResource.GetString("WorkflowFailedStartMessage", new object[0]) : ((Exception)(object)ex2).Message)));
				SPUtility.TransferToErrorPage(text2);
			}
			finally
			{
				val.End(text, (SPRedirectFlags)65, ((Control)(object)this).Context, (string)null);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected string GenerateBaseWorkflowLink(SPWorkflowAssociation wa)
	{
		if (wa == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		string instantiationUrl = wa.InstantiationUrl;
		instantiationUrl = (instantiationUrl.StartsWith("/", StringComparison.Ordinal) ? (((UnsecuredLayoutsPageBase)this).Web.Site.Url + instantiationUrl) : (((UnsecuredLayoutsPageBase)this).Web.Url + "/" + instantiationUrl));
		stringBuilder.Append(SPHttpUtility.UrlPathEncode(instantiationUrl, true));
		if (!instantiationUrl.Contains("?"))
		{
			stringBuilder.Append("?");
		}
		else if (!instantiationUrl.EndsWith("&", StringComparison.Ordinal) && !instantiationUrl.EndsWith("?", StringComparison.Ordinal))
		{
			stringBuilder.Append("&");
		}
		if (m_list != null)
		{
			stringBuilder.Append("List=" + m_list.ID.ToString("B") + "&");
		}
		if (m_item != null)
		{
			stringBuilder.Append("ID=" + ((SPItem)m_item).ID.ToString(CultureInfo.InvariantCulture) + "&");
		}
		stringBuilder.Append("TemplateID=" + wa.Id.ToString("B"));
		string text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (string.IsNullOrEmpty(text) && m_list == null)
		{
			text = ((UnsecuredLayoutsPageBase)this).Web.DefaultUrl;
		}
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append("&Source=" + SPHttpUtility.UrlKeyValueEncode(text));
		}
		return stringBuilder.ToString();
	}
}
