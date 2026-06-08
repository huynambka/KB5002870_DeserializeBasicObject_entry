using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class LookupRelationshipsEditor : UserControl
{
	protected SPFieldLookup fldLookup;

	protected InputFormSection inputSectionLookupRelationships;

	protected string m_allowMultiValClientId;

	internal bool IsHidden
	{
		get
		{
			if (ViewState["IsHidden"] == null)
			{
				return false;
			}
			return (bool)ViewState["IsHidden"];
		}
		set
		{
			ViewState["IsHidden"] = value;
		}
	}

	protected bool IsRIPanelVisible
	{
		get
		{
			if (ViewState["IsRIPanelVisible"] == null)
			{
				return false;
			}
			return (bool)ViewState["IsRIPanelVisible"];
		}
		set
		{
			ViewState["IsRIPanelVisible"] = value;
		}
	}

	protected bool IsRelationshipCheckboxVisible
	{
		get
		{
			if (ViewState["IsRelationshipCheckboxVisible"] == null)
			{
				return false;
			}
			return (bool)ViewState["IsRelationshipCheckboxVisible"];
		}
		set
		{
			ViewState["IsRelationshipCheckboxVisible"] = value;
		}
	}

	internal bool DoesUserHaveRequiredPermissionsOnTargetList(string strLookupList, bool bIsNewField)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)inputSectionLookupRelationships).Visible && IsRIPanelVisible)
		{
			SPRelationshipDeleteBehavior deleteBehavior = (SPRelationshipDeleteBehavior)0;
			bool bRIEnforced = false;
			GetDeleteBehaviorFromRequestForm(out deleteBehavior, out bRIEnforced);
			if ((int)deleteBehavior != 0)
			{
				Guid? lookupWebId = null;
				if (!bIsNewField)
				{
					SPField fieldFromQueryString = FieldCustomizationPage.GetFieldFromQueryString(Page.Request, SPContext.Current.List.Fields);
					SPFieldLookup val = (SPFieldLookup)(object)((fieldFromQueryString is SPFieldLookup) ? fieldFromQueryString : null);
					if (val != null)
					{
						strLookupList = val.LookupList;
						lookupWebId = val.LookupWebId;
					}
				}
				SPList lookupList = LookupFieldEditor.GetLookupList(SPControl.GetContextWeb(Context), strLookupList, lookupWebId);
				if (lookupList == null)
				{
					throw new SPException(SPResource.GetString("LookupListDeleted", new object[0]));
				}
				return lookupList.DoesUserHavePermissionsForUI((SPBasePermissions)2048);
			}
		}
		return true;
	}

	public void InitializeWithField(SPFieldLookup lookupField, string allowMultiValClientId, bool bTargetListChanged)
	{
		fldLookup = lookupField;
		m_allowMultiValClientId = allowMultiValClientId;
		if (Page.IsPostBack && !bTargetListChanged)
		{
			return;
		}
		((Control)(object)inputSectionLookupRelationships).Visible = true;
		IsRIPanelVisible = true;
		IsRelationshipCheckboxVisible = true;
		if (IsHidden || SPContext.Current.List == null)
		{
			IsRIPanelVisible = false;
			IsRelationshipCheckboxVisible = false;
		}
		else if (lookupField != null)
		{
			if (!SPUtility.DoesFieldSupportIsRelationship(lookupField))
			{
				IsRelationshipCheckboxVisible = false;
				IsRIPanelVisible = false;
			}
			if (lookupField.LookupWebId != SPContext.Current.Web.ID || lookupField.CountRelated)
			{
				IsRIPanelVisible = false;
			}
			if (lookupField.IsRelationship)
			{
				IsRelationshipCheckboxVisible = false;
			}
		}
		else
		{
			IsRelationshipCheckboxVisible = false;
		}
		if (!IsRelationshipCheckboxVisible && !IsRIPanelVisible)
		{
			((Control)(object)inputSectionLookupRelationships).Visible = false;
		}
	}

	private void GetDeleteBehaviorFromRequestForm(out SPRelationshipDeleteBehavior deleteBehavior, out bool bRIEnforced)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected I4, but got Unknown
		deleteBehavior = (SPRelationshipDeleteBehavior)0;
		bRIEnforced = false;
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "EnforceRI", (SPRequestParameterSource)1);
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "ChooseRelationshipDeleteBehavior", (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value) && SPUtility.StsCompareStrings(value, "on"))
		{
			bRIEnforced = true;
		}
		if (bRIEnforced && !string.IsNullOrEmpty(value2) && (SPUtility.StsCompareStrings(value2, "Cascade") || SPUtility.StsCompareStrings(value2, "Restrict")))
		{
			deleteBehavior = (SPRelationshipDeleteBehavior)(int)(SPRelationshipDeleteBehavior)Enum.Parse(typeof(SPRelationshipDeleteBehavior), value2);
		}
	}

	internal void OnSaveChange(SPFieldLookup lookupField)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)(object)inputSectionLookupRelationships).Visible)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "IsRelationship", (SPRequestParameterSource)1);
		bool flag = true;
		SPRelationshipDeleteBehavior deleteBehavior = (SPRelationshipDeleteBehavior)0;
		bool bRIEnforced = false;
		if (IsRIPanelVisible)
		{
			GetDeleteBehaviorFromRequestForm(out deleteBehavior, out bRIEnforced);
			if (bRIEnforced && !((SPField)lookupField).Indexed)
			{
				int num = 0;
				foreach (SPField item in (SPBaseCollection)SPContext.Current.List.Fields)
				{
					SPField val = item;
					if (val.Indexed)
					{
						num++;
					}
				}
				if (num >= SPFieldIndexCollection.Capacity)
				{
					throw new SPException(SPResource.GetString("TooManyIndexedFieldsFromFldEdit", new object[1] { SPFieldIndexCollection.Capacity }));
				}
				((SPField)lookupField).Indexed = true;
			}
			lookupField.RelationshipDeleteBehavior = deleteBehavior;
		}
		if (IsRelationshipCheckboxVisible)
		{
			flag = ((!string.IsNullOrEmpty(value) && SPUtility.StsCompareStrings(value, "on")) ? true : false);
			if ((int)deleteBehavior != 0)
			{
				flag = true;
			}
			lookupField.IsRelationship = flag;
		}
	}

	protected void GetDeleteBehaviorInternal(out bool bCascadeDeleteChecked, out bool bRestrictDeleteChecked, out bool bEnforceRI, out bool bIsRelationship)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (!Page.IsPostBack)
		{
			SPRelationshipDeleteBehavior val = (SPRelationshipDeleteBehavior)((fldLookup != null) ? ((int)fldLookup.RelationshipDeleteBehavior) : 0);
			bEnforceRI = (int)val != 0;
			bCascadeDeleteChecked = (int)val == 1;
			bRestrictDeleteChecked = (int)val == 2 || !bEnforceRI;
			bIsRelationship = fldLookup == null || fldLookup.IsRelationship;
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "EnforceRI", (SPRequestParameterSource)1);
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "ChooseRelationshipDeleteBehavior", (SPRequestParameterSource)1);
		bEnforceRI = !string.IsNullOrEmpty(value) && SPUtility.StsCompareStrings(value, "on");
		bCascadeDeleteChecked = !string.IsNullOrEmpty(value2) && SPUtility.StsCompareStrings(value2, "Cascade");
		bRestrictDeleteChecked = !string.IsNullOrEmpty(value2) && SPUtility.StsCompareStrings(value2, "Restrict");
		if (!bEnforceRI)
		{
			bRestrictDeleteChecked = true;
		}
		string value3 = SPRequestParameterUtility.GetValue<string>(base.Request, "IsRelationship", (SPRequestParameterSource)1);
		bIsRelationship = !string.IsNullOrEmpty(value3) && SPUtility.StsCompareStrings(value3, "on");
	}
}
