using System;
using System.Collections;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentTypePageUtil
{
	public static void RenderPageTitle(UnsecuredLayoutsPageBase page, SPList list, SPContentType contentType, string keyWeb, string keyList)
	{
		string text = (contentType.Sealed ? page.GetResourceString("managecontenttype_locked", new object[0]) : ((!contentType.ReadOnly) ? string.Empty : page.GetResourceString("managecontenttype_readonly", new object[0])));
		TextWriter output = HttpContext.Current.Response.Output;
		if (list != null)
		{
			SPHttpUtility.HtmlEncode(page.GetResourceString(keyList, new object[2] { contentType.Name, text }), output);
		}
		else
		{
			SPHttpUtility.HtmlEncode(page.GetResourceString(keyWeb, new object[2] { contentType.Name, text }), output);
		}
	}

	internal static string GetPickerAllGroupDescription(SPField field)
	{
		return GetPickerAllGroupDescription(field, field.Group);
	}

	internal static void RedirectOnSaveConflict()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		throw new SPException(SPResource.GetString("ListVersionMismatch", new object[0]));
	}

	internal static string GetPickerAllGroupDescription(SPField field, string group)
	{
		string text = field.Description;
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("PickerNoDescription", new object[0]);
		}
		return text + "\n\n" + SPResource.GetString("PickerGroup", new object[0]) + ": " + group;
	}

	internal static string GetPickerAllGroupDescription(SPContentType ct)
	{
		string text = ct.Description;
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("PickerNoDescription", new object[0]);
		}
		return text + "\n\n" + SPResource.GetString("PickerGroup", new object[0]) + ": " + ct.Group;
	}

	internal static bool CanBeChanged(SPField field)
	{
		return field.CanBeDisplayedInEditForm;
	}

	internal static bool IsInHiddenGroup(string groupName)
	{
		return groupName == "_Hidden";
	}

	internal static bool IsInHiddenGroup(SPContentType ct)
	{
		return ct.Group == "_Hidden";
	}

	internal static bool IsInHiddenGroup(SPField field)
	{
		return field.Group == "_Hidden";
	}

	internal static bool CanBeAdded(SPField field)
	{
		if (!field.CanBeDisplayedInEditForm)
		{
			return false;
		}
		if (string.IsNullOrEmpty(field.Title))
		{
			return false;
		}
		if (IsInHiddenGroup(field))
		{
			return false;
		}
		return true;
	}

	public static SPContentType GetSource(SPField field, SPContentType ct, SPContentTypeCollection availableCts)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		if (availableCts == null)
		{
			throw new ArgumentNullException("availableCts");
		}
		if (ct.Id == SPContentTypeId.Root)
		{
			return ct;
		}
		SPContentTypeId id = ct.Id;
		SPContentType val = availableCts[((SPContentTypeId)(ref id)).Parent];
		SPContentTypeId id3;
		do
		{
			if (val == null || val.FieldLinks[field.Id] == null)
			{
				return ct;
			}
			ct = val;
			SPContentTypeId id2 = ct.Id;
			val = availableCts[((SPContentTypeId)(ref id2)).Parent];
			if (val == null)
			{
				break;
			}
			id3 = val.Id;
		}
		while (((SPContentTypeId)(ref id3)).Length != 0);
		return ct;
	}

	internal static void FetchGroups(ICollection inputGroupNames, Control listExistingGroup, string defaultGroup, string firstGroup)
	{
		ArrayList arrayList = new ArrayList();
		if (defaultGroup != null)
		{
			arrayList.Add(defaultGroup);
		}
		if (firstGroup != null && defaultGroup != firstGroup)
		{
			arrayList.Add(firstGroup);
		}
		foreach (string inputGroupName in inputGroupNames)
		{
			if (inputGroupName == null || inputGroupName.Length <= 0 || IsInHiddenGroup(inputGroupName))
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < arrayList.Count; i++)
			{
				if (inputGroupName == (string)arrayList[i])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				arrayList.Add(inputGroupName);
			}
		}
		arrayList.Sort(new GroupNameComparer(firstGroup));
		if (listExistingGroup is HtmlSelect htmlSelect)
		{
			htmlSelect.DataSource = arrayList;
			htmlSelect.DataBind();
			if (defaultGroup != null)
			{
				htmlSelect.Items.FindByValue(defaultGroup).Selected = true;
			}
			return;
		}
		DropDownList dropDownList = (DropDownList)listExistingGroup;
		dropDownList.DataSource = arrayList;
		dropDownList.DataBind();
		if (defaultGroup != null)
		{
			dropDownList.Items.FindByValue(defaultGroup).Selected = true;
		}
	}

	internal static void FetchContentTypeGroups(ICollection contentTypes, Control listExistingGroup, string defaultGroup, string firstGroup)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (contentTypes == null)
		{
			throw new ArgumentNullException("contentTypes");
		}
		if (listExistingGroup == null)
		{
			throw new ArgumentNullException("listExistingGroup");
		}
		ArrayList arrayList = new ArrayList();
		foreach (SPContentType contentType in contentTypes)
		{
			SPContentType val = contentType;
			arrayList.Add(val.Group);
		}
		FetchGroups(arrayList, listExistingGroup, defaultGroup, firstGroup);
	}

	public static void FetchFieldGroups(ICollection fields, Control listExistingGroup, string defaultGroup, string firstGroup)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		if (listExistingGroup == null)
		{
			throw new ArgumentNullException("listExistingGroup");
		}
		ArrayList arrayList = new ArrayList();
		foreach (SPField field in fields)
		{
			SPField val = field;
			arrayList.Add(val.Group);
		}
		FetchGroups(arrayList, listExistingGroup, defaultGroup, firstGroup);
	}
}
