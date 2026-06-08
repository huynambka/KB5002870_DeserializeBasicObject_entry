using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class TemplateEditingActionList : DesignerActionList
{
	internal sealed class templateItemConverter : TypeConverter
	{
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (context != null && context.Instance != null && destinationType == typeof(string))
			{
				return true;
			}
			return base.CanConvertTo(context, destinationType);
		}

		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (context != null && context.Instance != null && destinationType == typeof(string) && value is TemplateItem)
			{
				TemplateItem templateItem = (TemplateItem)value;
				TemplateEditingActionList templateEditingActionList = (TemplateEditingActionList)context.Instance;
				return templateItem.GetDisplayName(templateEditingActionList.TemplateEditingUI);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}

	private const string itemIndent = "  ";

	private TemplateEditingUI _templateEditingUI;

	private IWebElement _element;

	[Editor(typeof(TemplateUITypeEditor), typeof(UITypeEditor))]
	[TypeConverter(typeof(templateItemConverter))]
	public TemplateItem CurrentTemplate
	{
		get
		{
			int templateGroupIndex = _templateEditingUI.TemplateGroupIndex;
			int templateIndex = _templateEditingUI.TemplateIndex;
			return new TemplateItem(templateGroupIndex, templateIndex);
		}
		set
		{
			int templateGroupIndex = -1;
			int templateIndex = -1;
			if (value != null)
			{
				templateGroupIndex = value.TemplateGroupIndex;
				templateIndex = value.TemplateIndex;
			}
			_templateEditingUI.SwitchTemplate(templateGroupIndex, templateIndex, selectMe: true);
		}
	}

	internal Font ParentFont => _templateEditingUI.SmartTasksFont;

	internal TemplateEditingUI TemplateEditingUI => _templateEditingUI;

	internal TemplateEditingActionList(TemplateEditingUI templateDesigner, IWebElement element)
		: base(templateDesigner.Designer.Component)
	{
		_templateEditingUI = templateDesigner;
		_element = element;
	}

	public void EditTemplates()
	{
		if (_templateEditingUI.HasSubTemplates(0))
		{
			_templateEditingUI.SwitchTemplate(0, 0, selectMe: true);
		}
		else
		{
			_templateEditingUI.SwitchTemplate(0, -1, selectMe: true);
		}
	}

	public void EndTemplateEditing()
	{
		_templateEditingUI.SwitchTemplate(-1, -1, selectMe: true);
	}

	public override DesignerActionItemCollection GetSortedActionItems()
	{
		if (!_templateEditingUI.HasTemplates)
		{
			return new DesignerActionItemCollection();
		}
		bool inTemplateMode = _templateEditingUI.InTemplateMode;
		DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
		string category = SR.GetString(SR.Ids.SmartTasksLabelTemplateSection, CultureInfo.CurrentUICulture);
		if (inTemplateMode)
		{
			designerActionItemCollection.Add(new DesignerActionPropertyItem("CurrentTemplate", SR.GetString(SR.Ids.SmartTasksLabelSelectTemplates, CultureInfo.CurrentUICulture), category, SR.GetString(SR.Ids.SmartTasksDescriptionSelectTemplates, CultureInfo.CurrentUICulture)));
			string text = SR.GetString(SR.Ids.SmartTasksEndTemplateEditing, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "EndTemplateEditing", text, category, text, includeAsDesignerVerb: false));
		}
		else
		{
			string text2 = SR.GetString(SR.Ids.SmartTasksEditTemplates, CultureInfo.CurrentUICulture);
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "EditTemplates", text2, category, text2, includeAsDesignerVerb: false));
		}
		return designerActionItemCollection;
	}
}
