using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

public class ErrorReporter : Form
{
	internal enum OperationType
	{
		GenerateDump,
		TerminateProcess,
		SendDump
	}

	private int processId;

	private string context;

	private string lastCreatedFullDump = string.Empty;

	private IContainer components;

	private Button btnGenerateDump;

	private Button btnIgnore;

	private TableLayoutPanel mainPanel;

	private FlowLayoutPanel flowLayoutPanel1;

	private TextBox txtMessage;

	public ErrorReporter(string errorText, string context)
	{
		InitializeComponent();
		txtMessage.Text = errorText;
		this.context = context;
	}

	private void btnGenerateDump_Click(object sender, EventArgs e)
	{
		EnableControls(enable: false);
		Thread thread = new Thread((ParameterizedThreadStart)delegate
		{
			DoOperation(OperationType.GenerateDump);
			DoOperation(OperationType.SendDump);
			CloseWindow();
		});
		thread.Start();
	}

	private void btnIgnore_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void EnableControls(bool enable)
	{
		Action action = delegate
		{
			btnIgnore.Enabled = enable;
			btnGenerateDump.Enabled = enable;
			txtMessage.Enabled = enable;
		};
		if (base.InvokeRequired)
		{
			Invoke(action);
		}
		else
		{
			action();
		}
	}

	private void CloseWindow()
	{
		Action action = delegate
		{
			Close();
		};
		if (base.InvokeRequired)
		{
			Invoke(action);
		}
		else
		{
			action();
		}
	}

	private void ShowMessage(string msg)
	{
		Action<string> action = delegate(string m)
		{
			MessageBox.Show(m);
		};
		if (base.InvokeRequired)
		{
			Invoke(action, msg);
		}
		else
		{
			action(msg);
		}
	}

	private void btnSendError_Click(object sender, EventArgs e)
	{
		EnableControls(enable: false);
		Thread thread = new Thread((ParameterizedThreadStart)delegate
		{
			DoOperation(OperationType.SendDump);
		});
		thread.Start();
	}

	private void DoOperation(OperationType type)
	{
		if (type == OperationType.GenerateDump)
		{
			lastCreatedFullDump = UnhandledExceptionSink.CreateMiniDump(processId, context, full: true);
		}
		if (type == OperationType.SendDump)
		{
			try
			{
				string text = lastCreatedFullDump;
				string fileName = Path.GetFileName(text);
				try
				{
					File.Move(text, Path.Combine(UnhandledExceptionSink.DumpCopyPath, fileName));
				}
				catch
				{
					ShowMessage($"Failed to upload dump file. Dump file is saved at {text}");
				}
			}
			catch
			{
			}
		}
		if (type == OperationType.TerminateProcess)
		{
			Process.GetCurrentProcess().Kill();
		}
	}

	private void ErrorReporter_Load(object sender, EventArgs e)
	{
		processId = Process.GetCurrentProcess().Id;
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
		this.btnGenerateDump = new System.Windows.Forms.Button();
		this.btnIgnore = new System.Windows.Forms.Button();
		this.mainPanel = new System.Windows.Forms.TableLayoutPanel();
		this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.txtMessage = new System.Windows.Forms.TextBox();
		this.mainPanel.SuspendLayout();
		this.flowLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this.btnGenerateDump.AutoSize = true;
		this.btnGenerateDump.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnGenerateDump.Location = new System.Drawing.Point(122, 3);
		this.btnGenerateDump.Name = "btnGenerateDump";
		this.btnGenerateDump.Size = new System.Drawing.Size(171, 63);
		this.btnGenerateDump.TabIndex = 0;
		this.btnGenerateDump.Text = "Generate And Send Report";
		this.btnGenerateDump.UseVisualStyleBackColor = true;
		this.btnGenerateDump.Click += new System.EventHandler(btnGenerateDump_Click);
		this.btnIgnore.AutoSize = true;
		this.btnIgnore.DialogResult = System.Windows.Forms.DialogResult.Ignore;
		this.btnIgnore.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnIgnore.Location = new System.Drawing.Point(299, 3);
		this.btnIgnore.Name = "btnIgnore";
		this.btnIgnore.Size = new System.Drawing.Size(110, 63);
		this.btnIgnore.TabIndex = 1;
		this.btnIgnore.Text = "Ignore";
		this.btnIgnore.UseVisualStyleBackColor = true;
		this.btnIgnore.Click += new System.EventHandler(btnIgnore_Click);
		this.mainPanel.AutoSize = true;
		this.mainPanel.BackColor = System.Drawing.SystemColors.Control;
		this.mainPanel.ColumnCount = 1;
		this.mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.mainPanel.Controls.Add(this.flowLayoutPanel1, 0, 1);
		this.mainPanel.Controls.Add(this.txtMessage, 0, 0);
		this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
		this.mainPanel.Location = new System.Drawing.Point(0, 0);
		this.mainPanel.Name = "mainPanel";
		this.mainPanel.RowCount = 2;
		this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 81f));
		this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.mainPanel.Size = new System.Drawing.Size(418, 260);
		this.mainPanel.TabIndex = 0;
		this.flowLayoutPanel1.Controls.Add(this.btnIgnore);
		this.flowLayoutPanel1.Controls.Add(this.btnGenerateDump);
		this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
		this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 182);
		this.flowLayoutPanel1.Name = "flowLayoutPanel1";
		this.flowLayoutPanel1.Size = new System.Drawing.Size(412, 75);
		this.flowLayoutPanel1.TabIndex = 0;
		this.txtMessage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.txtMessage.Location = new System.Drawing.Point(3, 3);
		this.txtMessage.Multiline = true;
		this.txtMessage.Name = "txtMessage";
		this.txtMessage.ReadOnly = true;
		this.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtMessage.Size = new System.Drawing.Size(412, 173);
		this.txtMessage.TabIndex = 1;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(418, 260);
		base.Controls.Add(this.mainPanel);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ErrorReporter";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		this.Text = "PowerPivot Error Reporter";
		base.Load += new System.EventHandler(ErrorReporter_Load);
		this.mainPanel.ResumeLayout(false);
		this.mainPanel.PerformLayout();
		this.flowLayoutPanel1.ResumeLayout(false);
		this.flowLayoutPanel1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
