using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ManageDelegationsPage : PJWebPage, IPostBackEventHandler
{
	internal class ManageDelegationsFilterProperties : IPropertyGroup
	{
		[PWAProperty(PersistenceType.Always)]
		public bool UseDate { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public bool UseResource { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public bool UseWeek { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public bool UseSelfDelegates { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public bool UseNamedDelegate { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public bool UseActingFor { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public bool UseDateRange { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string StartDate { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string EndDate { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public Guid DelegateUid { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public Guid ActingForUid { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string DelegateName { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public string ActingForName { get; set; }

		[PWAProperty(PersistenceType.Always)]
		public bool FilterVisible { get; set; }

		public ManageDelegationsFilterProperties()
		{
			UseDate = (UseWeek = true);
			UseDateRange = (UseResource = (UseSelfDelegates = (UseNamedDelegate = (UseActingFor = false))));
			StartDate = string.Empty;
			EndDate = string.Empty;
			DelegateUid = (ActingForUid = Guid.Empty);
			DelegateName = (ActingForName = string.Empty);
			FilterVisible = false;
		}
	}

	private const string GRIDKEY = "GRIDKEY";

	protected const string PersistenceKey = "MANAGE_DELEGATIONS_KEY";

	protected PageProperty PageProp;

	protected XmlGrid idGrid;

	protected CheckBox idChkDate;

	protected CheckBox idChkRes;

	protected RadioButton idRbWeek;

	protected RadioButton idRbDateRange;

	protected RadioButton idRbSelf;

	protected RadioButton idRbDelegate;

	protected RadioButton idRbActingFor;

	protected TextBox idFrom;

	protected TextBox idTo;

	protected TextBox idDelegateUid;

	protected TextBox idActingForUid;

	protected TextBox idDelegateName;

	protected TextBox idActingForName;

	protected TabStrip idFilterOptions;

	protected TabStripPanel idViewFilterOptions;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idDelegationId;

	protected PWAButton btnApply;

	protected Literal idDelegationInfo;

	protected CustomValidator FilterDatesValidator;

	protected RequiredFieldValidator DelegateRequiredValidator;

	protected RequiredFieldValidator ActingForRequiredValidator;

	protected bool _isManagement;

	protected bool _isResourceManager;

	protected Guid _delegationUid;

	protected Guid _delegateUid;

	protected string _delegateName;

	private UserDelegationDataSet ds;

	private TextConverter textConv;

	private ManageDelegationsFilterProperties filterProperties;

	private PropertyManager filterPropertyManager;

	protected string SerializedFilterPropertyManager => Serializer.Shared.SerializeToJson((object)filterPropertyManager);

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ManageDelegations;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	private void InitPropertyManager()
	{
		DataSet persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties("MANAGE_DELEGATIONS_KEY");
		filterProperties = new ManageDelegationsFilterProperties();
		filterPropertyManager = new PropertyManager();
		filterPropertyManager.Init(null, filterProperties, persistedValues, "MANAGE_DELEGATIONS_KEY");
	}

	public ManageDelegationsPage()
	{
		textConv = new TextConverter(base.PjContext);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MANAGEDELEGATIONS");
		ProcessParameters();
		InitControls();
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon();
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack)
		{
			try
			{
				if (idOperation.Value == "DeleteDelegation")
				{
					DeleteDelegation();
					idOperation.Value = string.Empty;
					if (string.IsNullOrEmpty(idError.Value))
					{
						base.PjContext.RedirectPWAPage("UserDelegation/ManageDelegations.aspx?mgm=true");
					}
				}
			}
			catch (SoapException err)
			{
				HandleErrors(err);
			}
		}
		LoadData();
		InitGrid();
		LogUserEngagement("ManageDelegations");
	}

	private void InitRibbon()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if (_isManagement)
		{
			InitRibbon(RibbonTab.Ribbon_Tabs_SetupDelegate_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_SetupDelegate_Home }, null);
		}
		else
		{
			InitRibbon(RibbonTab.Ribbon_Tabs_BecomeDelegate_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_BecomeDelegate_Home }, null);
			List<IRibbonCommand> list = new List<IRibbonCommand>();
			list.Add((IRibbonCommand)new SPRibbonPostBackCommand("BecomeDelegate", (IPostBackEventHandler)this));
			list.Add((IRibbonCommand)new SPRibbonPostBackCommand("StopBeingDelegate", (IPostBackEventHandler)this));
			SPRibbonScriptManager val = new SPRibbonScriptManager();
			val.RegisterHandleCommandFunction((Control)(object)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		}
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.teammembers.js"), false, false);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		SPRibbonPostBackEvent val = SPRibbonPostBackCommand.DeserializePostBackEvent(eventArgument);
		if (val.Id == "BecomeDelegate")
		{
			StartDelegation();
		}
		if (val.Id == "StopBeingDelegate")
		{
			StopDelegation();
		}
	}

	public override bool CheckPagePermission()
	{
		try
		{
			_isManagement = false;
			_isManagement = Convert.ToBoolean(GetQS("mgm"), CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			return false;
		}
		if (_isManagement)
		{
			if (!base.PjContext.IsDelegate)
			{
				return base.PjContext.Security.AccessCheckGlobalAnyOf(new Guid[2]
				{
					PSSecurityGlobalPermission.ManageMyDelegations,
					PSSecurityGlobalPermission.ManageMyResourceDelegations
				});
			}
			return false;
		}
		return true;
	}

	private void HandleErrors(SoapException err)
	{
		PSClientError errors = new PSClientError(err);
		HandleErrors(errors);
	}

	private void HandleErrors(PSClientError errors)
	{
		if (errors.HasErrors)
		{
			PSErrorInfo[] allErrors = errors.GetAllErrors();
			for (int i = 0; i < allErrors.Length; i++)
			{
				HtmlInputHidden htmlInputHidden = idError;
				htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
			}
		}
	}

	private void ProcessParameters()
	{
		try
		{
			_isResourceManager = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageMyResourceDelegations];
		}
		catch (FormatException)
		{
			idError.Value += 20010;
		}
		if (base.PjContext.IsDelegate && !_isManagement)
		{
			_delegateName = SPHttpUtility.HtmlEncode(base.PjContext.DelegateName);
			_delegateUid = base.PjContext.DelegateGuid;
		}
	}

	private void InitControls()
	{
		if (_isManagement && _isResourceManager)
		{
			InitPropertyManager();
			SetFilterProperties();
		}
		idFilterOptions.Visible = _isManagement && _isResourceManager;
		idDelegationInfo.Visible = !_isManagement;
		idDelegationInfo.Text = (base.PjContext.IsDelegate ? string.Format(Thread.CurrentThread.CurrentCulture, PJUtility.GetLocalizedString("BECOME_DELEGATE_PAGE_DELEGATE_INFO"), new object[1] { _delegateName }) : PJUtility.GetLocalizedString("BECOME_DELEGATE_PAGE_DELEGATE_INFO_NONE"));
		PageProp.Title = (_isManagement ? PJUtility.GetLocalizedString("SETUP_DELEGATE_PAGE_TITLE") : PJUtility.GetLocalizedString("BECOME_DELEGATE_PAGE_TITLE"));
		PageProp.Description = (_isManagement ? PJUtility.GetLocalizedString("SETUP_DELEGATE_PAGE_DESCRIPTION") : PJUtility.GetLocalizedString("BECOME_DELEGATE_PAGE_DESCRIPTION"));
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idOperation);
		AddClientIDReference(idChkDate);
		AddClientIDReference(idChkRes);
		AddClientIDReference(idRbWeek);
		AddClientIDReference(idRbDateRange);
		AddClientIDReference(idRbSelf);
		AddClientIDReference(idRbDelegate);
		AddClientIDReference(idRbActingFor);
		AddClientIDReference(idFrom);
		AddClientIDReference(idTo);
		AddClientIDReference(idDelegateUid);
		AddClientIDReference(idActingForUid);
		AddClientIDReference(idDelegationId);
		AddClientIDReference(idGrid);
		AddClientIDReference(FilterDatesValidator);
		AddClientIDReference(DelegateRequiredValidator);
		AddClientIDReference(ActingForRequiredValidator);
		AddClientIDReference(btnApply);
		AddClientIDReference(idDelegateName);
		AddClientIDReference(idActingForName);
	}

	private void InitGrid()
	{
		if (ds == null)
		{
			idGrid.Visible = false;
			return;
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrid.GridStructure = GetGridStruct();
			idGrid.HeaderStyle.Height = new Unit(22);
			idGrid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		idGrid.ItemCreated += Grid_ItemCreated;
		idGrid.DataSource = new XmlGridBinding(ds.ResourceDelegations, idGrid.GridStructure);
		idGrid.AllowSorting = true;
		idGrid.PageSize = 20;
		idGrid.DataBind();
	}

	private void DeleteDelegation()
	{
		_delegationUid = new Guid(idDelegationId.Value);
		base.PjContext.PSI.ResourceWebService.DeleteDelegations(new Guid[1] { _delegationUid });
	}

	private void StartDelegation()
	{
		_delegationUid = new Guid(idDelegationId.Value);
		bool reloadPage = false;
		base.PjContext.TryPSITag(1622466u, ((object)this).GetType().Name, delegate(PSI psi)
		{
			psi.PWAWebService.UserDelegationActivateDelegation(_delegationUid);
			reloadPage = true;
		}, delegate(PSI psi, PSClientError err)
		{
			HandleErrors(err);
		}, () => false);
		if (reloadPage)
		{
			base.PjContext.RedirectPWAPage("UserDelegation/ManageDelegations.aspx?mgm=false");
		}
	}

	private void StopDelegation()
	{
		bool reloadPage = false;
		base.PjContext.TryPSITag(1622467u, ((object)this).GetType().Name, delegate(PSI psi)
		{
			psi.PWAWebService.UserDelegationDeactivateDelegation(base.PjContext.ContextInfo.UserGuid);
			reloadPage = true;
		}, delegate(PSI psi, PSClientError err)
		{
			HandleErrors(err);
		}, () => false);
		if (reloadPage)
		{
			_delegateUid = Guid.Empty;
			_delegateName = string.Empty;
			base.PjContext.RedirectPWAPage("UserDelegation/ManageDelegations.aspx?mgm=false");
		}
	}

	private void LoadData()
	{
		DateTime utcToday = DateTime.UtcNow.Date;
		DateTime localToday = PJUtility.GetTodaysLocalDate();
		base.PjContext.TryPSITag(1622468u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (!_isManagement)
			{
				ds = psi.ResourceWebService.ReadDelegations(UserDelegationConsts.DelegationFilter.ForUser, base.PjContext.UserGuid);
				for (int num = ds.ResourceDelegations.Count - 1; num >= 0; num--)
				{
					UserDelegationDataSet.ResourceDelegationsRow resourceDelegationsRow = ds.ResourceDelegations[num];
					if (resourceDelegationsRow.DELEGATION_FINISH.Date < utcToday || resourceDelegationsRow.DELEGATION_START.Date > utcToday)
					{
						ds.ResourceDelegations.RemoveResourceDelegationsRow(resourceDelegationsRow);
					}
				}
				ConvertDelegationDatesToLocalTime(ds);
			}
			else
			{
				if (filterProperties != null && filterProperties.UseResource)
				{
					if (filterProperties.UseSelfDelegates)
					{
						ds = psi.ResourceWebService.ReadDelegations(UserDelegationConsts.DelegationFilter.ActingAsUser, base.PjContext.UserGuid);
					}
					if (filterProperties.UseNamedDelegate)
					{
						try
						{
							filterProperties.DelegateUid = new Guid(idDelegateUid.Text);
						}
						catch (FormatException)
						{
						}
						if (filterProperties.DelegateUid.Equals(Guid.Empty))
						{
							filterProperties.DelegateUid = GetResourceUidForName(PJUtility.RemoveUnsafeControlCharacters(idDelegateName.Text.Trim()));
						}
						if (!filterProperties.DelegateUid.Equals(Guid.Empty))
						{
							ds = psi.ResourceWebService.ReadDelegations(UserDelegationConsts.DelegationFilter.ForUser, filterProperties.DelegateUid);
						}
						else
						{
							ds = new UserDelegationDataSet();
						}
					}
					if (filterProperties.UseActingFor)
					{
						try
						{
							filterProperties.ActingForUid = new Guid(idActingForUid.Text);
						}
						catch (FormatException)
						{
						}
						if (filterProperties.ActingForUid.Equals(Guid.Empty))
						{
							filterProperties.ActingForUid = GetResourceUidForName(PJUtility.RemoveUnsafeControlCharacters(idActingForName.Text.Trim()));
						}
						if (!filterProperties.ActingForUid.Equals(Guid.Empty))
						{
							ds = psi.ResourceWebService.ReadDelegations(UserDelegationConsts.DelegationFilter.ActingAsUser, filterProperties.ActingForUid);
						}
						else
						{
							ds = new UserDelegationDataSet();
						}
					}
				}
				else
				{
					ds = psi.ResourceWebService.ReadDelegations(UserDelegationConsts.DelegationFilter.All, Guid.Empty);
				}
				if (filterProperties != null && filterProperties.UseDate && ds != null)
				{
					DateTime result;
					DateTime result2;
					if (filterProperties.UseWeek)
					{
						result = PJUtility.GetFirstDayOfWeekForDate(localToday);
						result2 = result.AddDays(6.0);
					}
					else
					{
						if (textConv.Date.TryParseReturnStatus(filterProperties.StartDate, MissingTimeAction.None, out result) != TextConversionStatus.Success)
						{
							result = PJUtility.ProjectMinDate;
						}
						if (textConv.Date.TryParseReturnStatus(filterProperties.EndDate, MissingTimeAction.None, out result2) != TextConversionStatus.Success)
						{
							result2 = PJUtility.ProjectMaxDate;
						}
					}
					result = PJUtility.ConvertLocalToUtc(result);
					result2 = PJUtility.ConvertLocalToUtc(result2);
					for (int num2 = ds.ResourceDelegations.Count - 1; num2 >= 0; num2--)
					{
						UserDelegationDataSet.ResourceDelegationsRow resourceDelegationsRow2 = ds.ResourceDelegations[num2];
						if (resourceDelegationsRow2.DELEGATION_FINISH.Date < result.Date || resourceDelegationsRow2.DELEGATION_START.Date > result2.Date)
						{
							ds.ResourceDelegations.RemoveResourceDelegationsRow(resourceDelegationsRow2);
						}
					}
				}
				if (ds != null)
				{
					ConvertDelegationDatesToLocalTime(ds);
				}
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			bool flag = false;
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					if (allErrors[i].ErrId == PSErrorID.GeneralSecurityAccessDenied)
					{
						flag = true;
					}
				}
			}
			if (!flag || !base.PjContext.IsDelegate || _isManagement)
			{
				HandleErrors(errors);
			}
		}, () => false);
	}

	private Guid GetResourceUidForName(string resName)
	{
		using (DataSet dataSet = base.PjContext.PSI.PWAWebService.ResourceUserNamesToGuids(new string[1] { resName }))
		{
			if (dataSet != null && dataSet.Tables[0] != null && dataSet.Tables[0].Rows.Count > 0)
			{
				return new Guid(dataSet.Tables[0].Rows[0]["RES_UID"].ToString());
			}
		}
		return Guid.Empty;
	}

	private void ConvertDelegationDatesToLocalTime(UserDelegationDataSet ds)
	{
		_ = PJUtility.CurrentTimeZoneOffset;
		foreach (UserDelegationDataSet.ResourceDelegationsRow resourceDelegation in ds.ResourceDelegations)
		{
			resourceDelegation.DELEGATION_START = PJUtility.ConvertUtcToLocal(resourceDelegation.DELEGATION_START);
			resourceDelegation.DELEGATION_FINISH = PJUtility.ConvertUtcToLocal(resourceDelegation.DELEGATION_FINISH);
		}
	}

	private void Grid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			e.Item.Attributes.Add("resUid", ((Guid)xmlGridRow[ds.ResourceDelegations.RES_UIDColumn.ColumnName]/*cast due to .constrained prefix*/).ToString());
			e.Item.Attributes.Add("delegateUid", ((Guid)xmlGridRow[ds.ResourceDelegations.DELEGATE_UIDColumn.ColumnName]/*cast due to .constrained prefix*/).ToString());
		}
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn(ds.ResourceDelegations.DELEGATE_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("SETUP_DELEGATE_GRID_HEADER_1"), ds.ResourceDelegations.DELEGATE_NAMEColumn.ColumnName, editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn(ds.ResourceDelegations.RES_NAMEColumn.ColumnName, PJUtility.GetLocalizedString("SETUP_DELEGATE_GRID_HEADER_2"), ds.ResourceDelegations.RES_NAMEColumn.ColumnName, editable: false, base.PjContext);
		XmlGridDateColumn value2 = new XmlGridDateColumn(ds.ResourceDelegations.DELEGATION_STARTColumn.ColumnName, PJUtility.GetLocalizedString("SETUP_DELEGATE_GRID_HEADER_3"), ds.ResourceDelegations.DELEGATION_STARTColumn.ColumnName, editable: false, DateFormatType.ShortDateTime, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn(ds.ResourceDelegations.DELEGATION_FINISHColumn.ColumnName, PJUtility.GetLocalizedString("SETUP_DELEGATE_GRID_HEADER_4"), ds.ResourceDelegations.DELEGATION_FINISHColumn.ColumnName, editable: false, DateFormatType.ShortDateTime, base.PjContext);
		xmlGridStructure.KeyColumn = ds.ResourceDelegations.DELEGATION_UIDColumn.ColumnName;
		if (_isManagement)
		{
			xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		}
		if ((_isManagement && _isResourceManager) || !_isManagement)
		{
			xmlGridStructure.Columns.Add(value);
		}
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		if (_isManagement)
		{
			xmlGridLinkColumn.Url = "javascript:EditDelegation()";
		}
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AddSortColumn(ds.ResourceDelegations.DELEGATE_NAMEColumn.ColumnName, ListSortDirection.Ascending);
		xmlGridStructure.AddSortColumn(ds.ResourceDelegations.DELEGATION_STARTColumn.ColumnName, ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	protected void ApplyButton_ServerClick(object sender, CommandEventArgs e)
	{
		idFilterOptions.TabStripExpandedStaus = TabStrip.ExpandedStatus.Expanded;
		idViewFilterOptions.TabExpandedStatus = TabStrip.ExpandedStatus.Expanded;
		if (!idChkDate.Checked)
		{
			idRbWeek.Checked = true;
		}
		if (!idChkRes.Checked)
		{
			idRbSelf.Checked = true;
		}
	}

	protected bool IsDelegate()
	{
		return base.PjContext.IsDelegate;
	}

	protected void ValidateFilterDates(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		DateTime result;
		if (!string.IsNullOrEmpty(idFrom.Text))
		{
			if (textConv.Date.TryParseReturnStatus(idFrom.Text, MissingTimeAction.None, out result) != TextConversionStatus.Success)
			{
				FilterDatesValidator.ErrorMessage = PJUtility.GetLocalizedString("MODIFY_DELEGATE_ERROR_DELEGATE_FROM");
				args.IsValid = false;
				return;
			}
		}
		else
		{
			result = PJUtility.ProjectMinDate;
		}
		DateTime result2;
		if (!string.IsNullOrEmpty(idTo.Text))
		{
			if (textConv.Date.TryParseReturnStatus(idTo.Text, MissingTimeAction.None, out result2) != TextConversionStatus.Success)
			{
				FilterDatesValidator.ErrorMessage = PJUtility.GetLocalizedString("MODIFY_DELEGATE_ERROR_DELEGATE_TO");
				args.IsValid = false;
				return;
			}
		}
		else
		{
			result2 = PJUtility.ProjectMaxDate;
		}
		if (result > result2)
		{
			FilterDatesValidator.ErrorMessage = PJUtility.GetLocalizedString("MODIFY_DELEGATE_ERROR_DELEGATE_FROMTO");
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	protected void StartBtn_Click(object sender, CommandEventArgs e)
	{
		if (e != null && e.CommandName == "Start")
		{
			StartDelegation();
		}
	}

	protected void StopBtn_Click(object sender, CommandEventArgs e)
	{
		if (e != null && e.CommandName == "Stop")
		{
			StopDelegation();
		}
	}

	private void SetFilterProperties()
	{
		idChkDate.Checked = filterProperties.UseDate;
		idChkRes.Checked = filterProperties.UseResource;
		idRbWeek.Checked = filterProperties.UseWeek;
		idRbDateRange.Checked = filterProperties.UseDateRange;
		idRbSelf.Checked = filterProperties.UseSelfDelegates;
		idRbDelegate.Checked = filterProperties.UseNamedDelegate;
		idRbActingFor.Checked = filterProperties.UseActingFor;
		if (filterProperties.UseDateRange && filterProperties.UseDate)
		{
			if (!string.IsNullOrEmpty(filterProperties.StartDate) && textConv.Date.TryParse(filterProperties.StartDate, MissingTimeAction.None, out var result) && result >= PJUtility.ProjectMinDate && result <= PJUtility.ProjectMaxDate)
			{
				idFrom.Text = filterProperties.StartDate;
			}
			if (!string.IsNullOrEmpty(filterProperties.EndDate) && textConv.Date.TryParse(filterProperties.EndDate, MissingTimeAction.None, out result) && result >= PJUtility.ProjectMinDate && result <= PJUtility.ProjectMaxDate)
			{
				idTo.Text = filterProperties.EndDate;
			}
		}
		idDelegateUid.Text = filterProperties.DelegateUid.ToString();
		idActingForUid.Text = filterProperties.ActingForUid.ToString();
		idDelegateName.Text = filterProperties.DelegateName;
		idActingForName.Text = filterProperties.ActingForName;
	}
}
