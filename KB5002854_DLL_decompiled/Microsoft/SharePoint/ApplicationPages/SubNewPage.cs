using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SubNewPage : SubNewEditBasePage
{
	protected EncodedLiteral LabelPageTitle;

	protected Label LabelErrorMessage;

	protected PlaceHolder PanelSendTo1;

	protected ClientPeoplePicker clientPeoplePicker;

	protected PeopleEditor userPicker;

	protected RadioButton rdo_EmailDC;

	protected EncodedLiteral elEmailAddr;

	protected RadioButton rdo_SmsDC;

	protected InputFormTextBox tbMobileAddr;

	protected CheckBox cbSendUrlInSms;

	protected RadioButtonList RadioBtnEventType;

	protected RadioButtonList RadioBtnAlertFreq;

	protected Button BtnCreateAlerttop;

	protected Button BtnCreateAlert;

	protected TextBox TextTitle;

	protected PlaceHolder PanelTitle;

	protected PlaceHolder PanelFilters;

	protected PlaceHolder PanelFrequency;

	protected PlaceHolder PanelFrequencyTime;

	protected PlaceHolder PanelListViewFilters;

	protected RadioButtonList RadioBtnAlertFilter;

	protected PlaceHolder PanelEventTypes;

	protected DropDownList DdlView;

	protected override string PageName => "SubNew.aspx";

	protected override bool AllowEventTypeHiding => true;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList val = null;
		if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "List"))
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2);
			if (!guid.HasValue)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			val = contextWeb.Lists[guid.Value];
			if (val.ReadSecurity == 2)
			{
				throw new SPException(SPResource.GetString("AlertsNoReadown", new object[0]));
			}
			if (val.HasExternalDataSource && !((Control)(object)this).Page.IsPostBack)
			{
				if (!SPExternalListSubscription.IsExternalEventsEnabled(val))
				{
					ULS.SendTraceTag(1069977u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "Alerts are not enabled for the external list={0} because of one of the following reasons. 1. External Content Type for this list does not have necessary stereotypes needed to support alerts. 2. Feature 'externalsubscriptions' is not enabled on the web. ", new object[1] { val.ID }));
					SPFeatureDefinition val2 = SPFarm.Local.FeatureDefinitions[ExternalSubscriptionStoreConstants.FeatureId];
					string text = (((SPPersistedObject)(object)val2 != (SPPersistedObject)null) ? val2.GetTitle(CultureInfo.CurrentUICulture) : ExternalSubscriptionStoreConstants.FeatureId.ToString());
					SPUtility.TransferToErrorPage(SPResource.GetString("ExternalListAlertsNotEnabled", new object[1] { text }));
				}
				SPEventType[] subscribedEventTypes = SPExternalListAlertUpdateHandler.GetSubscribedEventTypes(val);
				if (subscribedEventTypes.Contains((SPEventType)1) && subscribedEventTypes.Contains((SPEventType)2) && subscribedEventTypes.Contains((SPEventType)4))
				{
					SPUtility.TransferToErrorPage(SPResource.GetString("ExternalListAlertsAllTypesSubscribed", new object[0]));
				}
			}
		}
		if (!((Control)(object)this).Page.IsPostBack || ((Control)(object)this).ViewState["ATName"] == null)
		{
			InitForm(fSubNew: true, LabelPageTitle, PanelSendTo1, rdo_EmailDC, elEmailAddr, rdo_SmsDC, (TextBox)(object)tbMobileAddr, cbSendUrlInSms, RadioBtnEventType, RadioBtnAlertFreq, RadioBtnAlertFilter, PanelEventTypes, PanelFilters, PanelFrequency, PanelFrequencyTime, PanelListViewFilters, TextTitle, DdlView);
			if (string.IsNullOrEmpty(((Literal)(object)elEmailAddr).Text) && !rdo_SmsDC.Visible)
			{
				((Literal)(object)elEmailAddr).Text = SPResource.GetString(CultureInfo.CurrentCulture, "SearchAlertRequiresEmailAddress", new object[0]);
				BtnCreateAlerttop.Enabled = false;
				BtnCreateAlert.Enabled = false;
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (((Control)(object)clientPeoplePicker).Visible)
				{
					if (!((Control)(object)this).Page.IsPostBack)
					{
						PickerEntity currentUserEntity = GetCurrentUserEntity(contextWeb);
						List<PickerEntity> list = new List<PickerEntity>();
						list.Add(currentUserEntity);
						clientPeoplePicker.AddEntities(list);
					}
					else
					{
						clientPeoplePicker.InitialUserAccounts = ((SPPrincipal)contextWeb.CurrentUser).LoginName;
					}
				}
			}
			else if (((Control)(object)userPicker).Visible)
			{
				if (!((Control)(object)this).Page.IsPostBack)
				{
					PickerEntity currentUserEntity2 = GetCurrentUserEntity(contextWeb);
					ArrayList arrayList = new ArrayList();
					arrayList.Add(currentUserEntity2);
					userPicker.ValidateResolvedEntity = false;
					((EntityEditor)userPicker).UpdateEntities(arrayList);
				}
				else
				{
					userPicker.CommaSeparatedAccounts = ((SPPrincipal)contextWeb.CurrentUser).LoginName;
				}
			}
		}
		else
		{
			string strAlertTemplateName = string.Empty;
			ProcessQueryString(out var _, out var _, out var _, out var _, out var _, out strAlertTemplateName, out var _);
		}
	}

	private static PickerEntity GetCurrentUserEntity(SPWeb web)
	{
		SPPrincipalInfo val = SPPrincipalInfo.CreateFromAccountName((MatchType)1, (SPPrincipalType)1, ((SPPrincipal)web.CurrentUser).LoginName, (SPPrincipal)(object)web.CurrentUser);
		PickerEntity val2 = PeopleEditor.ConvertPrincipalInfoToPickerEntity(val);
		val2.IsResolved = true;
		return val2;
	}

	private SPUser[] ProcessUsers(SPWeb web)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		SPUser[] array;
		if (!(SPUtility.IsCompatibilityLevel15Up ? ((Control)(object)clientPeoplePicker).Visible : ((Control)(object)userPicker).Visible))
		{
			array = (SPUser[])(object)new SPUser[1] { web.CurrentUser };
		}
		else
		{
			int num = (SPUtility.IsCompatibilityLevel15Up ? clientPeoplePicker.ResolvedEntities.Count : ((EntityEditor)userPicker).ResolvedEntities.Count);
			ArrayList arrayList = new ArrayList();
			array = (SPUser[])(object)new SPUser[num];
			for (int i = 0; i < num; i++)
			{
				PickerEntity val = (SPUtility.IsCompatibilityLevel15Up ? ((PickerEntity)clientPeoplePicker.ResolvedEntities[i]) : ((PickerEntity)((EntityEditor)userPicker).ResolvedEntities[i]));
				if (web.SiteUsers.GetByLoginNoThrow(val.Key) == null)
				{
					arrayList.Add(val);
				}
			}
			if (arrayList.Count > 0)
			{
				SPUserInfo[] array2 = (SPUserInfo[])(object)new SPUserInfo[arrayList.Count];
				for (int j = 0; j < arrayList.Count; j++)
				{
					PickerEntity val = (PickerEntity)arrayList[j];
					SPUserInfo val2 = new SPUserInfo
					{
						LoginName = val.Key,
						Email = (string)val.EntityData[PeopleInfo.Email],
						Name = val.DisplayText,
						Notes = string.Empty
					};
					array2[j] = val2;
				}
				web.SiteUsers.AddCollection(array2);
			}
			for (int k = 0; k < num; k++)
			{
				PickerEntity val = (SPUtility.IsCompatibilityLevel15Up ? ((PickerEntity)clientPeoplePicker.ResolvedEntities[k]) : ((PickerEntity)((EntityEditor)userPicker).ResolvedEntities[k]));
				array[k] = web.SiteUsers[val.Key];
			}
		}
		return array;
	}

	protected void BtnCreateAlert_Click(object sender, EventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected I4, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string strAlertTemplateName = string.Empty;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		ProcessQueryString(out var _, out var strMatchId, out var _, out var _, out var bListItem, out strAlertTemplateName, out var _);
		contextWeb.Request.SetVar(contextWeb.Url, "alertsqmhandled", "TRUE");
		string empty = string.Empty;
		SPUser[] array = ProcessUsers(contextWeb);
		SPAlertDeliveryChannels deliveryChannels = (SPAlertDeliveryChannels)1;
		if (SPUtility.IsCompatibilityLevel15Up ? clientPeoplePicker.IsValid : ((EntityEditor)userPicker).IsValid)
		{
			if (rdo_EmailDC.Checked)
			{
				deliveryChannels = (SPAlertDeliveryChannels)1;
			}
			if (rdo_SmsDC.Checked)
			{
				SetMobile(contextWeb, contextWeb.CurrentUser, ((TextBox)(object)tbMobileAddr).Text.Trim());
				deliveryChannels = (SPAlertDeliveryChannels)2;
			}
			SPUser[] array2 = array;
			foreach (SPUser val in array2)
			{
				if (rdo_EmailDC.Checked && string.IsNullOrEmpty(val.Email))
				{
					list.Add(((SPPrincipal)val).Name);
				}
				if (rdo_SmsDC.Checked)
				{
					empty = GetMobile(contextWeb, val);
					if (string.IsNullOrEmpty(empty))
					{
						list2.Add(((SPPrincipal)val).Name);
					}
				}
				int num = ((RadioBtnEventType.SelectedItem == null) ? (-1) : int.Parse(RadioBtnEventType.SelectedItem.Value, CultureInfo.InvariantCulture));
				SPEventType[] splittedEventTypes = GetSplittedEventTypes((SPEventType)num);
				SPAlertCollection alerts = val.Alerts;
				SPEventType[] array3 = splittedEventTypes;
				foreach (SPEventType val2 in array3)
				{
					foreach (ListItem item in RadioBtnEventType.Items)
					{
						if (((int)val2).ToString(CultureInfo.InvariantCulture) == item.Value)
						{
							item.Selected = true;
						}
						else
						{
							item.Selected = false;
						}
					}
					SPAlert val3 = alerts.Add();
					if (m_List == null)
					{
						val3.AlertType = (SPAlertType)2;
						val3.MatchId = ((!string.IsNullOrEmpty(strMatchId)) ? new Guid(strMatchId) : Guid.Empty);
						val3.AlwaysNotify = SPUtility.StsCompareStrings(hdnAlwaysNotify.Value, "True");
					}
					else if (!bListItem)
					{
						val3.AlertType = (SPAlertType)0;
						val3.List = m_List;
					}
					else
					{
						val3.AlertType = (SPAlertType)1;
						val3.Item = m_Item;
					}
					string name = ((SPPersistedObject)GetAlertTemplate(val3, strAlertTemplateName, m_List, deliveryChannels)).Name;
					SetAlertProperties(val3, contextWeb, m_List, name, deliveryChannels, cbSendUrlInSms, RadioBtnEventType, RadioBtnAlertFreq, RadioBtnAlertFilter, TextTitle, DdlView);
					if (RadioBtnEventType.SelectedIndex != 0)
					{
						SQM.DpIncrementOne((SQMDP)6449);
					}
					if (RadioBtnAlertFilter.SelectedIndex == 0)
					{
						continue;
					}
					if (RadioBtnAlertFilter.Items.Count - 1 == RadioBtnAlertFilter.SelectedIndex)
					{
						if (DdlView.SelectedItem != null)
						{
							SQM.DpIncrementOne((SQMDP)6448);
						}
					}
					else
					{
						SQM.DpIncrementOne((SQMDP)6447);
					}
				}
			}
			bool isMe = array.Length == 1 && ((SPMember)array[0]).ID == ((SPMember)contextWeb.CurrentUser).ID;
			HandleUsersWithoutContact(list, list2, isMe);
		}
		contextWeb.Request.SetVar(contextWeb.Url, "alertsqmhandled", (string)null);
	}

	private void HandleUsersWithoutContact(List<string> noEmailUsers, List<string> noMobileUsers, bool isMe)
	{
		if (noEmailUsers.Count != 0 || noMobileUsers.Count != 0)
		{
			ReportMissingAddresses(noEmailUsers, noMobileUsers, isMe);
			return;
		}
		string text = ((m_List != null) ? m_List.DefaultViewUrl : null);
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((LayoutsPageBase)this).SendResponseForPopUI();
		}
		else
		{
			SPUtility.Redirect(text, (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
	}

	private SPEventType[] GetSplittedEventTypes(SPEventType compositeEventType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected I4, but got Unknown
		SPEventType[] array = (SPEventType[])(object)new SPEventType[1] { (SPEventType)(int)compositeEventType };
		if (m_List != null && m_List.HasExternalDataSource)
		{
			array = SplitEventTypes(array[0]);
		}
		return array;
	}

	private SPEventType[] SplitEventTypes(SPEventType compositeEventType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<SPEventType> list = new List<SPEventType>();
		if ((int)compositeEventType == -1)
		{
			list.Add((SPEventType)1);
			list.Add((SPEventType)2);
			list.Add((SPEventType)4);
		}
		else
		{
			list.Add(compositeEventType);
		}
		return list.ToArray();
	}
}
