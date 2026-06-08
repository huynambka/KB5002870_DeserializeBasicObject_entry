using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

internal class SQMSettings : Form
{
	private Container components;

	private TableLayoutPanel tableLayoutPanelMain;

	private Button buttonOK;

	private Button buttonCancel;

	private LinkLabel linkLabelMoreInfo;

	private Panel panelSeparator;

	private Label labelDetails;

	private Label labelTitle;

	private GroupBox groupBoxSettings;

	private RadioButton radioButtonYes;

	private RadioButton radioButtonNo;

	private TableLayoutPanel tableLayoutPanelButtons;

	private string cepURL;

	internal bool IsUserParticipating => radioButtonYes.Checked;

	internal SQMSettings(SQM sqmAPI, string title, string url, CultureInfo culture)
	{
		CommonExtensions.uiCulture = culture;
		if (culture.TextInfo.IsRightToLeft)
		{
			RightToLeft = RightToLeft.Yes;
			RightToLeftLayout = true;
		}
		else
		{
			RightToLeft = RightToLeft.No;
			RightToLeftLayout = false;
		}
		InitializeComponent();
		tableLayoutPanelMain.BorderStyle = BorderStyle.FixedSingle;
		Text = title;
		cepURL = url;
		linkLabelMoreInfo.LinkArea = new LinkArea(0, linkLabelMoreInfo.Text.Length);
		object userPreferenceKeyValue = sqmAPI.GetUserPreferenceKeyValue();
		if (userPreferenceKeyValue != null && Convert.ToBoolean((int)userPreferenceKeyValue))
		{
			radioButtonYes.Checked = true;
		}
		else
		{
			radioButtonNo.Checked = true;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.AnalysisServices.Common.SQMSettings));
		this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
		this.linkLabelMoreInfo = new System.Windows.Forms.LinkLabel();
		this.panelSeparator = new System.Windows.Forms.Panel();
		this.labelDetails = new System.Windows.Forms.Label();
		this.labelTitle = new System.Windows.Forms.Label();
		this.groupBoxSettings = new System.Windows.Forms.GroupBox();
		this.radioButtonYes = new System.Windows.Forms.RadioButton();
		this.radioButtonNo = new System.Windows.Forms.RadioButton();
		this.buttonCancel = new System.Windows.Forms.Button();
		this.buttonOK = new System.Windows.Forms.Button();
		this.tableLayoutPanelButtons = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanelMain.SuspendLayout();
		this.groupBoxSettings.SuspendLayout();
		this.tableLayoutPanelButtons.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResourcesSQMEx(this.tableLayoutPanelMain, "tableLayoutPanelMain");
		this.tableLayoutPanelMain.BackColor = System.Drawing.SystemColors.Window;
		this.tableLayoutPanelMain.Controls.Add(this.linkLabelMoreInfo, 0, 4);
		this.tableLayoutPanelMain.Controls.Add(this.panelSeparator, 0, 1);
		this.tableLayoutPanelMain.Controls.Add(this.labelDetails, 0, 2);
		this.tableLayoutPanelMain.Controls.Add(this.labelTitle, 0, 0);
		this.tableLayoutPanelMain.Controls.Add(this.groupBoxSettings, 0, 3);
		this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
		resources.ApplyResourcesSQMEx(this.linkLabelMoreInfo, "linkLabelMoreInfo");
		this.linkLabelMoreInfo.BackColor = System.Drawing.SystemColors.Window;
		this.linkLabelMoreInfo.Name = "linkLabelMoreInfo";
		this.linkLabelMoreInfo.TabStop = true;
		this.linkLabelMoreInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabelMoreInfo_LinkClicked);
		resources.ApplyResourcesSQMEx(this.panelSeparator, "panelSeparator");
		this.panelSeparator.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.panelSeparator.Name = "panelSeparator";
		resources.ApplyResourcesSQMEx(this.labelDetails, "labelDetails");
		this.labelDetails.ForeColor = System.Drawing.SystemColors.WindowText;
		this.labelDetails.Name = "labelDetails";
		resources.ApplyResourcesSQMEx(this.labelTitle, "labelTitle");
		this.labelTitle.ForeColor = System.Drawing.SystemColors.WindowText;
		this.labelTitle.Name = "labelTitle";
		resources.ApplyResourcesSQMEx(this.groupBoxSettings, "groupBoxSettings");
		this.groupBoxSettings.Controls.Add(this.radioButtonYes);
		this.groupBoxSettings.Controls.Add(this.radioButtonNo);
		this.groupBoxSettings.ForeColor = System.Drawing.SystemColors.WindowText;
		this.groupBoxSettings.Name = "groupBoxSettings";
		this.groupBoxSettings.TabStop = false;
		resources.ApplyResourcesSQMEx(this.radioButtonYes, "radioButtonYes");
		this.radioButtonYes.ForeColor = System.Drawing.SystemColors.WindowText;
		this.radioButtonYes.Name = "radioButtonYes";
		resources.ApplyResourcesSQMEx(this.radioButtonNo, "radioButtonNo");
		this.radioButtonNo.ForeColor = System.Drawing.SystemColors.WindowText;
		this.radioButtonNo.Name = "radioButtonNo";
		resources.ApplyResourcesSQMEx(this.buttonCancel, "buttonCancel");
		this.buttonCancel.BackColor = System.Drawing.SystemColors.Control;
		this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.buttonCancel.MinimumSize = new System.Drawing.Size(76, 26);
		this.buttonCancel.Name = "buttonCancel";
		this.buttonCancel.UseVisualStyleBackColor = false;
		resources.ApplyResourcesSQMEx(this.buttonOK, "buttonOK");
		this.buttonOK.BackColor = System.Drawing.SystemColors.Control;
		this.buttonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.buttonOK.MinimumSize = new System.Drawing.Size(76, 26);
		this.buttonOK.Name = "buttonOK";
		this.buttonOK.UseVisualStyleBackColor = false;
		resources.ApplyResourcesSQMEx(this.tableLayoutPanelButtons, "tableLayoutPanelButtons");
		this.tableLayoutPanelButtons.Controls.Add(this.buttonOK, 0, 0);
		this.tableLayoutPanelButtons.Controls.Add(this.buttonCancel, 1, 0);
		this.tableLayoutPanelButtons.Name = "tableLayoutPanelButtons";
		base.AcceptButton = this.buttonOK;
		resources.ApplyResourcesSQMEx(this, "$this");
		base.CancelButton = this.buttonCancel;
		base.Controls.Add(this.tableLayoutPanelButtons);
		base.Controls.Add(this.tableLayoutPanelMain);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SQMSettings";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.Shown += new System.EventHandler(SqmSettings_Shown);
		this.tableLayoutPanelMain.ResumeLayout(false);
		this.tableLayoutPanelMain.PerformLayout();
		this.groupBoxSettings.ResumeLayout(false);
		this.tableLayoutPanelButtons.ResumeLayout(false);
		this.tableLayoutPanelButtons.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void linkLabelMoreInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(cepURL);
	}

	private void SqmSettings_Shown(object sender, EventArgs e)
	{
		Activate();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SuspendLayout();
		tableLayoutPanelMain.SuspendLayout();
		buttonOK.SuspendLayout();
		buttonCancel.SuspendLayout();
		base.Height = tableLayoutPanelMain.Height + tableLayoutPanelMain.Margin.Vertical + tableLayoutPanelButtons.Height + tableLayoutPanelButtons.Margin.Vertical + base.Padding.Vertical + 20 + SystemInformation.CaptionHeight;
		ResumeLayout(performLayout: false);
		PerformLayout();
		tableLayoutPanelMain.ResumeLayout(performLayout: false);
		tableLayoutPanelMain.PerformLayout();
		buttonOK.ResumeLayout(performLayout: false);
		buttonOK.PerformLayout();
		buttonCancel.ResumeLayout(performLayout: false);
		buttonCancel.PerformLayout();
	}
}
