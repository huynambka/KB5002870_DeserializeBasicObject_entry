using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddContentTypeToListPage : WebAdminPageBase
{
	protected GroupedItemPicker Picker;

	private SPList m_list;

	protected SPList CurrentList
	{
		get
		{
			if (m_list == null)
			{
				Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "List").Value;
				m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[value];
			}
			return m_list;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)CurrentList;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		string text = SPResource.GetString(((UnsecuredLayoutsPageBase)this).Web.UICulture, "AllContentTypesGroup", new object[0]);
		SPList currentList = CurrentList;
		((Control)(object)this).ViewState["Version"] = CurrentList.Version;
		SPContentTypeCollection availableContentTypes = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes;
		SPContentTypeCollection contentTypes = CurrentList.ContentTypes;
		foreach (SPContentType item in (SPBaseCollection)availableContentTypes)
		{
			SPContentType val = item;
			if (ContentTypePageUtil.IsInHiddenGroup(val) || !currentList.IsContentTypeAllowed(val))
			{
				continue;
			}
			SPContentTypeId id = val.Id;
			if (((SPContentTypeId)(ref id)).IsFolder && !currentList.ServerTemplateCanCreateFolders)
			{
				if ((int)currentList.BaseTemplate != 108)
				{
					continue;
				}
				SPContentTypeId id2 = val.Id;
				if (((SPContentTypeId)(ref id2)).IsNonDiscussionFolder)
				{
					continue;
				}
			}
			bool flag = false;
			foreach (SPContentType item2 in (SPBaseCollection)contentTypes)
			{
				SPContentType val2 = item2;
				SPContentTypeId id3 = val2.Id;
				if (((SPContentTypeId)(ref id3)).Parent == val.Id)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				string text2 = val.Group;
				if (val.Group == null || val.Group.Length == 0)
				{
					text2 = SPResource.GetString(((UnsecuredLayoutsPageBase)this).Web.UICulture, "CustomContentTypesGroup", new object[0]);
				}
				string text3 = val.Name;
				if (val.Id == SPBuiltInContentTypeId.UntypedDocument)
				{
					text3 = SPResource.GetString("UntypedDocumentOnAddToList", new object[0]);
				}
				Picker.AddItem(((object)val.Id/*cast due to .constrained prefix*/).ToString(), text3, ContentTypePageUtil.GetPickerAllGroupDescription(val), text2);
				Picker.AddItem(((object)val.Id/*cast due to .constrained prefix*/).ToString(), text3, ContentTypePageUtil.GetPickerAllGroupDescription(val), text);
			}
		}
		Picker.Comparer = new ChoiceComparerWithDefaultGroup(text, allowDuplicates: true);
	}

	protected void Update(object o, EventArgs e)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		ICollection selectedIds = Picker.SelectedIds;
		if (selectedIds.Count > 0)
		{
			if (CurrentList.Version != (int)((Control)(object)this).ViewState["Version"])
			{
				ContentTypePageUtil.RedirectOnSaveConflict();
			}
			List<SPContentType> list = new List<SPContentType>();
			SPContentTypeCollection contentTypes = CurrentList.ContentTypes;
			SPContentTypeCollection availableContentTypes = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes;
			SPContentTypeId val = default(SPContentTypeId);
			foreach (string item in selectedIds)
			{
				((SPContentTypeId)(ref val))._002Ector(item);
				if (contentTypes[val] == null && availableContentTypes[val] != null)
				{
					list.Add(availableContentTypes[val]);
				}
			}
			if (list.Count > 0)
			{
				List<SPContentType> list2 = new List<SPContentType>();
				foreach (SPContentType item2 in list)
				{
					list2.Add(contentTypes.Add(item2));
				}
				IList<SPContentType> uniqueContentTypeOrder = CurrentList.RootFolder.UniqueContentTypeOrder;
				if (uniqueContentTypeOrder != null)
				{
					List<SPContentType> list3 = new List<SPContentType>(uniqueContentTypeOrder);
					foreach (SPContentType item3 in list2)
					{
						if (item3.IsAllowedInContentTypeOrder)
						{
							list3.Add(item3);
						}
					}
					CurrentList.RootFolder.UniqueContentTypeOrder = list3;
					CurrentList.RootFolder.Update();
				}
			}
		}
		SPUtility.Redirect("listedit.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(CurrentList.ID), (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
