using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.PerformancePoint.Scorecards;

public class FormsLoginHost : Form
{
	private readonly string _loginUrl;

	private readonly string _returnUrl;

	private string _cookies;

	private IContainer components;

	private WebBrowser webBrowser1;

	private Button cancelButton;

	private Button okButton;

	public string AuthCookies => _cookies;

	internal FormsLoginHost(FbaInfo fbaInfo)
	{
		_loginUrl = fbaInfo.LoginUrl;
		_returnUrl = fbaInfo.ReturnUrl;
		InitializeComponent();
		okButton.Enabled = false;
	}

	private void ExtractCookies()
	{
		_cookies = CredentialUtils.GetHttpOnlyCookiesForUrl(_loginUrl);
	}

	private void FormsLoginHostOnLoad(object sender, EventArgs e)
	{
		webBrowser1.Navigate(_loginUrl);
	}

	private void FormsLoginHostOnClosing(object sender, FormClosingEventArgs e)
	{
		webBrowser1.Dispose();
	}

	private void WebBrowser1Navigated(object sender, WebBrowserNavigatedEventArgs e)
	{
		if (_returnUrl != null && _returnUrl.Equals(e.Url.ToString()))
		{
			base.DialogResult = DialogResult.OK;
			ExtractCookies();
			Close();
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
		this.webBrowser1 = new System.Windows.Forms.WebBrowser();
		this.cancelButton = new System.Windows.Forms.Button();
		this.okButton = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Top;
		this.webBrowser1.Location = new System.Drawing.Point(0, 0);
		this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
		this.webBrowser1.Name = "webBrowser1";
		this.webBrowser1.Size = new System.Drawing.Size(652, 495);
		this.webBrowser1.TabIndex = 0;
		this.webBrowser1.Navigated += new System.Windows.Forms.WebBrowserNavigatedEventHandler(WebBrowser1Navigated);
		this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cancelButton.Location = new System.Drawing.Point(521, 509);
		this.cancelButton.Name = "cancelButton";
		this.cancelButton.Size = new System.Drawing.Size(75, 25);
		this.cancelButton.TabIndex = 4;
		this.cancelButton.Text = "Cancel";
		this.cancelButton.UseVisualStyleBackColor = true;
		this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.okButton.Enabled = false;
		this.okButton.Location = new System.Drawing.Point(442, 509);
		this.okButton.Name = "okButton";
		this.okButton.Size = new System.Drawing.Size(75, 25);
		this.okButton.TabIndex = 3;
		this.okButton.Text = "OK";
		this.okButton.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.cancelButton;
		base.ClientSize = new System.Drawing.Size(652, 468);
		base.Controls.Add(this.cancelButton);
		base.Controls.Add(this.okButton);
		base.Controls.Add(this.webBrowser1);
		base.Name = "FormsLoginHost";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Login";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(FormsLoginHostOnClosing);
		base.Load += new System.EventHandler(FormsLoginHostOnLoad);
		base.ResumeLayout(false);
	}
}
