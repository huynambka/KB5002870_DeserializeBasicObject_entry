using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("IViewWebPart and IViewConfigurationToolPart is deprecated.")]
internal class IViewConfigurationToolPart : ToolPart
{
	private const string configFileName = "TrustedSAPHosts.config";

	private const string office12RegKey = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	private const string installPathSubKey = "InstallPath";

	private const string userSectionHeadStart = "<div class=\"UserSectionHead\">";

	private const string sectionEnd = "</div>";

	private const string constBr = "<br/>";

	private const string userSectionBodyStart = "<div class=\"UserSectionBody\">";

	private const string userControlGroupStart = "<div class=\"UserControlGroup\">";

	private const string InitializedKey = "Initialized";

	protected Table toolPaneTable;

	private DropDownList producerList;

	private TextBox iViewUrlTextBox;

	private MessagePanel noSSLWarningPanel;

	private static Dictionary<string, SAPProducer> producers;

	private static object syncRoot = new object();

	private static string configurationFileError;

	private SAPProducer SelectedProducer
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

	private bool Initialized
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["Initialized"];
			if (obj == null)
			{
				obj = false;
				((Control)(object)this).ViewState.Add("Initialized", obj);
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState.Add("Initialized", value);
		}
	}

	internal static uint ServerCount => checked((uint)Producers.Count);

	internal static string ConfigurationFileError => configurationFileError;

	internal static Dictionary<string, SAPProducer> Producers
	{
		get
		{
			InitProducers();
			return producers;
		}
	}

	internal IViewConfigurationToolPart()
	{
		((Part)(object)this).Title = IViewDisplayStrings.ToolPartTitle;
	}

	private static void InitProducers()
	{
		if (producers != null)
		{
			return;
		}
		lock (syncRoot)
		{
			if (producers != null)
			{
				return;
			}
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				try
				{
					producers = SAPProducer.Read(ComputeConfigFilePath());
					if (producers.Count == 0)
					{
						configurationFileError = IViewDisplayStrings.NoServers;
					}
					else
					{
						configurationFileError = string.Empty;
					}
				}
				catch (XmlException e)
				{
					IViewUtility.LogException(e, "IViewConfigurationToolPart.InitProducers");
					configurationFileError = IViewDisplayStrings.ConfigurationFileError;
				}
				catch (XmlSchemaValidationException e2)
				{
					IViewUtility.LogException(e2, "IViewConfigurationToolPart.InitProducers");
					configurationFileError = IViewDisplayStrings.ConfigurationFileError;
				}
				if (!string.IsNullOrEmpty(configurationFileError))
				{
					producers = new Dictionary<string, SAPProducer>();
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
		IViewWebPart viewWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as IViewWebPart;
		producerList = CreateDropDownList(ShowSSLWarning);
		noSSLWarningPanel = new MessagePanel();
		AddToolPaneControl(IViewDisplayStrings.SelectASAPProducerLabelText, false, null, 1, producerList, noSSLWarningPanel);
		noSSLWarningPanel.Visible = false;
		iViewUrlTextBox = CreateTextBox(viewWebPart.IViewLocation);
		AddToolPaneControl(IViewDisplayStrings.IViewUrlLabelText, null, 1, iViewUrlTextBox);
		if (!Initialized)
		{
			PopulateProducers(viewWebPart.SAPProducerName);
			Initialized = true;
		}
	}

	public override void ApplyChanges()
	{
		if (string.IsNullOrEmpty(configurationFileError) && SelectedProducer != null)
		{
			IViewWebPart viewWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart as IViewWebPart;
			SAPProducer selectedProducer = SelectedProducer;
			viewWebPart.SAPProducerName = selectedProducer.Name;
			viewWebPart.SAPSeverLocation = SelectedProducer.ServerUrl;
			viewWebPart.IViewLocation = iViewUrlTextBox.Text;
		}
	}

	private void AddToolPaneControl(string label, bool encodeLabel, string description, int numLineBreaks, params Control[] newControls)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		if (label != null)
		{
			tableCell.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<div class=\"UserSectionHead\">")));
			Label label2 = new Label();
			if (encodeLabel)
			{
				label2.Text = SPHttpUtility.HtmlEncode(label);
			}
			else
			{
				label2.Text = SPHttpUtility.NoEncode(label);
			}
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
		}
	}

	private void AddToolPaneControl(string label, string description, int numLineBreaks, params Control[] newControls)
	{
		AddToolPaneControl(label, encodeLabel: true, description, numLineBreaks, newControls);
	}

	internal static DropDownList CreateDropDownList(EventHandler handler)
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

	internal static TextBox CreateTextBox(string text)
	{
		TextBox textBox = new TextBox();
		if (!string.IsNullOrEmpty(text))
		{
			textBox.Text = text;
		}
		return textBox;
	}

	internal void PopulateProducers(string selectedItemText)
	{
		int num = 0;
		foreach (string key in Producers.Keys)
		{
			if (key.Equals(selectedItemText))
			{
				producerList.SelectedIndex = num;
			}
			producerList.Items.Add(new ListItem(key));
			num = checked(num + 1);
		}
		ShowSSLWarning(null, null);
	}

	private void ShowSSLWarning(object sender, EventArgs args)
	{
		if (SelectedProducer != null && !SelectedProducer.ServerUrl.Trim().StartsWith("https://", StringComparison.CurrentCultureIgnoreCase))
		{
			noSSLWarningPanel.Visible = true;
			noSSLWarningPanel.AddMessage(MessageKind.Warning, htmlEncode: true, IViewDisplayStrings.NoSSL);
		}
	}

	private static string ComputeConfigFilePath()
	{
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
		object value = registryKey.GetValue("InstallPath");
		return WSRPUtility.Format("{0}\\{1}\\{2}", value.ToString(), "Config", "TrustedSAPHosts.config");
	}
}
