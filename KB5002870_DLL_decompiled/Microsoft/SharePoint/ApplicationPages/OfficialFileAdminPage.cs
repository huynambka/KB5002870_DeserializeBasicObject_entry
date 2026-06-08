using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class OfficialFileAdminPage : ApplicationsManagementPage, ICallbackEventHandler
{
	private const string attrUrl = "url";

	private const string attrShowOnMenu = "show";

	private const string attrExplanation = "explanation";

	private const string attrAction = "action";

	private const int OFADMINMAXADDRESSLENGTH = 2048;

	protected CheckBox CheckBoxSendAcrossSubscriptions;

	protected CheckBox CheckBoxShowOnEcb;

	protected TextBox TxtOfficialFileAddress;

	protected TextBox TxtOfficialFileName;

	protected TextBox TxtOfficialFileHostExplanation;

	protected CustomValidator CusValOFServPath;

	protected RequiredFieldValidator ReqValOFServPath;

	protected RequiredFieldValidator ReqValOFName;

	protected Label UrlFormControl;

	protected WebApplicationSelector Selector;

	protected HtmlSelect LocationsListbox;

	protected HtmlSelect ActionsDropDown;

	protected Button LocationAddButton;

	protected Button LocationRemoveButton;

	protected Button BtnSubmit;

	protected ButtonSection BtnSection;

	private static string[] OfficialFileActionAsString = new string[3] { "Copy", "Move", "Link" };

	private bool isValidUrl;

	private SPWebApplication CurrentWebApplication => ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;

	private Collection<SPOfficialFileHost> Connections => CurrentWebApplication.OfficialFileHosts;

	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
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
		CheckBoxShowOnEcb.Attributes.Add("onclick", "toggleDisableOfControls()");
		string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "url", "DisplayUrlStatus", "''", "DisplayUrlStatusErr", useAsync: false);
		string text = "function VerifyUrl() { var url = document.getElementById(\"" + TxtOfficialFileAddress.ClientID + "\" ).value;document.getElementById(\"" + UrlFormControl.ClientID + "\" ).disabled = true;" + callbackEventReference + "; return false;}";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "VerifyUrlID", text);
		if (!base.IsPostBack)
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
		base.Validate();
	}

	private void ResetControlsValue()
	{
		TxtOfficialFileAddress.Text = string.Empty;
		TxtOfficialFileName.Text = string.Empty;
		TxtOfficialFileHostExplanation.Text = string.Empty;
		CheckBoxShowOnEcb.Checked = true;
		ActionsDropDown.SelectedIndex = 0;
		if ((SPPersistedObject)(object)CurrentWebApplication == (SPPersistedObject)null)
		{
			LocationAddButton.Enabled = false;
			BtnSubmit.Enabled = false;
			return;
		}
		CheckBoxSendAcrossSubscriptions.Checked = !CurrentWebApplication.ScopeExternalConnectionsToSiteSubscriptions;
		CheckBoxSendAcrossSubscriptions.Enabled = (SPPersistedObject)(object)((SPPersistedObject)CurrentWebApplication).Farm.FeatureDefinitions[SPWebApplication.SpoMarkerFeatureId] == (SPPersistedObject)null;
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
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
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
		((SPPersistedObject)CurrentWebApplication).Update();
	}

	protected void BtnAdd_Click(object o, EventArgs e)
	{
		if (base.IsValid)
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
		bool flag = UpdateSiteGroupSetting();
		if (!string.IsNullOrEmpty(TxtOfficialFileName.Text) && !string.IsNullOrEmpty(TxtOfficialFileAddress.Text) && IsUriValid())
		{
			AddorUpdateConnection();
			flag = false;
		}
		if (flag)
		{
			((SPPersistedObject)CurrentWebApplication).Update();
		}
		RedirectOnOK();
	}

	private bool UpdateSiteGroupSetting()
	{
		bool flag = !CurrentWebApplication.ScopeExternalConnectionsToSiteSubscriptions;
		bool result = false;
		if (flag != CheckBoxSendAcrossSubscriptions.Checked)
		{
			CurrentWebApplication.ScopeExternalConnectionsToSiteSubscriptions = !CheckBoxSendAcrossSubscriptions.Checked;
			result = true;
		}
		return result;
	}

	public string GetCallbackResult()
	{
		if (isValidUrl)
		{
			return SPResource.GetString("OfficialFileAdminValidUrl", new object[0]);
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
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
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
					OfficialFileSoap val2 = new OfficialFileSoap(uriToValidate.AbsoluteUri);
					((WebClientProtocol)(object)val2).Credentials = CredentialCache.DefaultCredentials;
					((WebClientProtocol)(object)val2).PreAuthenticate = true;
					string getServerInformation = val2.GetServerInformation;
					if (!string.IsNullOrEmpty(getServerInformation))
					{
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(getServerInformation)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							if (xmlTextReader.ReadToFollowing("ServerType"))
							{
								string text = xmlTextReader.ReadString();
								if (text.Contains("v4") && xmlTextReader.ReadToFollowing("RoutingWeb"))
								{
									retValid = string.Compare(xmlTextReader.ReadString(), "true", StringComparison.OrdinalIgnoreCase) == 0;
								}
								else
								{
									retValid = true;
								}
							}
						}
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
