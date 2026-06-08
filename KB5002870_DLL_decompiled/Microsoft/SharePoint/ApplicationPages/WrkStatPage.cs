using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class WrkStatPage : LayoutsPageBase
{
	private class TwoStrings : IComparable<TwoStrings>
	{
		internal string _string1;

		internal string _string2;

		internal TwoStrings(string string1, string string2)
		{
			_string1 = string1;
			_string2 = string2;
		}

		int IComparable<TwoStrings>.CompareTo(TwoStrings t)
		{
			if (t == null)
			{
				return 1;
			}
			return _string1.CompareTo(t._string1);
		}
	}

	protected const int historyViewRowLimit = 50;

	private SPWorkflowAssociation wa;

	private SPWorkflow workflow;

	protected SPList List;

	protected string StrGuidWorkflow;

	protected string OnPageTitle;

	protected string ModificationUrl;

	protected SPListItem ListItem;

	protected Literal Literal_Owner;

	protected Literal Literal_ItemLabel;

	protected string StrUrlItem;

	protected string StrOnClickItem;

	protected string StrOnMouseDownItem;

	protected string StrNameItem;

	protected Literal Literal_Started;

	protected Literal Literal_LastRun;

	protected Literal Literal_Status;

	protected HtmlGenericControl HG_Actions;

	protected SPLinkButton HtmlAnchorEnd;

	protected SortedList Modifications;

	protected SPWorkflowTemplate WTBase;

	protected Label labelTaskSection;

	protected PlaceHolder idTasksViewError;

	protected ListViewByQuery idTasksView;

	protected Label labelHistorySection;

	protected PlaceHolder idHistoryViewError;

	protected ListViewByQuery idHistoryView;

	protected bool allowCancellation;

	protected bool allowModifications;

	protected PlaceHolder idPendingEvents;

	protected DelegateControl WorkflowStatusVisualization;

	protected HtmlInputHidden WorkflowInstanceID;

	protected HtmlInputHidden CachedTaskQueryString;

	protected HtmlInputHidden CachedHistoryQueryString;

	protected override void OnLoad(EventArgs e)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Invalid comparison between Unknown and I4
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I4
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Invalid comparison between Unknown and I4
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Invalid comparison between Unknown and I4
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Expected O, but got Unknown
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Expected O, but got Unknown
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Expected O, but got Unknown
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		StrGuidWorkflow = WorkflowInstanceID.Value;
		Guid guid;
		try
		{
			if (string.IsNullOrEmpty(StrGuidWorkflow))
			{
				StrGuidWorkflow = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)this).Request, "WorkflowInstanceID");
				WorkflowInstanceID.Value = StrGuidWorkflow;
			}
			guid = new Guid(StrGuidWorkflow);
			workflow = new SPWorkflow(((UnsecuredLayoutsPageBase)this).Web, guid);
			wa = workflow.ParentAssociation;
			ModificationUrl = wa.ModificationUrl;
			List = SPContext.Current.List;
		}
		catch
		{
			throw new SPException(SPResource.GetString("BadWorkflowInstanceIdParameterInURL", new object[0]));
		}
		if (List == null)
		{
			List = workflow.ParentList;
		}
		try
		{
			ListItem = workflow.ParentItem;
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)ListItem;
		}
		catch
		{
			ListItem = null;
		}
		if (ListItem != null)
		{
			((SPSecurableObject)ListItem).CheckPermissions((SPBasePermissions)1);
		}
		else if (List != null)
		{
			((SPSecurableObject)List).CheckPermissions((SPBasePermissions)1);
		}
		else
		{
			((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).CheckPermissions((SPBasePermissions)1);
			if (((SPMember)workflow.AuthorUser).ID != ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID)
			{
				((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).CheckPermissions((SPBasePermissions)1073741824);
			}
		}
		OnPageTitle = string.Format(((UnsecuredLayoutsPageBase)this).GetResourceString("WrkStat_PageTitleTemplate", new object[0]), wa.Name);
		if (workflow.AuthorUser != null)
		{
			Literal_Owner.Text = SPHttpUtility.HtmlEncode(((SPPrincipal)workflow.AuthorUser).Name);
		}
		else
		{
			Literal_Owner.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_anonymous", new object[0]));
		}
		bool flag = workflow.ParentList != null && (int)workflow.ParentList.BaseType == 1;
		if (flag)
		{
			Literal_ItemLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("WrkStat_Document", new object[0]));
		}
		else if (ListItem != null && (int)ListItem.FileSystemObjectType == 1)
		{
			Literal_ItemLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("WrkStat_Folder", new object[0]));
		}
		else
		{
			Literal_ItemLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("WrkStat_Item", new object[0]));
		}
		if (ListItem == null)
		{
			StrNameItem = ((UnsecuredLayoutsPageBase)this).GetResourceString(flag ? "WrkStat_DocumentDeleted" : "WrkStat_ItemDeleted", new object[0]);
			StrUrlItem = "";
			StrOnClickItem = "";
			StrOnMouseDownItem = "";
		}
		else
		{
			string text;
			if (flag && DocumentLinkUtility.GetDocumentLinkAttributes(ListItem, "this", out StrOnClickItem, out StrOnMouseDownItem))
			{
				text = ListItem.Url;
			}
			else
			{
				SPForm val = workflow.ParentList.Forms[(PAGETYPE)4];
				text = val.Url + "?ID=" + ((SPItem)ListItem).ID.ToString(CultureInfo.InvariantCulture);
				StrOnClickItem = "";
				StrOnMouseDownItem = "";
			}
			StrNameItem = SimpleNameFromItem(ListItem);
			StrUrlItem = ((UnsecuredLayoutsPageBase)this).Web.Url + '/' + text;
		}
		Literal_Started.Text = SPFieldDateTime.GetFieldValueAsHtml(workflow.Created, ((UnsecuredLayoutsPageBase)this).Web, (SPDateFormat)0);
		Literal_LastRun.Text = SPFieldDateTime.GetFieldValueAsHtml(workflow.Modified, ((UnsecuredLayoutsPageBase)this).Web, (SPDateFormat)0);
		Literal_Status.Text = SPHttpUtility.NoEncode(workflow.GetIStatusAsHtml());
		bool result = false;
		if (WorkflowStatusVisualization != null && workflow.ParentAssociation.BaseTemplate != null && workflow.ParentAssociation.BaseTemplate["ShowPreview"] != null && bool.TryParse((string)workflow.ParentAssociation.BaseTemplate["ShowPreview"], out result) && result)
		{
			WorkflowStatusVisualization.CallFormInitForChildren((object)SPContext.Current.Web);
		}
		else
		{
			((Control)(object)WorkflowStatusVisualization).Visible = false;
		}
		if ((workflow.InternalState & 2) > 0)
		{
			HtmlAnchorEnd.Text = SPHttpUtility.NoEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("WrkStat_End", new object[0]));
			HtmlAnchorEnd.Click += OnClick_HtmlAnchorEnd;
			allowCancellation = workflow.AllowCancellation;
			allowModifications = (allowCancellation || workflow.Author == ((SPMember)workflow.ParentWeb.CurrentUser).ID) && (workflow.InternalState & 0x80) == 0;
			Modifications = new SortedList();
			foreach (SPWorkflowModification item in (SPBaseCollection)workflow.Modifications)
			{
				SPWorkflowModification val2 = item;
				Modifications.Add(val2.Id, val2);
			}
			WTBase = wa.BaseTemplate;
		}
		else
		{
			HG_Actions.Visible = false;
		}
		SPList listById = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListById(workflow.TaskListId, false);
		if (listById != null)
		{
			string format = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("WrkStat_TaskStatusDescription", new object[0]));
			string arg = "<a href=\"" + SPHttpUtility.UrlPathEncode(listById.DefaultViewUrl, true) + "\">" + SPHttpUtility.HtmlEncode(listById.Title) + "</a>";
			labelTaskSection.Text = SPHttpUtility.NoEncode(string.Format(format, arg));
			idTasksView.List = listById;
			SPQuery val3 = new SPQuery(idTasksView.List.DefaultView);
			val3.RowLimit = Math.Min(idTasksView.List.DefaultView.RowLimit, ((UnsecuredLayoutsPageBase)this).Site.WebApplication.MaxItemsPerThrottledOperation);
			val3.Query = "<Where><Eq><FieldRef Name=\"WorkflowInstanceID\"></FieldRef><Value Type=\"Guid\">" + guid.ToString() + "</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";
			val3.ViewFields = "<FieldRef Name=\"AssignedTo\" /><FieldRef Name=\"LinkTitle2\" /><FieldRef Name=\"DueDate\" /><FieldRef Name=\"Status\" /><FieldRef Name=\"WorkflowLink\" /><FieldRef Name=\"WorkflowOutcome\" />";
			idTasksView.Query = val3;
			string text2 = CachedTaskQueryString.Value;
			string text3 = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "View");
			if (string.IsNullOrEmpty(text2) || (!string.IsNullOrEmpty(text3) && idTasksView.List.DefaultView.ID == new Guid(text3)))
			{
				text2 = ((Page)this).Request.ServerVariables["QUERY_STRING"];
			}
			if (SetCamlVariablesFromQueryString(idTasksView, text2))
			{
				CachedTaskQueryString.Value = text2;
			}
		}
		else
		{
			idTasksViewError.Visible = true;
			labelTaskSection.Visible = false;
			((Control)(object)idTasksView).Visible = false;
		}
		SPList listById2 = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetListById(workflow.HistoryListId, false);
		if (listById2 != null)
		{
			labelHistorySection.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("WrkStat_WorkflowHistoryDescription", new object[0]));
			idHistoryView.List = listById2;
			SPQuery val4 = new SPQuery(idHistoryView.List.DefaultView);
			val4.RowLimit = Math.Min(50u, ((UnsecuredLayoutsPageBase)this).Site.WebApplication.MaxItemsPerThrottledOperation);
			val4.ViewFields = "<FieldRef Name=\"Occurred\" /><FieldRef Name=\"Event\" /><FieldRef Name=\"User\" /><FieldRef Name=\"Description\" /><FieldRef Name=\"Outcome\" />";
			val4.Query = "<Where><Eq><FieldRef Name=\"WorkflowInstance\"></FieldRef><Value Type=\"Text\">" + guid.ToString("B", CultureInfo.InvariantCulture) + "</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";
			idHistoryView.Query = val4;
			string text4 = CachedHistoryQueryString.Value;
			string text5 = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "View");
			if (string.IsNullOrEmpty(text4) || (!string.IsNullOrEmpty(text5) && idHistoryView.List.DefaultView.ID == new Guid(text5)))
			{
				text4 = ((Page)this).Request.QueryString.ToString();
			}
			if (SetCamlVariablesFromQueryString(idHistoryView, text4))
			{
				CachedHistoryQueryString.Value = text4;
			}
		}
		else
		{
			idHistoryViewError.Visible = true;
			labelHistorySection.Visible = false;
			((Control)(object)idHistoryView).Visible = false;
		}
		int num = 3073;
		int num2 = 80;
		idPendingEvents.Visible = (workflow.InternalState & num) != 0 && (workflow.InternalState & num2) == 0 && ((SPBaseCollection)workflow.PendingEvents).Count > 0;
		if (idPendingEvents.Visible && workflow.HasWakeupTime && ((SPBaseCollection)workflow.PendingEvents).Count == 1)
		{
			idPendingEvents.Visible = false;
		}
	}

	protected void OnClick_HtmlAnchorEnd(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if ((workflow.InternalState & 2) > 0 || (workflow.GetIStatus(0) != 0 && workflow.GetIStatus(0) != 4))
		{
			SPWorkflowManager.CancelWorkflow(workflow);
			HG_Actions.Visible = false;
			Literal_Status.Text = SPHttpUtility.NoEncode(workflow.GetIStatusAsHtml(4));
		}
	}

	protected string SimpleNameFromItem(SPListItem item)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		string text = item.Name;
		if ((int)item.ParentList.BaseType == 1)
		{
			text = Path.GetFileNameWithoutExtension(text);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("NoTitle", new object[0]);
		}
		return text;
	}

	protected void AddLink(object sender, AddLinkEventArgs e)
	{
		HyperLink link = e.Link;
		if (link != null && List != null)
		{
			link.NavigateUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(link.NavigateUrl, "List", List.ID.ToString("B").ToUpper());
		}
	}

	protected int CalculateModificationStrings(out string[] modificationNames, out string[] modificationUrls)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		modificationNames = null;
		modificationUrls = null;
		if (string.IsNullOrEmpty(ModificationUrl))
		{
			return 0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(((UnsecuredLayoutsPageBase)this).Web.Url);
		stringBuilder.Append("/");
		stringBuilder.Append(ModificationUrl);
		if (ModificationUrl.IndexOf("?") == -1)
		{
			stringBuilder.Append("?");
		}
		else
		{
			stringBuilder.Append("&");
		}
		if (ListItem != null)
		{
			stringBuilder.Append("ID=");
			stringBuilder.Append(((SPItem)ListItem).ID);
			stringBuilder.Append("&");
		}
		if (List != null)
		{
			stringBuilder.Append("List=");
			stringBuilder.Append(List.ID.ToString());
			stringBuilder.Append("&");
		}
		stringBuilder.Append("WorkflowInstanceID=");
		stringBuilder.Append(StrGuidWorkflow);
		stringBuilder.Append("&Source=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(((Page)this).Request.RawUrl));
		List<TwoStrings> list = new List<TwoStrings>();
		string text = stringBuilder.ToString();
		foreach (DictionaryEntry modification in Modifications)
		{
			SPWorkflowModification val = (SPWorkflowModification)modification.Value;
			string text2 = (string)WTBase["Modification_" + val.TypeId.ToString() + "_NameFormat"];
			string text3 = ((string.IsNullOrEmpty(val.NameFormatData) || string.IsNullOrEmpty(text2)) ? ((string)WTBase["Modification_" + val.TypeId.ToString() + "_Name"]) : string.Format(CultureInfo.CurrentCulture, text2, new object[1] { val.NameFormatData }));
			if (!string.IsNullOrEmpty(text3))
			{
				string @string = text + "&ModificationID=" + val.Id.ToString();
				list.Add(new TwoStrings(text3, @string));
			}
		}
		list.Sort();
		modificationNames = new string[list.Count];
		modificationUrls = new string[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			TwoStrings twoStrings = list[i];
			modificationNames[i] = twoStrings._string1;
			modificationUrls[i] = twoStrings._string2;
		}
		return list.Count;
	}

	private bool SetCamlVariablesFromQueryString(ListViewByQuery listViewByQuery, string queryString)
	{
		if (listViewByQuery == null)
		{
			throw new ArgumentNullException("listViewByQuery");
		}
		if (string.IsNullOrEmpty(queryString))
		{
			return false;
		}
		NameValueCollection nameValueCollection = new NameValueCollection();
		StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
		string[] array = queryString.Split(new char[1] { '&' }, options);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new char[1] { '=' }, options);
			if (array3[0].Equals("View"))
			{
				string text2 = SPHttpUtility.UrlKeyValueDecode(array3[1]);
				if (string.IsNullOrEmpty(text2) || listViewByQuery.List.DefaultView.ID != new Guid(text2))
				{
					return false;
				}
			}
			nameValueCollection.Add(SPHttpUtility.UrlKeyValueDecode(array3[0]), SPHttpUtility.UrlKeyValueDecode(array3[1]));
		}
		listViewByQuery.CamlVariables = nameValueCollection;
		return true;
	}
}
