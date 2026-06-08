using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI.MobileControls;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls.Mobile;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class View : CollectionControl
{
	internal const string ElementName = "View";

	internal const string TemplateElementName = "ViewTemplate";

	private const string TemplateName = "View_Template";

	private const int TemplateTypeEditing = 0;

	private const int TemplateTypePrint = 1;

	internal static ControlManifest ViewControlManifest = ControlManifest.GetControlManifest("View");

	private ControlField<Dictionary<string, string>> _bodyAttributes;

	internal override ControlManifest ControlManifest => ViewControlManifest;

	internal Dictionary<string, string> BodyAttributes => _bodyAttributes.Get();

	internal override bool CanBeMarkedForPostback => false;

	internal View(Solution solution, XslElement element)
		: base(solution, element, "View_Template")
	{
		_bodyAttributes = new ControlField<Dictionary<string, string>>();
		_bodyAttributes.Initialize(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteMap(_bodyAttributes.Serialize());
	}

	public sealed override void Deserialize(EnhancedBinaryReader reader, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, view);
		reader.ReadMap(BodyAttributes);
	}

	protected override ContainerControl CreateContainerControl(Solution solution, XslElement element)
	{
		return new ViewContainer(solution, element);
	}

	internal void ExtractUsedBodyStyles(List<RuleSet> bodyRuleSets)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (RuleSet bodyRuleSet in bodyRuleSets)
		{
			CopyCssStyle(bodyRuleSet.Style, "font-family", stringBuilder);
			CopyCssStyle(bodyRuleSet.Style, "font-size", stringBuilder);
			CopyCssStyle(bodyRuleSet.Style, "background-color", stringBuilder);
			CopyCssStyle(bodyRuleSet.Style, "color", stringBuilder);
		}
		string text = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			if (BodyAttributes.TryGetValue("style", out var value))
			{
				BodyAttributes["style"] = text + value;
			}
			else
			{
				BodyAttributes.Add("style", text);
			}
		}
	}

	private static void CopyCssStyle(CssStyle style, string cssDeclaration, StringBuilder styleBuilder)
	{
		string value = null;
		if (style.Declarations.TryGetValue(cssDeclaration, out value))
		{
			styleBuilder.Append(cssDeclaration);
			styleBuilder.Append(":");
			styleBuilder.Append(value);
			styleBuilder.Append(";");
		}
	}

	protected override void RenderClientSnippetCollectionContent(ScriptWriter writer, IRenderContext renderContext)
	{
		writer.WriteStartArray();
		writer.WriteValue(renderContext.CurrentView.Name);
		writer.WriteEndArray();
	}

	protected override void RenderClientViewDataCollectionContent(XPathNavigator context, IRenderContext renderContext, ScriptWriter writer)
	{
		writer.WriteStartArray();
		bool flag = renderContext.CurrentView.ReadOnly || renderContext.RenderReadOnly;
		writer.WriteValue(flag ? 1 : 0);
		switch (renderContext.TemplateType)
		{
		case TemplateType.Editing:
			writer.WriteValue(0);
			break;
		case TemplateType.Print:
			writer.WriteValue(1);
			break;
		}
		writer.WriteEndArray();
	}

	internal sealed override ControlMatchType DetectControl(XslElement element)
	{
		return ControlMatchType.Unmatched;
	}

	internal override BaseControl CreateControl(XslElement element, Microsoft.Office.InfoPath.Server.SolutionLifetime.View currentView, Solution solution)
	{
		return null;
	}

	protected override bool RenderMobileClientViewDataContent(MobileViewGenerationVisitor sender, XPathNavigator context, IRenderContext renderContext, string viewPosition, string currentViewPosition, AspxInfoPathControl aspxControl, MobileXmlFormView hostingForm, MobileControl contextControl, int appliedConditionalFormatting)
	{
		XPathNodeIterator xPathNodeIterator = null;
		if (base.SnippetElement.BindingXPath != null)
		{
			xPathNodeIterator = context.Select(base.SnippetElement.BindingXPath.ExpressionClone);
		}
		if (xPathNodeIterator == null)
		{
			return false;
		}
		AspxInfoPathControl aspxInfoPathControl = aspxControl.ChildControls[0] as AspxInfoPathControl;
		if (xPathNodeIterator.MoveNext() && aspxInfoPathControl != null)
		{
			MobileViewGenerationVisitor.ContextFrame contextFrame = new MobileViewGenerationVisitor.ContextFrame(xPathNodeIterator.Current, contextControl, "V1_I1", 1, renderMininal: false);
			using (new MobileViewGenerationVisitor.Context(sender, contextFrame))
			{
				foreach (AspxControl childControl in aspxInfoPathControl.ChildControls)
				{
					sender.VisitControl(childControl);
				}
			}
		}
		if (BaseControl.IsMobileControlVisible(viewPosition, "V1_I1"))
		{
			HorizontalLine horizontalLine = new HorizontalLine();
			horizontalLine.BreakAfter = false;
			contextControl.Controls.Add(horizontalLine);
			if (hostingForm.Document.Solution.Toolbar.EnabledBottom && hostingForm.Document.Solution.Views.Count > 1)
			{
				SelectionList selectionList = new SelectionList();
				selectionList.ID = "Views";
				selectionList.BreakAfter = false;
				List<MobileListItem> list = new List<MobileListItem>();
				int num = 0;
				string name = hostingForm.Document.CurrentView.Name;
				int selectedIndex = 0;
				for (int i = 0; i < hostingForm.Document.Solution.Views.Count; i++)
				{
					Microsoft.Office.InfoPath.Server.SolutionLifetime.View view = hostingForm.Document.Solution.Views[i];
					if (view.ShowMenuItem || view.Name == name)
					{
						list.Add(new MobileListItem(hostingForm.Document.Solution.Views[i].Caption, i.ToString(CultureInfo.InvariantCulture)));
						num++;
						if (view.Name == name)
						{
							selectedIndex = num - 1;
						}
					}
				}
				if (num > 1)
				{
					selectionList.DataSource = list;
					selectionList.DataBind();
					selectionList.SelectedIndex = selectedIndex;
					contextControl.Controls.Add(selectionList);
					Command command = new Command();
					command.Text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.GoButtonText);
					command.ID = "SwitchView";
					command.Click += hostingForm.OnSwitchView;
					contextControl.Controls.Add(command);
				}
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			if (hostingForm.Document != null)
			{
				Microsoft.Office.InfoPath.Server.SolutionLifetime.Toolbar toolbar = hostingForm.Document.Solution.Toolbar;
				if (toolbar.Defined)
				{
					foreach (ToolbarButton button in toolbar.Buttons)
					{
						switch (button.Action)
						{
						case ToolbarButtonAction.refresh:
							text = button.Caption;
							break;
						case ToolbarButtonAction.close:
							text2 = button.Caption;
							break;
						case ToolbarButtonAction.submit:
							text3 = button.Caption;
							break;
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				Command command2 = new Command();
				command2.Text = text;
				command2.ID = "Update";
				command2.BreakAfter = false;
				command2.Click += hostingForm.OnUpdate;
				contextControl.Controls.Add(command2);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				Command command3 = new Command();
				command3.Text = text2;
				command3.ID = "Close";
				command3.BreakAfter = false;
				command3.Click += hostingForm.OnClose;
				contextControl.Controls.Add(command3);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				Command command4 = new Command();
				command4.Text = text3;
				command4.ID = "Submit";
				command4.BreakAfter = false;
				command4.Click += hostingForm.OnSubmit;
				contextControl.Controls.Add(command4);
			}
		}
		return false;
	}

	internal override void WriteControlQuirks(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
	}

	internal override void WriteControlStandards(XslToAspxVisitor visitor, AspxWriter writer, BaseControl control, Browser browser, Solution solution, XslElement element, View view, VisitBaseElement visitBaseElement)
	{
	}
}
