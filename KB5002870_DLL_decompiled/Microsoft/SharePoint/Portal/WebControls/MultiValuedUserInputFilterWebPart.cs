using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class MultiValuedUserInputFilterWebPart : UserInputFilterWebPart, ICallbackEventHandler
{
	protected enum ResolutionResult
	{
		Success,
		Error,
		InvalidValue
	}

	protected delegate bool ResolutionValueProvider(out string value, out string description);

	private const string InvalidValue = "%INVALID%";

	private const string DeferValue = "%DEFER%";

	private bool allowMultipleSelections;

	private bool showEmptyValue;

	protected ResolutionResult? serverSideResolution;

	protected bool selectedDefaultValues;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual bool ShowEmptyValue
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return showEmptyValue;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			showEmptyValue = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual bool AllowMultipleSelections
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return allowMultipleSelections;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			allowMultipleSelections = value;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public override bool AllowMultipleValues
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return AllowMultipleSelections;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public override bool AllowEmptyValue
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return showEmptyValue;
		}
	}

	protected virtual bool ShouldResolveOnServer => false;

	protected abstract string UpdateSelectedValuesScript { get; }

	private string ClientCallBackScriptName => ((Control)(object)this).ClientID + "_Callback";

	private string TrySetValuesMessageScript => ((Control)(object)this).ClientID + "_TrySetValuesMessage";

	private string ServerCallBackScriptName => ((Control)(object)this).ClientID + "_ResolveDefaultValue";

	private string ValidatingDefaultValueMessageControlId => ((Control)(object)this).ClientID + "_ValidatingDefaultValueMessage";

	private string DefaultValueMessageControlId => ((Control)(object)this).ClientID + "_DefaultValueMessage";

	private string ConfigurationHiddenFieldName => ((Control)(object)this).ClientID + "_ConfigurationField";

	private string OldConfigurationHiddenFieldName => ((Control)(object)this).ClientID + "_OldConfigurationField";

	private string DefaultValuesHiddenFieldName => ((Control)(object)this).ClientID + "_DefaultValuesField";

	private string OldDefaultValuesHiddenFieldName => ((Control)(object)this).ClientID + "_OldDefaultValuesField";

	private string ResolvedDefaultValuesHiddenFieldName => ((Control)(object)this).ClientID + "_ResolvedDefaultValuesField";

	private string OldConfiguration => GetInputFormHiddenFieldValue(OldConfigurationHiddenFieldName);

	private string OldDefaultValues => GetInputFormHiddenFieldValue(OldDefaultValuesHiddenFieldName);

	private string ResolvedValueString => GetInputFormHiddenFieldValue(ResolvedDefaultValuesHiddenFieldName);

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(StringResourceManager.GetString(LocStringId.Filters_AdvancedFilterOptionsCategoryLabel));
		controlCollection.Add(new ControlWidthEditor());
		controlCollection.Add(new RequireSelectionEditor());
	}

	protected virtual FilterValuePair[] GetEffectiveDefaultValuePairs()
	{
		string[] externalValues = base.GetExternalValues();
		FilterValuePair[] resolvedPairs;
		if (externalValues == null || externalValues.Length == 0)
		{
			resolvedPairs = null;
		}
		else if (!ShouldResolveOnServer)
		{
			resolvedPairs = ((string.IsNullOrEmpty(ResolvedValueString) || !(ResolvedValueString != "%INVALID%") || !(FilterValues.ValuesToString(externalValues) == OldDefaultValues)) ? FilterValues.ValuesToPairs(ExternalValuesToFilterValues(externalValues)) : FilterValues.StringToPairs(SPHttpUtility.UrlKeyValueDecode(ResolvedValueString)));
		}
		else
		{
			serverSideResolution = ResolveExternalValues(externalValues, out resolvedPairs);
		}
		if (resolvedPairs != null && resolvedPairs.Length > 1 && !AllowMultipleValues)
		{
			resolvedPairs = new FilterValuePair[1] { resolvedPairs[0] };
		}
		return resolvedPairs;
	}

	protected void EnsureDefaultPickerValues(ICollection<FilterValuePair> selectedItems)
	{
		if (selectedItems.Count != 0 || !base.ShouldUseDefaultValues)
		{
			return;
		}
		selectedDefaultValues = true;
		FilterValuePair[] effectiveDefaultValuePairs = GetEffectiveDefaultValuePairs();
		if (effectiveDefaultValuePairs != null && effectiveDefaultValuePairs.Length != 0)
		{
			FilterValuePair[] array = effectiveDefaultValuePairs;
			foreach (FilterValuePair item in array)
			{
				selectedItems.Add(item);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		((WebPart)this).RenderWebPart(output);
		if (FilterConfigured)
		{
			RenderState(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		string text = ((Control)(object)this).ClientID + "_DefaultValueValidatorClient";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			string text2 = "\r\n// returns true if arg is a special value and false otherwise\r\nfunction " + TrySetValuesMessageScript + "(arg)\r\n{\r\n    var errorTd = document.getElementById('" + DefaultValueMessageControlId + "');\r\n    var errorTable = null;\r\n    \r\n    if(errorTd != null)\r\n    {\r\n        var errorTable = errorTd.parentNode;\r\n        while(errorTable.tagName.toUpperCase() != 'TABLE')\r\n        {\r\n            errorTable = errorTable.parentNode;\r\n        }\r\n    }\r\n\r\n    if(arg == '%DEFER%')\r\n    {\r\n        if(errorTable != null) errorTable.style.display = 'none';\r\n    }\r\n    else\r\n    {\r\n        var message = arg == '%INVALID%' ? '" + WCUtil.EcmaText(LocStringId.UserInputFilter_InvalidDefaultValuesError) + "' :\r\n                      null;\r\n\r\n        if(message == null) return false;\r\n\r\n        if(errorTable != null)\r\n        {\r\n            errorTd.innerText = message;\r\n            errorTable.style.display = '';\r\n        }\r\n    }\r\n    \r\n    return true;\r\n}\r\n\r\nfunction " + ClientCallBackScriptName + "(arg,ctx)\r\n{\r\n    var lroDiv = document.getElementById('" + ValidatingDefaultValueMessageControlId + "');\r\n    if (lroDiv != null)\r\n    {\r\n        lroDiv.style.display = 'none';\r\n    }\r\n\r\n    if(arg == '%DEFER%') return;\r\n\r\n    var resolvedDefaultElem = document.getElementById('" + ResolvedDefaultValuesHiddenFieldName + "');\r\n    if (resolvedDefaultElem != null) resolvedDefaultElem.value = arg;\r\n\r\n    var config = document.getElementById('" + ConfigurationHiddenFieldName + "');\r\n    var oldConfig = document.getElementById('" + OldConfigurationHiddenFieldName + "');\r\n    if (config != null && oldConfig != null)\r\n    {\r\n        oldConfig.value = config.value;\r\n    }\r\n\r\n    var defaultElem = document.getElementById('" + DefaultValuesHiddenFieldName + "');\r\n    var oldDefaultElem = document.getElementById('" + OldDefaultValuesHiddenFieldName + "');\r\n    if (defaultElem != null && oldDefaultElem != null)\r\n    {\r\n        oldDefaultElem.value = defaultElem.value;\r\n    }\r\n\r\n    if(!" + TrySetValuesMessageScript + "(arg))\r\n    {\r\n        " + UpdateSelectedValuesScript + "(arg);\r\n    }\r\n}\r\n\r\nfunction " + ServerCallBackScriptName + "()\r\n{    \r\n    function getElementValue(id)\r\n    {\r\n        var elem = document.getElementById(id);\r\n        return elem == null ? null : elem.value;\r\n    }\r\n\r\n    var config     = getElementValue('" + ConfigurationHiddenFieldName + "');\r\n    var oldConfig  = getElementValue('" + OldConfigurationHiddenFieldName + "');\r\n    var defaultVal = getElementValue('" + DefaultValuesHiddenFieldName + "');\r\n    var oldDefault = getElementValue('" + OldDefaultValuesHiddenFieldName + "');\r\n    var resolved   = getElementValue('" + ResolvedDefaultValuesHiddenFieldName + "');\r\n\r\n    // we need resolution if we have a configuration and either we have a valid\r\n    // default value that's different from the previous default value or the\r\n    // configuration has changed and we had an old default value that might be\r\n    // affected by the configuration change\r\n    var needsResolution = config != null &&\r\n                          (defaultVal != null && defaultVal != '' && oldDefault != defaultVal ||\r\n                           oldConfig != config && oldDefault != null && oldDefault != '');\r\n\r\n    if(needsResolution)\r\n    {\r\n        var lroDiv = document.getElementById('" + ValidatingDefaultValueMessageControlId + "');\r\n        if(lroDiv != null)\r\n        {\r\n            lroDiv.style.display = '';\r\n        }\r\n\r\n        " + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "", ClientCallBackScriptName, "", useAsync: true) + ";\r\n    }\r\n    else\r\n    {\r\n        " + TrySetValuesMessageScript + "(resolved);\r\n    }\r\n}";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, text2);
		}
		base.OnLoad(e);
	}

	protected void RenderState(HtmlTextWriter writer)
	{
		if (writer != null && FilterConfigured)
		{
			if (!serverSideResolution.HasValue)
			{
				string text = ((Control)(object)this).ClientID + "_DefaultValueValidatorServer";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text, ServerCallBackScriptName + "();");
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ValidatingDefaultValueMessageControlId);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPBody");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Color, "gray");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.Write(StringResourceManager.GetString(LocStringId.UserInputFilter_ResolvingDefaultValues));
			writer.RenderEndTag();
			string text2 = null;
			if (serverSideResolution.HasValue)
			{
				text2 = ((serverSideResolution.Value == ResolutionResult.InvalidValue) ? WCUtil.Text(LocStringId.UserInputFilter_InvalidDefaultValuesError) : null);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPBody");
			writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingTop, "0px");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			if (text2 == null)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "4px");
			writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "4px");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Src, "/_layouts/images/FilterWarning.gif");
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, WCUtil.Text(LocStringId.MessagePanel_Warning));
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Id, DefaultValueMessageControlId);
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "4px");
			writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "4px");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (text2 != null)
			{
				writer.Write(text2);
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			SerializeState(writer);
		}
	}

	protected virtual ResolutionResult GetResolutionValueProvider(out ResolutionValueProvider provider)
	{
		provider = null;
		return ResolutionResult.Error;
	}

	protected virtual void SerializeState(HtmlTextWriter writer)
	{
		RenderHiddenInputTag(writer, OldDefaultValuesHiddenFieldName, OldDefaultValues);
		RenderHiddenInputTag(writer, OldConfigurationHiddenFieldName, OldConfiguration);
		RenderHiddenInputTag(writer, ConfigurationHiddenFieldName, SerializeConfiguration());
		string[] array = (selectedDefaultValues ? GetExternalValues() : null);
		if (array == null || array.Length == 0)
		{
			RenderHiddenInputTag(writer, DefaultValuesHiddenFieldName, string.Empty);
			RenderHiddenInputTag(writer, ResolvedDefaultValuesHiddenFieldName, string.Empty);
		}
		else
		{
			RenderHiddenInputTag(writer, DefaultValuesHiddenFieldName, FilterValues.ValuesToString(array));
			RenderHiddenInputTag(writer, ResolvedDefaultValuesHiddenFieldName, ResolvedValueString);
		}
	}

	protected virtual string SerializeConfiguration()
	{
		return string.Empty;
	}

	private string GetInputFormHiddenFieldValue(string name)
	{
		string text = ((base.WebPartManager == null) ? null : SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, name, (SPRequestParameterSource)1));
		if (text == null)
		{
			return string.Empty;
		}
		return HttpEncodingUtility.HtmlAttributeDecode(text);
	}

	private static void RenderHiddenInputTag(HtmlTextWriter writer, string name, string value)
	{
		if (writer != null && name != null && value != null)
		{
			string format = "<input name=\"{0}\" id=\"{0}\" value=\"{1}\" type=\"hidden\"/>";
			writer.Write(string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				name,
				HttpEncodingUtility.HtmlAttributeEncode(value)
			}));
		}
	}

	protected virtual ResolutionResult ResolveExternalValues(string[] externalValues, out FilterValuePair[] resolvedPairs)
	{
		resolvedPairs = null;
		ResolutionValueProvider provider;
		ResolutionResult resolutionValueProvider = GetResolutionValueProvider(out provider);
		if (resolutionValueProvider != ResolutionResult.Success)
		{
			return resolutionValueProvider;
		}
		if (provider == null)
		{
			return ResolutionResult.Error;
		}
		FilterValuePair[] array = new FilterValuePair[externalValues.Length];
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value = externalValues[i];
			}
			bool[] array2 = new bool[array.Length];
			int num = 0;
			string value;
			string description;
			while (num < array.Length && provider(out value, out description))
			{
				for (int j = 0; j < array.Length; j++)
				{
					if (string.Equals(value, array[j].Value, StringComparison.Ordinal))
					{
						if (!array2[j])
						{
							array[j].Description = description;
							array2[j] = true;
							num++;
						}
						break;
					}
				}
			}
			if (num == array.Length)
			{
				resolvedPairs = array;
				return ResolutionResult.Success;
			}
			return ResolutionResult.InvalidValue;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		if (!FilterConfigured)
		{
			return "%DEFER%";
		}
		string[] externalValues = GetExternalValues();
		if (externalValues == null || externalValues.Length == 0)
		{
			return "";
		}
		if (!AllowEmptyValue)
		{
			string[] array = externalValues;
			foreach (string text in array)
			{
				if (text == null)
				{
					return "%INVALID%";
				}
			}
		}
		FilterValuePair[] resolvedPairs;
		switch (ResolveExternalValues(externalValues, out resolvedPairs))
		{
		case ResolutionResult.InvalidValue:
			return "%INVALID%";
		default:
			return "%DEFER%";
		case ResolutionResult.Success:
			if (resolvedPairs != null)
			{
				return SPHttpUtility.UrlKeyValueEncode(FilterValues.PairsToString(resolvedPairs));
			}
			return "%INVALID%";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
	}
}
