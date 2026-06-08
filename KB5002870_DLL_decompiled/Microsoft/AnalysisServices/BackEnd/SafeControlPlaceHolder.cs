using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.BackEnd;

public class SafeControlPlaceHolder : UserControl
{
	private IContainer components;

	public SafeControlPlaceHolder()
	{
		InitializeComponent();
	}

	public void InvokeIfRequired(Action action)
	{
		if (base.InvokeRequired)
		{
			Invoke(action);
		}
		else
		{
			action();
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
		this.components = new System.ComponentModel.Container();
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
	}
}
