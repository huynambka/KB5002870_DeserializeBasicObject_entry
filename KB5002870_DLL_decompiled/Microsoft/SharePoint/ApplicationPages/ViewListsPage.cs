using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ViewListsPage : LayoutsPageBase
{
	protected SPBaseType spBaseType = (SPBaseType)(-1);

	protected bool bBaseTypeInited;

	protected bool bShowSites;

	protected bool bShowRecycleBin = true;

	protected int citemsRecycled;

	protected SPListTemplateType spListTemplate = (SPListTemplateType)(-1);

	protected SPListTemplateType spListTemplateFilter = (SPListTemplateType)(-1);

	protected bool bShowExternalDataListCountInfo;

	protected string strSpecialGrouping;

	protected string pageUrl;

	protected ArrayList rgRgs = new ArrayList();

	protected int iCategorySize = 6;

	protected ArrayList rgCustom = new ArrayList();

	protected SPListCollection spLists;

	protected SPListCollection spListsIssue;

	protected string L_szCustom_Text;

	protected string L_szWebpages_Text;

	protected ArrayList createPageTmplColl;

	protected bool bIsMWS;

	protected bool bIsCreatePage;

	protected Label LabelPageDescription;

	protected SPLinkButton diidIONewList;

	protected SPLinkButton diidIORssLink;

	protected override bool AllowAnonymousAccess => true;

	protected int RecycleBinItemCount
	{
		get
		{
			if (!bShowRecycleBin)
			{
				return 0;
			}
			return citemsRecycled;
		}
	}

	protected string GetRootFolderOfList(SPList list)
	{
		return list.RootFolderUrl;
	}

	protected virtual void SetupListColumns()
	{
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Invalid comparison between Unknown and I4
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected I4, but got Unknown
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Invalid comparison between Unknown and I4
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Invalid comparison between Unknown and I4
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Invalid comparison between Unknown and I4
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Invalid comparison between Unknown and I4
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Invalid comparison between Unknown and I4
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Invalid comparison between Unknown and I4
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Invalid comparison between Unknown and I4
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szLists_Text", new object[0]);
		string resourceString2 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szDocLib_Text", new object[0]);
		string resourceString3 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szImgLib_Text", new object[0]);
		string resourceString4 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szDisc_Text", new object[0]);
		string resourceString5 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szSurvey_Text", new object[0]);
		((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szIssue_Text", new object[0]);
		string resourceString6 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoLists_Text", new object[0]);
		string resourceString7 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoLists1_Text", new object[0]);
		string resourceString8 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoLists2_Text", new object[0]);
		string resourceString9 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoDocLib_Text", new object[0]);
		string resourceString10 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoDocLib1_Text", new object[0]);
		string resourceString11 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoDocLib2_Text", new object[0]);
		string resourceString12 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoImgLib_Text", new object[0]);
		string resourceString13 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoImgLib1_Text", new object[0]);
		string resourceString14 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoImgLib2_Text", new object[0]);
		string resourceString15 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoDisc_Text", new object[0]);
		string resourceString16 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoDisc1_Text", new object[0]);
		string resourceString17 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoDisc2_Text", new object[0]);
		string resourceString18 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoSurvey_Text", new object[0]);
		string resourceString19 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoSurvey1_Text", new object[0]);
		string resourceString20 = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szNoSurvey2_Text", new object[0]);
		ArrayList arrayList = new ArrayList();
		rgRgs.Add((object)(SPBaseType)1);
		rgRgs.Add((object)(SPListTemplateType)(-1));
		rgRgs.Add(resourceString2);
		STS_RG_ADDTEXT(resourceString9, resourceString10, resourceString11);
		rgRgs.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)1));
		rgRgs.Add(arrayList);
		ArrayList arrayList2 = new ArrayList();
		rgRgs.Add((object)(SPBaseType)1);
		rgRgs.Add((object)(SPListTemplateType)109);
		rgRgs.Add(resourceString3);
		STS_RG_ADDTEXT(resourceString12, resourceString13, resourceString14);
		rgRgs.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)1) + "&ListTemplate=" + Convert.ToInt32((object)(SPListTemplateType)109));
		rgRgs.Add(arrayList2);
		ArrayList arrayList3 = new ArrayList();
		rgRgs.Add((object)(SPBaseType)0);
		rgRgs.Add((object)(SPListTemplateType)(-1));
		rgRgs.Add(resourceString);
		STS_RG_ADDTEXT(resourceString6, resourceString7, resourceString8);
		rgRgs.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)0));
		rgRgs.Add(arrayList3);
		ArrayList arrayList4 = null;
		arrayList4 = new ArrayList();
		rgRgs.Add((object)(SPBaseType)0);
		rgRgs.Add((object)(SPListTemplateType)108);
		rgRgs.Add(resourceString4);
		STS_RG_ADDTEXT(resourceString15, resourceString16, resourceString17);
		rgRgs.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)0) + "&ListTemplate=" + Convert.ToInt32((object)(SPListTemplateType)108));
		rgRgs.Add(arrayList4);
		ArrayList arrayList5 = new ArrayList();
		rgRgs.Add((object)(SPBaseType)4);
		rgRgs.Add((object)(SPListTemplateType)(-1));
		rgRgs.Add(resourceString5);
		STS_RG_ADDTEXT(resourceString18, resourceString19, resourceString20);
		rgRgs.Add("?BaseType=" + Convert.ToInt32((object)(SPBaseType)4));
		rgRgs.Add(arrayList5);
		int num = 0;
		if (!bShowSites)
		{
			SPBaseType val = (((int)spBaseType != 0) ? ((SPBaseType)(-1)) : ((SPBaseType)5));
			spLists = ((UnsecuredLayoutsPageBase)this).Web.GetListsOfType(spBaseType, val, true);
			spLists.IncludeRootFolder = true;
			num = ((SPBaseCollection)spLists).Count;
			if (bShowRecycleBin)
			{
				citemsRecycled = spLists.RecycleBinCount;
			}
		}
		for (int i = 0; i < num; i++)
		{
			SPBaseType baseType = spLists[i].BaseType;
			SPListTemplateType baseTemplate = spLists[i].BaseTemplate;
			if (((int)spListTemplateFilter != -1 && spListTemplateFilter != spLists[i].BaseTemplate) || spLists[i].Hidden)
			{
				continue;
			}
			SPBaseType val2 = baseType;
			switch ((int)val2)
			{
			case 0:
				if ((int)baseTemplate == 108)
				{
					if (!bBaseTypeInited || (int)spListTemplate == 108)
					{
						arrayList4.Add(i);
					}
				}
				else if (!bBaseTypeInited || (int)spListTemplate != 108)
				{
					arrayList3.Add(i);
				}
				break;
			case 1:
				if ((int)baseTemplate == 109)
				{
					if (!bBaseTypeInited || (int)spListTemplate == 109)
					{
						arrayList2.Add(i);
					}
				}
				else if (!bBaseTypeInited || (int)spListTemplate != 109)
				{
					arrayList.Add(i);
				}
				break;
			case 3:
				arrayList4.Add(i);
				break;
			case 4:
				arrayList5.Add(i);
				break;
			case 5:
				if (!bBaseTypeInited || (int)spListTemplate != 108)
				{
					arrayList3.Add(i);
				}
				break;
			}
		}
		pageUrl = "viewlsts.aspx";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "BaseType");
		if (num.HasValue)
		{
			spBaseType = (SPBaseType)num.Value;
			bBaseTypeInited = true;
		}
		int? num2 = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "ListTemplate");
		if (num2.HasValue)
		{
			spListTemplate = (SPListTemplateType)num2.Value;
		}
		int? num3 = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "ListTemplateFilter");
		if (num3.HasValue)
		{
			spListTemplateFilter = (SPListTemplateType)num3.Value;
		}
		if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "ShowSites"))
		{
			bShowSites = true;
		}
		bShowRecycleBin = !bShowSites && !bBaseTypeInited;
		strSpecialGrouping = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "grouping");
		L_szCustom_Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szCustom_Text", new object[0]);
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion > 3)
		{
			L_szWebpages_Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szWebpages_TextV4", new object[0]);
		}
		else
		{
			L_szWebpages_Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szWebpages_Text", new object[0]);
		}
		SetupListColumns();
		InitPageDescriptionAndButton();
		if (((DeltaPage)this).IsClientRender)
		{
			SPPageContextInfo pageContextInfo = ((DeltaPage)this).PageContextInfo;
			if (pageContextInfo != null)
			{
				pageContextInfo.RecycleBinItemCount = citemsRecycled;
			}
		}
	}

	protected virtual void InitPageDescriptionAndButton()
	{
		diidIONewList.Text = SPHttpUtility.NoEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szCreateBtn_Text", new object[0]));
		if (!bShowSites)
		{
			diidIONewList.OnClientClick = "return LaunchCreateHandler('All');";
			((SPSecurityTrimmedControl)diidIONewList).PermissionMode = (PermissionMode)1;
			diidIONewList.Permissions = (SPBasePermissions)8390656;
			LabelPageDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szLOL_Text", new object[0]));
			diidIONewList.NavigateUrl = "create.aspx";
		}
		else
		{
			diidIONewList.OnClientClick = "return LaunchCreateHandler('Site');";
			diidIONewList.Permissions = (SPBasePermissions)8388608;
			diidIONewList.NavigateUrl = "newsbweb.aspx";
		}
	}

	private void STS_RG_ADDTEXT(string TXT, string TXT1, string TXT2)
	{
		if (((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			rgRgs.Add(TXT);
		}
		else
		{
			rgRgs.Add(TXT2);
		}
	}
}
