using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreatePage : ViewListsPage
{
	public override RequestResources RequestResources => (RequestResources)(((UnsecuredLayoutsPageBase)this).RequestResources | 1);

	protected bool IsBlogTemplateAvailable
	{
		get
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			SPWebTemplateCollection val = null;
			try
			{
				val = ((UnsecuredLayoutsPageBase)this).Web.GetAvailableWebTemplates(((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.LocaleId);
			}
			catch (Exception)
			{
			}
			if (val != null)
			{
				foreach (SPWebTemplate item in (SPBaseCollection)val)
				{
					SPWebTemplate val2 = item;
					if (val2.ID == 9 && val2.Configuration == 0)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	protected bool IsTeamSiteTemplateAvailable
	{
		get
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			SPWebTemplateCollection val = null;
			try
			{
				val = ((UnsecuredLayoutsPageBase)this).Web.GetAvailableWebTemplates(((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.LocaleId);
			}
			catch (Exception)
			{
			}
			if (val != null)
			{
				foreach (SPWebTemplate item in (SPBaseCollection)val)
				{
					SPWebTemplate val2 = item;
					if (val2.ID == 1 && val2.Configuration == 0)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public CreatePage()
	{
		bIsCreatePage = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => base.LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		bool flag = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)8388608);
		bool flag2 = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2048);
		if (!flag && !flag2)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		L_szCustom_Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryCustomLists_Text", new object[0]);
		pageUrl = "create.aspx";
	}

	protected override void SetupListColumns()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected I4, but got Unknown
		ArrayList arrayList = new ArrayList();
		SPListTemplateCollection listTemplates = ((UnsecuredLayoutsPageBase)this).Web.ListTemplates;
		SPListTemplateCollection customListTemplates = ((UnsecuredLayoutsPageBase)this).Web.Site.GetCustomListTemplates(((UnsecuredLayoutsPageBase)this).Web);
		addListTemplatesToList(arrayList, listTemplates);
		addListTemplatesToList(arrayList, customListTemplates);
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryLibraries_Text", new object[0]);
		string resourceString2 = ((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryCommunications_Text", new object[0]);
		string resourceString3 = ((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryTracking_Text", new object[0]);
		string resourceString4 = ((UnsecuredLayoutsPageBase)this).GetResourceString("createlsts_L_categoryCustomLists_Text", new object[0]);
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		ArrayList arrayList4 = new ArrayList();
		ArrayList arrayList5 = new ArrayList();
		foreach (SPListTemplate item in arrayList)
		{
			SPListTemplate val = item;
			SPListCategoryType categoryType = val.CategoryType;
			switch (categoryType - 1)
			{
			case 0:
				arrayList2.Add(val);
				break;
			case 1:
				arrayList3.Add(val);
				break;
			case 2:
				arrayList4.Add(val);
				break;
			case 3:
				arrayList5.Add(val);
				break;
			}
		}
		addColumnToPage(resourceString, arrayList2, force: false);
		addColumnToPage(resourceString2, arrayList3, force: false);
		addColumnToPage(resourceString3, arrayList4, force: false);
		addColumnToPage(resourceString4, arrayList5, force: false);
		if (!bBaseTypeInited)
		{
			bIsMWS = SPMeeting.IsMeetingWorkspaceWeb(((UnsecuredLayoutsPageBase)this).Web);
			if (!bIsMWS)
			{
				addColumnToPage(L_szWebpages_Text, new ArrayList(), force: true);
			}
		}
	}

	protected override void InitPageDescriptionAndButton()
	{
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_Create0_Text", new object[0]);
		LabelPageDescription.Text = SPHttpUtility.HtmlEncode(resourceString);
	}

	private void addColumnToPage(string categoryName, ArrayList categoryItems, bool force)
	{
		if (categoryItems.Count > 0 || force)
		{
			rgRgs.Add((object)(SPBaseType)(-1));
			rgRgs.Add((object)(SPListTemplateType)(-1));
			rgRgs.Add(categoryName);
			rgRgs.Add("");
			rgRgs.Add("");
			rgRgs.Add(categoryItems);
		}
	}

	private void addListTemplatesToList(ArrayList dst, SPListTemplateCollection source)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		if (source == null)
		{
			return;
		}
		foreach (SPListTemplate item in (SPBaseCollection)source)
		{
			SPListTemplate val = item;
			if ((!bBaseTypeInited || (val.BaseType == spBaseType && ((int)spBaseType != 1 || (int)spListTemplate == -1 || spListTemplate == val.Type) && ((int)spBaseType != 0 || !(strSpecialGrouping == "custom") || (int)val.Type == 100))) && val.Name != null && !val.Hidden && !val.Unique)
			{
				dst.Add(val);
			}
		}
	}
}
