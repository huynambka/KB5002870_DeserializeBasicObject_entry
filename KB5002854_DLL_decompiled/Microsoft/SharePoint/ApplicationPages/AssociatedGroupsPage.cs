using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AssociatedGroupsPage : WebAdminPageBase
{
	private const char EntitySeparator = ',';

	protected PeopleEditor AssociatedGroups;

	public override string PageToRedirectOnCancel => "people.aspx";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected override void OnLoad(EventArgs e)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		List<int> list = PeopleGroupPageBase.ParseAssociateGroupsFromString(((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associategroups"] as string);
		if (list.Count <= 0)
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		SPGroupCollection collection = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups.GetCollection(list.ToArray());
		foreach (SPGroup item in (SPBaseCollection)collection)
		{
			SPGroup val = item;
			SPPrincipalInfo val2 = SPPrincipalInfo.CreateFromAccountName((MatchType)1, (SPPrincipalType)8, ((SPPrincipal)val).Name, (SPPrincipal)(object)val);
			PickerEntity val3 = PeopleEditor.ConvertPrincipalInfoToPickerEntity(val2);
			val3.IsResolved = true;
			arrayList.Add(val3);
		}
		AssociatedGroups.ValidateResolvedEntity = false;
		((EntityEditor)AssociatedGroups).UpdateEntities(arrayList);
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PickerEntity resolvedEntity in ((EntityEditor)AssociatedGroups).ResolvedEntities)
		{
			PickerEntity val = resolvedEntity;
			string value = val.EntityData[PeopleInfo.SPGroupId] as string;
			if (!string.IsNullOrEmpty(value))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(value);
			}
		}
		((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associategroups"] = stringBuilder.ToString();
		((UnsecuredLayoutsPageBase)this).Web.Update();
		SPUtility.Redirect("people.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
	}
}
