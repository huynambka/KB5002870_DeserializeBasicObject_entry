using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Portal.WebControls.WSRPWebService;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class WSRPConfigurationToolPart : ToolPart
{
	private const string configFileName = "TrustedWSRPProducers.config";

	private const string office12RegKey = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	private const string installPathSubKey = "InstallPath";

	private const string userSectionHeadStart = "<div class=\"UserSectionHead\">";

	private const string sectionEnd = "</div>";

	private const string constBr = "<br/>";

	private const string userSectionBodyStart = "<div class=\"UserSectionBody\">";

	private const string userControlGroupStart = "<div class=\"UserControlGroup\">";

	private const string InitializedKey = "WSRP:Initialized";

	private const string RegistrationHandleKey = "WSRP:RegistrationHandle";

	private const string RegistrationStateKey = "WSRP:RegistrationState";

	private static Dictionary<string, WSRPProducer> producers;

	private static object s_Lock = new object();

	private static string configurationFileError = null;

	private ICredentials wsCredentials;

	protected Table toolPaneTable;

	protected TableRow portletListRow;

	private DropDownList producerList;

	private DropDownList portletList;

	private LinkButton refreshButton;

	private MessagePanel errorPanel;

	private MessagePanel noSSLWarningPanel;

	internal static Dictionary<string, WSRPProducer> Producers
	{
		get
		{
			InitProducers();
			return producers;
		}
	}

	internal static string ConfigurationFileError => configurationFileError;

	private WSRPConsumerWebPart SelectedWebPart => ((ToolPart)this).ParentToolPane.SelectedWebPart as WSRPConsumerWebPart;

	private WSRPProducer SelectedProducer
	{
		get
		{
			if (producerList.SelectedItem != null)
			{
				Producers.TryGetValue(producerList.SelectedItem.Text, out var value);
				return value;
			}
			return null;
		}
	}

	private ICredentials WSCredentials
	{
		get
		{
			if (wsCredentials == null && SelectedProducer != null)
			{
				if (SelectedProducer.SsoApplicationName != null)
				{
					wsCredentials = WSRPUtility.GetCredentials(SelectedProducer.SsoApplicationName);
				}
				else
				{
					wsCredentials = CredentialCache.DefaultNetworkCredentials;
				}
			}
			return wsCredentials;
		}
	}

	private bool Initialized
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["WSRP:Initialized"];
			if (obj == null)
			{
				obj = false;
				((Control)(object)this).ViewState.Add("WSRP:Initialized", obj);
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState.Add("WSRP:Initialized", value);
		}
	}

	private string RegistrationHandle
	{
		get
		{
			return ((Control)(object)this).ViewState["WSRP:RegistrationHandle"] as string;
		}
		set
		{
			((Control)(object)this).ViewState.Add("WSRP:RegistrationHandle", value);
		}
	}

	private string RegistrationState
	{
		get
		{
			return ((Control)(object)this).ViewState["WSRP:RegistrationState"] as string;
		}
		set
		{
			((Control)(object)this).ViewState.Add("WSRP:RegistrationState", value);
		}
	}

	internal static uint ProducerCount => checked((uint)Producers.Count);

	internal WSRPConfigurationToolPart()
	{
		((Part)(object)this).Title = WSRPDisplayStrings.ToolPartTitle;
	}

	private static void InitProducers()
	{
		if (producers != null)
		{
			return;
		}
		lock (s_Lock)
		{
			if (producers != null)
			{
				return;
			}
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				try
				{
					producers = WSRPProducer.Read(GetConfigFilePath());
					if (producers.Count == 0)
					{
						configurationFileError = WSRPDisplayStrings.NoProducers;
					}
					else
					{
						configurationFileError = string.Empty;
					}
				}
				catch (XmlException e)
				{
					WSRPUtility.LogException(e, "WSRPConfigurationToolPart.InitProducers");
					configurationFileError = WSRPDisplayStrings.ConfigurationFileError;
				}
				catch (XmlSchemaValidationException e2)
				{
					WSRPUtility.LogException(e2, "WSRPConfigurationToolPart.InitProducers");
					configurationFileError = WSRPDisplayStrings.ConfigurationFileError;
				}
				if (!string.IsNullOrEmpty(configurationFileError))
				{
					producers = new Dictionary<string, WSRPProducer>();
				}
			});
		}
	}

	protected override void CreateChildControls()
	{
		toolPaneTable = new Table();
		((Control)(object)this).Controls.Add(toolPaneTable);
		if (!string.IsNullOrEmpty(configurationFileError))
		{
			MessagePanel messagePanel = new MessagePanel();
			messagePanel.AddMessage(MessageKind.Error, htmlEncode: false, configurationFileError);
			AddToolPaneControl(null, null, 1, messagePanel);
			return;
		}
		errorPanel = new MessagePanel();
		AddToolPaneControl(null, null, 1, errorPanel);
		errorPanel.Visible = false;
		producerList = CreateDropDownList(RefreshPortlets);
		noSSLWarningPanel = new MessagePanel();
		AddToolPaneControl(WSRPDisplayStrings.SelectProducerLabelText, null, 1, producerList, noSSLWarningPanel);
		noSSLWarningPanel.Visible = false;
		portletList = CreateDropDownList(null);
		refreshButton = CreateButton(WSRPDisplayStrings.RefreshButtonText, RefreshPortletsPreserveSelection);
		portletListRow = AddToolPaneControl(WSRPDisplayStrings.SelectPortletLabelText, null, 2, portletList, refreshButton);
		if (!Initialized)
		{
			PopulateProducers();
			Initialized = true;
		}
	}

	public override void ApplyChanges()
	{
		if (string.IsNullOrEmpty(configurationFileError))
		{
			WSRPConsumerWebPart selectedWebPart = SelectedWebPart;
			if (SelectedProducer != null && portletList.SelectedItem != null)
			{
				WSRPProducer selectedProducer = SelectedProducer;
				selectedWebPart.MarkupLocation = selectedProducer.MarkupUrl;
				selectedWebPart.RegistrationHandle = RegistrationHandle;
				selectedWebPart.RegistrationState = RegistrationState;
				selectedWebPart.PortletHandle = portletList.SelectedItem.Value;
				selectedWebPart.PortletState = null;
				selectedWebPart.PortletTitle = portletList.SelectedItem.Text;
				selectedWebPart.ProducerName = selectedProducer.Name;
				selectedWebPart.SavedPortlets = SerializePortlets();
			}
			else
			{
				selectedWebPart.ProducerName = null;
				selectedWebPart.PortletTitle = null;
				selectedWebPart.SavedPortlets = null;
				selectedWebPart.PortletState = null;
				selectedWebPart.PortletHandle = null;
				selectedWebPart.RegistrationHandle = null;
				selectedWebPart.RegistrationState = null;
			}
			selectedWebPart.IsDirty = true;
		}
	}

	private void RefreshPortletsPreserveSelection(object sender, EventArgs args)
	{
		RefreshPortlets(sender, args);
		SetPorletIndexToWebapartsPortlet();
	}

	private void RefreshPortlets(object sender, EventArgs args)
	{
		//IL_00bb: Expected O, but got Unknown
		//IL_016a: Expected O, but got Unknown
		errorPanel.Visible = false;
		ClearViewStateValues();
		Exception ex = null;
		try
		{
			ServiceDescription serviceDescription = GetServiceDescription(null);
			if (serviceDescription.requiresRegistration)
			{
				serviceDescription = Register();
			}
			PopulatePortlets(serviceDescription);
			if (producerList.Items.Count > Producers.Count)
			{
				ListItem item = producerList.Items.FindByText(WSRPDisplayStrings.DropDownListHeader);
				producerList.Items.Remove(item);
			}
			ShowSSLWarning();
		}
		catch (SoapException ex2)
		{
			ex = ex2;
			ShowError(WSRPDisplayStrings.SOAPError);
		}
		catch (WebException ex3)
		{
			ex = ex3;
			ShowError(WSRPDisplayStrings.WebExceptionMessage);
		}
		catch (SecureStoreTargetApplicationNotFoundException)
		{
			ShowError(WSRPDisplayStrings.SsoApplicationNotFound);
		}
		catch (SecureStoreCredentialsNotFoundException ex5)
		{
			SecureStoreCredentialsNotFoundException ex6 = ex5;
			WSRPUtility.LogException((Exception)(object)ex6, "WSRPConfigurationToolPart.RefreshPortlets");
			string text = ((ex6.CredentialManagementUrl != null) ? ex6.CredentialManagementUrl.ToString() : string.Empty);
			string setSsoCredentials = WSRPDisplayStrings.SetSsoCredentials;
			string text2 = WSRPUtility.Format("<{0} {1}=\"javascript:var ssoWindow=window.open('{2}')\">{3}{4}{5}</{0}>", HtmlConstants.A, HtmlConstants.HRef, WCUtil.EcmaText(text), HtmlConstants.BTagStart, WSRPDisplayStrings.Link, HtmlConstants.BTagEnd);
			setSsoCredentials = string.Format(CultureInfo.CurrentCulture, setSsoCredentials, new object[1] { text2 });
			ShowError(setSsoCredentials);
		}
		catch (SecureStoreException ex7)
		{
			SecureStoreException e = ex7;
			WSRPUtility.LogException((Exception)(object)e, "WSRPConfigurationToolPart.RefreshPortlets");
			ShowError(WSRPDisplayStrings.SsoError);
		}
		if (ex != null)
		{
			portletListRow.Visible = false;
			WSRPUtility.LogException(ex, "WSRPConfigurationToolPart.RefreshPortlets");
		}
	}

	private void SetPorletIndexToWebapartsPortlet()
	{
		string portletTitle = SelectedWebPart.PortletTitle;
		if (string.IsNullOrEmpty(portletTitle) || !portletListRow.Visible || portletList == null)
		{
			return;
		}
		int num = 0;
		bool flag = false;
		foreach (ListItem item in portletList.Items)
		{
			if (item.Text.Equals(portletTitle, StringComparison.Ordinal))
			{
				flag = true;
				break;
			}
			num = checked(num + 1);
		}
		if (flag)
		{
			portletList.SelectedIndex = num;
		}
	}

	private TableRow AddToolPaneControl(string label, string description, int numLineBreaks, params Control[] newControls)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		if (label != null)
		{
			tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<div class=\"UserSectionHead\">")));
			Label label2 = new Label();
			label2.Text = SPHttpUtility.HtmlEncode(label);
			tableCell.Controls.Add(label2);
			tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "</div>")));
		}
		tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<div class=\"UserSectionBody\"><div class=\"UserControlGroup\">")));
		if (description != null)
		{
			tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, description + "<br/><br/>")));
		}
		checked
		{
			for (int i = 0; i < newControls.Length; i++)
			{
				tableCell.Controls.Add(newControls[i]);
				if (i != newControls.Length - 1)
				{
					for (int j = 0; j < numLineBreaks; j++)
					{
						tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<br/>")));
					}
				}
			}
			tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "</div></div></div>")));
			tableRow.Cells.Add(tableCell);
			toolPaneTable.Rows.Add(tableRow);
			return tableRow;
		}
	}

	private void ShowError(string errorMessage)
	{
		errorPanel.AddMessage(MessageKind.Error, htmlEncode: false, errorMessage);
		errorPanel.Visible = true;
	}

	private void ShowSSLWarning()
	{
		WSRPProducer selectedProducer = SelectedProducer;
		if (selectedProducer != null && !selectedProducer.MarkupUrl.Trim().StartsWith("https://", StringComparison.CurrentCultureIgnoreCase))
		{
			noSSLWarningPanel.AddMessage(MessageKind.Warning, htmlEncode: true, WSRPDisplayStrings.NoSSL);
			noSSLWarningPanel.Visible = true;
		}
	}

	private static DropDownList CreateDropDownList(EventHandler handler)
	{
		DropDownList dropDownList = new DropDownList();
		dropDownList.Width = new Unit("150px", CultureInfo.InvariantCulture);
		if (handler != null)
		{
			dropDownList.AutoPostBack = true;
			dropDownList.SelectedIndexChanged += handler;
		}
		return dropDownList;
	}

	private static LinkButton CreateButton(string text, EventHandler onClick)
	{
		LinkButton linkButton = new LinkButton();
		linkButton.Text = SPHttpUtility.HtmlEncode(text);
		if (onClick != null)
		{
			linkButton.Click += onClick;
		}
		return linkButton;
	}

	private void ClearViewStateValues()
	{
		RegistrationHandle = null;
		RegistrationState = null;
	}

	private void PopulateProducers()
	{
		producerList.Items.Clear();
		WSRPConsumerWebPart selectedWebPart = SelectedWebPart;
		string producerName = selectedWebPart.ProducerName;
		int num = 0;
		if (!string.IsNullOrEmpty(producerName) && Producers.ContainsKey(producerName))
		{
			foreach (string key in Producers.Keys)
			{
				if (!key.Equals(producerName))
				{
					num = checked(num + 1);
					continue;
				}
				break;
			}
			PopulatePortlets();
		}
		else
		{
			producerList.Items.Add(new ListItem(WSRPDisplayStrings.DropDownListHeader));
			portletListRow.Visible = false;
		}
		foreach (string key2 in Producers.Keys)
		{
			producerList.Items.Add(new ListItem(key2, key2));
		}
		producerList.SelectedIndex = num;
		ShowSSLWarning();
	}

	private void PopulatePortlets()
	{
		portletList.Items.Clear();
		WSRPConsumerWebPart selectedWebPart = SelectedWebPart;
		string savedPortlets = selectedWebPart.SavedPortlets;
		string portletTitle = selectedWebPart.PortletTitle;
		if (string.IsNullOrEmpty(savedPortlets) || string.IsNullOrEmpty(portletTitle))
		{
			portletListRow.Visible = false;
			return;
		}
		Dictionary<string, string> dictionary = ParsePortlets(savedPortlets);
		int num = 0;
		foreach (string key in dictionary.Keys)
		{
			if (!dictionary[key].Equals(portletTitle))
			{
				num = checked(num + 1);
				continue;
			}
			break;
		}
		foreach (string key2 in dictionary.Keys)
		{
			portletList.Items.Add(new ListItem(dictionary[key2], key2));
		}
		portletList.SelectedIndex = num;
		portletListRow.Visible = true;
	}

	private Dictionary<string, string> ParsePortlets(string portletsString)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(portletsString)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Portlet");
		foreach (XmlElement item in elementsByTagName)
		{
			string attribute = item.GetAttribute("Handle");
			string attribute2 = item.GetAttribute("Title");
			dictionary.Add(attribute, attribute2);
		}
		return dictionary;
	}

	private string SerializePortlets()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Portlets");
		xmlDocument.AppendChild(xmlElement);
		foreach (ListItem item in portletList.Items)
		{
			XmlElement xmlElement2 = xmlDocument.CreateElement("Portlet");
			xmlElement.AppendChild(xmlElement2);
			xmlElement2.SetAttribute("Handle", item.Value);
			xmlElement2.SetAttribute("Title", item.Text);
		}
		return xmlDocument.InnerXml;
	}

	private void PopulatePortlets(ServiceDescription serviceDescription)
	{
		portletList.Items.Clear();
		if (serviceDescription.offeredPortlets != null && serviceDescription.offeredPortlets.Length > 0)
		{
			PortletDescription[] offeredPortlets = serviceDescription.offeredPortlets;
			foreach (PortletDescription portletDescription in offeredPortlets)
			{
				portletList.Items.Add(new ListItem(portletDescription.title.value, portletDescription.portletHandle));
			}
		}
		portletListRow.Visible = true;
	}

	private ServiceDescription GetServiceDescription(RegistrationContext registrationContext)
	{
		WSRPProducer selectedProducer = SelectedProducer;
		WSRP_v1_ServiceDescription_Binding_SOAP wSRP_v1_ServiceDescription_Binding_SOAP = new WSRP_v1_ServiceDescription_Binding_SOAP();
		wSRP_v1_ServiceDescription_Binding_SOAP.Url = selectedProducer.ServiceDescriptionUrl;
		wSRP_v1_ServiceDescription_Binding_SOAP.Credentials = WSCredentials;
		wSRP_v1_ServiceDescription_Binding_SOAP.Proxy = WSRPUtility.GetProxy(SelectedProducer.ProxyAddress);
		getServiceDescription getServiceDescription = new getServiceDescription();
		getServiceDescription.registrationContext = registrationContext;
		return wSRP_v1_ServiceDescription_Binding_SOAP.getServiceDescription(getServiceDescription);
	}

	private ServiceDescription Register()
	{
		WSRPProducer selectedProducer = SelectedProducer;
		RegistrationData registrationData = new RegistrationData();
		List<Property> list = new List<Property>();
		foreach (string key in selectedProducer.RegistrationProperties.Keys)
		{
			Property property = new Property();
			property.name = key;
			property.stringValue = selectedProducer.RegistrationProperties[key];
			list.Add(property);
		}
		registrationData.registrationProperties = list.ToArray();
		registrationData.consumerName = "Microsoft SharePoint";
		registrationData.consumerAgent = "Internet Explorer";
		registrationData.methodGetSupported = true;
		WSRP_v1_Registration_Binding_SOAP wSRP_v1_Registration_Binding_SOAP = new WSRP_v1_Registration_Binding_SOAP();
		wSRP_v1_Registration_Binding_SOAP.Url = selectedProducer.RegistrationUrl;
		wSRP_v1_Registration_Binding_SOAP.Credentials = WSCredentials;
		wSRP_v1_Registration_Binding_SOAP.Proxy = WSRPUtility.GetProxy(SelectedProducer.ProxyAddress);
		RegistrationContext registrationContext = wSRP_v1_Registration_Binding_SOAP.register(registrationData);
		RegistrationHandle = registrationContext.registrationHandle;
		RegistrationState = WSRPUtility.ConvertToString(registrationContext.registrationState);
		return GetServiceDescription(registrationContext);
	}

	private static string GetConfigFilePath()
	{
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
		object value = registryKey.GetValue("InstallPath");
		return WSRPUtility.Format("{0}\\{1}\\{2}", value.ToString(), "Config", "TrustedWSRPProducers.config");
	}
}
