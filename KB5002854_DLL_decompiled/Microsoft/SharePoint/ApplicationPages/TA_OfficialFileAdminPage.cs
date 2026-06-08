using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_OfficialFileAdminPage : TenantAdminPageBase, ICallbackEventHandler
{
	private const string attrUrl = "url";

	private const string attrShowOnMenu = "show";

	private const string attrExplanation = "explanation";

	private const string attrAction = "action";

	private const int OFADMINMAXADDRESSLENGTH = 2048;

	private static readonly Guid DestinationAllowsConnectionsMarkerFeature = new Guid("7AD5272A-2694-4349-953E-EA5EF290E97C");

	private static Guid GetConnectionsWithoutCache = new Guid("2B09D8A1-31EF-43E6-9A80-7396CC310A1A");

	protected CheckBox CheckBoxShowOnEcb;

	protected TextBox TxtOfficialFileAddress;

	protected TextBox TxtOfficialFileName;

	protected TextBox TxtOfficialFileHostExplanation;

	protected CustomValidator CusValOFServPath;

	protected RequiredFieldValidator ReqValOFServPath;

	protected RequiredFieldValidator ReqValOFName;

	protected Label UrlFormControl;

	protected Label UrlLabel;

	protected HtmlSelect LocationsListbox;

	protected HtmlSelect ActionsDropDown;

	protected Button LocationAddButton;

	protected Button LocationRemoveButton;

	protected Button BtnSubmit;

	protected ButtonSection BtnSection;

	private SPSiteSubscriptionPropertyCollection m_CurrentSiteSubscriptionProperties;

	private static string[] OfficialFileActionAsString = new string[3] { "Copy", "Move", "Link" };

	private bool isValidUrl;

	private bool isOutsideSubscription;

	private SPWebApplication CurrentWebApplication => ((UnsecuredLayoutsPageBase)this).Site.WebApplication;

	private SPSiteSubscription CurrentSiteSubscription => SPContext.Current.SiteSubscription;

	private SPSiteSubscriptionPropertyCollection CurrentSiteSubscriptionProperties
	{
		get
		{
			if (CurrentSiteSubscription == null)
			{
				return null;
			}
			if (m_CurrentSiteSubscriptionProperties == null)
			{
				SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
				if (localOrThrow != null)
				{
					m_CurrentSiteSubscriptionProperties = localOrThrow.GetProperties(CurrentSiteSubscription);
				}
			}
			return m_CurrentSiteSubscriptionProperties;
		}
	}

	private Collection<SPOfficialFileHost> Connections
	{
		get
		{
			if (((Control)(object)this).ViewState["Connections"] == null)
			{
				SPSiteSubscriptionSettings val = (ShouldGetConnectionsWithoutCache() ? SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current, false) : SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current));
				string subscriptionConnectionsString = SubscriptionSendToConnectionsCache.GetSubscriptionConnectionsString(val);
				((Control)(object)this).ViewState["Connections"] = OfficialFile.DeserializeConnections(subscriptionConnectionsString);
			}
			return (Collection<SPOfficialFileHost>)((Control)(object)this).ViewState["Connections"];
		}
	}

	private static bool ShouldGetConnectionsWithoutCache()
	{
		return !SPKillSwitch.IsActivated(GetConnectionsWithoutCache, "6/02/2017", "GetConnectionsWithoutCache");
	}

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)1102), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)41), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)124), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent((object)val, (SPLogLevel)4, "OnLoad", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stspost\\OfficialFileAdmin.aspx.cs", 97);
		base.OnLoad(e);
		LocationAddButton.Attributes.Add("onclick", "return onClickAdd();");
		LocationRemoveButton.Attributes.Add("onclick", "return onClickRemove();");
		BtnSubmit.Attributes.Add("onclick", "return onClickOK();");
		UrlFormControl.Text = string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.NoEncode(SPResource.GetString("officialfileadmin_webaddrtestlinklabel", new object[0])), new object[1] { "javascript:VerifyUrl();" });
		if (UrlLabel != null)
		{
			UrlLabel.Text = SPHttpUtility.NoEncode(SPResource.GetString("officialfileadmin_webaddrlabel", new object[0]));
		}
		((Control)(object)BtnSection).Visible = false;
		CheckBoxShowOnEcb.Attributes.Add("onclick", "toggleDisableOfControls()");
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "url", "DisplayUrlStatus", "''", "DisplayUrlStatusErr", useAsync: false);
		string text = "function VerifyUrl() { var url = document.getElementById(\"" + TxtOfficialFileAddress.ClientID + "\" ).value;document.getElementById(\"" + UrlFormControl.ClientID + "\" ).disabled = true;" + callbackEventReference + "; return false;}";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "VerifyUrlID", text);
		if (!((Page)(object)this).IsPostBack)
		{
			InitActions();
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		ResetControlsValue();
	}

	public override void Validate()
	{
		((Page)(object)this).Validate();
	}

	private void ResetControlsValue()
	{
		TxtOfficialFileAddress.Text = string.Empty;
		TxtOfficialFileName.Text = string.Empty;
		TxtOfficialFileHostExplanation.Text = string.Empty;
		CheckBoxShowOnEcb.Checked = true;
		ActionsDropDown.SelectedIndex = 0;
		if (CurrentSiteSubscription == null)
		{
			LocationAddButton.Enabled = false;
			BtnSubmit.Enabled = false;
			return;
		}
		LocationsListbox.Items.Clear();
		ListItem item = new ListItem(SPResource.GetString("officialfileadmin_newconnection", new object[0]), "-1");
		InitializeLocation(ref item, null);
		LocationsListbox.Items.Add(item);
		LocationsListbox.SelectedIndex = 0;
		LocationRemoveButton.Enabled = false;
		for (int i = 0; i < Connections.Count; i++)
		{
			SPOfficialFileHost val = Connections[i];
			item = new ListItem(val.OfficialFileName, i.ToString(CultureInfo.InvariantCulture));
			InitializeLocation(ref item, val);
			LocationsListbox.Items.Add(item);
		}
	}

	private void InitializeLocation(ref ListItem item, SPOfficialFileHost host)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (item != null)
		{
			item.Attributes.Add("url", (host == null) ? string.Empty : host.OfficialFileUrl.AbsoluteUri);
			item.Attributes.Add("show", (host == null) ? "true" : (host.ShowOnSendToMenu ? "true" : "false"));
			item.Attributes.Add("explanation", (host == null) ? string.Empty : host.Explanation);
			item.Attributes.Add("action", (host == null) ? getActionIndex((SPOfficialFileAction)0) : getActionIndex(host.Action));
		}
	}

	private void InitActions()
	{
		ActionsDropDown.Items.Clear();
		ActionsDropDown.Items.Add(new ListItem(SPResource.GetString("officialfileadmincopyoption", new object[0]), OfficialFileActionAsString[0]));
		ActionsDropDown.Items.Add(new ListItem(SPResource.GetString("officialfileadminmoveoption", new object[0]), OfficialFileActionAsString[1]));
		ActionsDropDown.Items.Add(new ListItem(SPResource.GetString("officialfileadminlinkoption", new object[0]), OfficialFileActionAsString[2]));
		ActionsDropDown.EnableViewState = true;
	}

	private string getActionIndex(SPOfficialFileAction action)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		string value = OfficialFileActionAsString[action];
		return ActionsDropDown.Items.IndexOf(ActionsDropDown.Items.FindByValue(value)).ToString(CultureInfo.InvariantCulture);
	}

	protected void CusValOfficialFilePath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = IsUriValid();
	}

	private Uri StandardizeOfficialFileServerPath(string strOffFileServPath)
	{
		string text = strOffFileServPath.Trim();
		Uri result = null;
		text = SPOfficialFileHost.ConvertToServiceUrl(text);
		if (text.Length > 2048)
		{
			return null;
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out result))
		{
			ULS.SendTraceTag(1651669559u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Url validation failed for {0} during Record and document center connection configuration", new object[1] { strOffFileServPath });
			result = null;
		}
		return result;
	}

	private bool IsUriValid()
	{
		return IsUriValid(TxtOfficialFileAddress.Text);
	}

	private bool IsUriValid(string url)
	{
		bool result = false;
		try
		{
			Uri uri = StandardizeOfficialFileServerPath(url);
			if (uri != null)
			{
				result = true;
				TxtOfficialFileAddress.Text = uri.AbsoluteUri;
			}
		}
		catch
		{
		}
		return result;
	}

	private SPOfficialFileHost FindOfficialFileHost(string OfficialFileName)
	{
		if (Connections != null)
		{
			foreach (SPOfficialFileHost connection in Connections)
			{
				if (string.Compare(connection.OfficialFileName, OfficialFileName, ignoreCase: true) == 0)
				{
					return connection;
				}
			}
		}
		return null;
	}

	private void AddorUpdateConnection()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		SPOfficialFileHost val = null;
		string value = LocationsListbox.Value;
		bool flag = LocationsListbox.SelectedIndex >= 0 && value != "-1";
		string text = SPHttpUtility.HtmlDecode(SPHttpUtility.UrlPathDecode(TxtOfficialFileName.Text.Trim(), false));
		if (flag)
		{
			ListItem listItem = LocationsListbox.Items[LocationsListbox.SelectedIndex];
			if (!int.TryParse(value, out var result))
			{
				throw new Exception("Invalid return values");
			}
			val = OfficialFile.FindOfficialFileTarget(Connections, listItem.Text, result);
			if (val == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("OfficialFileAdminUpdateError", new object[0]), new object[1] { text }));
			}
		}
		else
		{
			if (FindOfficialFileHost(text) != null)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("OfficialFileAdminAddError", new object[0]), new object[1] { text }));
			}
			val = new SPOfficialFileHost(true);
		}
		Uri uri = StandardizeOfficialFileServerPath(TxtOfficialFileAddress.Text);
		if (uri == null)
		{
			throw new ArgumentException(SPResource.GetString("OfficialFileAdminMissingUrlError", new object[0]));
		}
		if (!IsValidUriToRouter(uri))
		{
			if (isOutsideSubscription)
			{
				throw new ArgumentException(SPResource.GetString("OfficialFileAdminInValidSiteSubscriptionUrl", new object[0]));
			}
			throw new ArgumentException(SPResource.GetString("OfficialFileAdminInValidUrl", new object[0]));
		}
		val.OfficialFileUrl = uri;
		val.OfficialFileName = text;
		val.ShowOnSendToMenu = CheckBoxShowOnEcb.Checked;
		val.Action = (SPOfficialFileAction)Enum.Parse(typeof(SPOfficialFileAction), ActionsDropDown.Value, ignoreCase: true);
		val.Explanation = (string.IsNullOrEmpty(TxtOfficialFileHostExplanation.Text) ? string.Empty : TxtOfficialFileHostExplanation.Text);
		if (!flag)
		{
			Connections.Add(val);
		}
		UpdateConnections();
		if (SPAuditLog.Enabled)
		{
			SharePointAuditRecord val2 = new SharePointAuditRecord();
			((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)66).ToString();
			List<ModifiedProperty> list = new List<ModifiedProperty>();
			ModifiedProperty val3 = new ModifiedProperty();
			val3.Name = "OfficialFileName";
			val3.OldValue = string.Empty;
			val3.NewValue = uri.AbsolutePath;
			list.Add(val3);
			((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)7).ToString();
			val2.ModifiedProperties = list;
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
		}
	}

	private void UpdateConnections()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		OfficialFile.UpdateConnections(CurrentSiteSubscriptionProperties, Connections);
		((SPSiteSubscriptionSettingsObject)CurrentSiteSubscriptionProperties).Update();
	}

	protected void BtnAdd_Click(object o, EventArgs e)
	{
		if (((Page)(object)this).IsValid)
		{
			AddorUpdateConnection();
		}
	}

	protected void BtnRemove_Click(object o, EventArgs e)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		ListItem listItem = LocationsListbox.Items[LocationsListbox.SelectedIndex];
		if (listItem.Value == "-1")
		{
			return;
		}
		if (!int.TryParse(listItem.Value, out var result))
		{
			throw new ArgumentException(SPResource.GetString("OfficialFileAdminRemoveError", new object[0]));
		}
		SPOfficialFileHost val = OfficialFile.FindOfficialFileTarget(Connections, listItem.Text, result);
		if (val != null)
		{
			if (SPAuditLog.Enabled)
			{
				SharePointAuditRecord val2 = new SharePointAuditRecord();
				((BaseAuditRecord)val2).Operation = ((object)(SharePointAuditOperation)67).ToString();
				List<ModifiedProperty> list = new List<ModifiedProperty>();
				ModifiedProperty val3 = new ModifiedProperty();
				val3.Name = "OfficialFileName";
				val3.OldValue = ((val.OfficialFileUrl != null) ? val.OfficialFileUrl.AbsolutePath : string.Empty);
				val3.NewValue = string.Empty;
				list.Add(val3);
				((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)7).ToString();
				val2.ModifiedProperties = list;
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
			}
			Connections.Remove(val);
			UpdateConnections();
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(TxtOfficialFileName.Text) && !string.IsNullOrEmpty(TxtOfficialFileAddress.Text) && IsUriValid())
		{
			AddorUpdateConnection();
			flag = false;
		}
		if (flag)
		{
			((SPPersistedObject)CurrentWebApplication).Update();
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	public string GetCallbackResult()
	{
		if (isValidUrl)
		{
			return SPResource.GetString("OfficialFileAdminValidUrl", new object[0]);
		}
		if (isOutsideSubscription)
		{
			return SPResource.GetString("OfficialFileAdminInValidSiteSubscriptionUrl", new object[0]);
		}
		return SPResource.GetString("OfficialFileAdminInValidUrl", new object[0]);
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		if (!string.IsNullOrEmpty(eventArgument))
		{
			Uri uriToValidate = StandardizeOfficialFileServerPath(eventArgument);
			isValidUrl = IsValidUriToRouter(uriToValidate);
		}
	}

	private bool IsValidUriToRouter(Uri uriToValidate)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (uriToValidate == null)
		{
			return false;
		}
		bool retValid = false;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Expected O, but got Unknown
					try
					{
						SPSite val2 = new SPSite(uriToValidate.AbsoluteUri);
						try
						{
							if (CurrentWebApplication.ScopeExternalConnectionsToSiteSubscriptions && !CurrentSiteSubscription.Sites.Contains(val2))
							{
								isOutsideSubscription = true;
								retValid = false;
								return;
							}
							SPWeb val3 = val2.OpenWeb();
							try
							{
								if (val3.Exists && val3.Features[DestinationAllowsConnectionsMarkerFeature] != null)
								{
									retValid = true;
								}
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					catch (FileNotFoundException)
					{
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1651669560u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Url validation failed for {0} during Record and document center connection configuration with exception {1}: {2}", new object[3] { uriToValidate.AbsoluteUri, ex.Message, ex.StackTrace });
		}
		return retValid;
	}
}
