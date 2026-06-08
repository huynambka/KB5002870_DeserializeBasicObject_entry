using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class InputFormControl : UserControl
{
	private const int NORMAL_INDENT_SIZE = 11;

	private const int SMALL_INDENT_SIZE = 3;

	private ITemplate _Template_LabelText;

	private ITemplate _Template_Control;

	private ITemplate _Template_ExampleText;

	protected PlaceHolder PlaceHolderLabelText;

	protected Label LiteralLabelText;

	protected PlaceHolder PlaceHolderControl;

	protected PlaceHolder PlaceHolderExampleText;

	protected Literal LiteralExampleText;

	protected PlaceHolder PanelExample;

	private List<string> _validatorIds;

	public string LabelText
	{
		get
		{
			if (ViewState["LabelText"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["LabelText"] = value;
		}
	}

	public string LabelAssociatedControlId
	{
		get
		{
			if (ViewState["LabelAssociatedControlId"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["LabelAssociatedControlId"] = value;
		}
	}

	public string ExampleText
	{
		get
		{
			if (ViewState["ExampleText"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["ExampleText"] = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_LabelText
	{
		get
		{
			return _Template_LabelText;
		}
		set
		{
			_Template_LabelText = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Control
	{
		get
		{
			return _Template_Control;
		}
		set
		{
			_Template_Control = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_ExampleText
	{
		get
		{
			return _Template_ExampleText;
		}
		set
		{
			_Template_ExampleText = value;
		}
	}

	private List<string> ValidatorIds
	{
		get
		{
			if (_validatorIds == null)
			{
				FindValidators();
			}
			return _validatorIds;
		}
	}

	public bool SmallIndent
	{
		get
		{
			object obj = ViewState["SmallIndent"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["SmallIndent"] = value;
		}
	}

	protected int IndentSize
	{
		get
		{
			if (SmallIndent)
			{
				return 3;
			}
			return 11;
		}
	}

	public Control ControlContainer => PlaceHolderControl;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_LabelText != null)
		{
			PlaceHolderLabelText.Controls.Clear();
			Template_LabelText.InstantiateIn(PlaceHolderLabelText);
		}
		if (Template_Control != null)
		{
			PlaceHolderControl.Controls.Clear();
			Template_Control.InstantiateIn(PlaceHolderControl);
		}
		if (Template_ExampleText != null)
		{
			PlaceHolderExampleText.Controls.Clear();
			Template_ExampleText.InstantiateIn(PlaceHolderExampleText);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Template_LabelText == null)
		{
			LiteralLabelText.Text = SPHttpUtility.HtmlEncode(LabelText);
			if (!string.IsNullOrEmpty(LabelAssociatedControlId))
			{
				LiteralLabelText.AssociatedControlID = LabelAssociatedControlId;
			}
		}
		if (Template_ExampleText != null)
		{
			PanelExample.Visible = true;
		}
		else if (string.IsNullOrEmpty(ExampleText))
		{
			PanelExample.Visible = false;
		}
		else
		{
			PanelExample.Visible = true;
			LiteralExampleText.Text = SPHttpUtility.HtmlEncode(ExampleText);
		}
		if (ValidatorIds.Count > 0)
		{
			string valueToEncode = ClientID + "_validators";
			for (int i = 0; i < ValidatorIds.Count; i++)
			{
				SPPageContentManager.RegisterArrayDeclaration(Page, SPHttpUtility.NoEncode(valueToEncode), "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(_validatorIds[i]) + "'");
			}
		}
	}

	private void FindValidators()
	{
		_validatorIds = new List<string>();
		if (!HasControls())
		{
			return;
		}
		foreach (Control control in Controls)
		{
			RecursiveFindValidators(control);
		}
	}

	private void RecursiveFindValidators(Control c)
	{
		if (c is IValidator)
		{
			_validatorIds.Add(c.ClientID);
		}
		if (!c.HasControls())
		{
			return;
		}
		foreach (Control control in c.Controls)
		{
			RecursiveFindValidators(control);
		}
	}
}
