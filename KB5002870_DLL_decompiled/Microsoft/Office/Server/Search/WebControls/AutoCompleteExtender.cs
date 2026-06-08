using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ScriptDescriptorComponentType("AjaxControlToolkit.AutoCompleteBehavior")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[TargetControlType(typeof(TextBox))]
public sealed class AutoCompleteExtender : ExtenderControlBase
{
	[ClientPropertyName("minimumPrefixLength")]
	[DefaultValue(3)]
	[ExtenderControlProperty]
	public int MinimumPrefixLength
	{
		get
		{
			return GetPropertyValue("MinimumPrefixLength", 3);
		}
		set
		{
			SetPropertyValue("MinimumPrefixLength", value);
		}
	}

	[ClientPropertyName("completionInterval")]
	[DefaultValue(1000)]
	[ExtenderControlProperty]
	public int CompletionInterval
	{
		get
		{
			return GetPropertyValue("CompletionInterval", 1000);
		}
		set
		{
			SetPropertyValue("CompletionInterval", value);
		}
	}

	[ClientPropertyName("completionSetCount")]
	[CompatibilityLevel(14)]
	[DefaultValue(10)]
	[ExtenderControlProperty]
	[Obsolete("This property is obsolete and deprecated.")]
	public int CompletionSetCount
	{
		get
		{
			return GetPropertyValue("CompletionSetCount", 10);
		}
		set
		{
			SetPropertyValue("CompletionSetCount", value);
		}
	}

	[ClientPropertyName("queryCount")]
	[CompatibilityLevel(15)]
	[DefaultValue(5)]
	[ExtenderControlProperty]
	public int QueryCount
	{
		get
		{
			return GetPropertyValue("QueryCount", 5);
		}
		set
		{
			SetPropertyValue("QueryCount", value);
		}
	}

	[ClientPropertyName("personalResultCount")]
	[CompatibilityLevel(15)]
	[DefaultValue(3)]
	[ExtenderControlProperty]
	public int PersonalResultCount
	{
		get
		{
			return GetPropertyValue("PersonalResultCount", 3);
		}
		set
		{
			SetPropertyValue("PersonalResultCount", value);
		}
	}

	[ClientPropertyName("showPeopleNameSuggestions")]
	[CompatibilityLevel(15)]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	public bool ShowPeopleNameSuggestions
	{
		get
		{
			return GetPropertyValue("ShowPeopleNameSuggestions", nullValue: false);
		}
		set
		{
			SetPropertyValue("ShowPeopleNameSuggestions", value);
		}
	}

	[ClientPropertyName("offsetTop")]
	[CompatibilityLevel(15)]
	[DefaultValue(0)]
	[ExtenderControlProperty]
	public int OffsetTop
	{
		get
		{
			return GetPropertyValue("OffsetTop", 0);
		}
		set
		{
			SetPropertyValue("OffsetTop", value);
		}
	}

	[ClientPropertyName("offsetLeft")]
	[CompatibilityLevel(15)]
	[DefaultValue(0)]
	[ExtenderControlProperty]
	public int OffsetLeft
	{
		get
		{
			return GetPropertyValue("OffsetLeft", 0);
		}
		set
		{
			SetPropertyValue("OffsetLeft", value);
		}
	}

	[ClientPropertyName("offsetWidth")]
	[CompatibilityLevel(15)]
	[DefaultValue(0)]
	[ExtenderControlProperty]
	public int OffsetWidth
	{
		get
		{
			return GetPropertyValue("OffsetWidth", 0);
		}
		set
		{
			SetPropertyValue("OffsetWidth", value);
		}
	}

	[ClientPropertyName("personalResultTitleSingular")]
	[CompatibilityLevel(15)]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string PersonalResultTitleSingular
	{
		get
		{
			return GetPropertyValue("PersonalResultTitleSingular", string.Empty);
		}
		set
		{
			SetPropertyValue("PersonalResultTitleSingular", value);
		}
	}

	[ClientPropertyName("personalResultTitlePlural")]
	[CompatibilityLevel(15)]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string PersonalResultTitlePlural
	{
		get
		{
			return GetPropertyValue("PersonalResultTitlePlural", string.Empty);
		}
		set
		{
			SetPropertyValue("PersonalResultTitlePlural", value);
		}
	}

	[ClientPropertyName("completionListElementID")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[IDReferenceProperty(typeof(WebControl))]
	public string CompletionListElementID
	{
		get
		{
			return GetPropertyValue("CompletionListElementID", string.Empty);
		}
		set
		{
			SetPropertyValue("CompletionListElementID", value);
		}
	}

	[ClientPropertyName("serviceMethod")]
	[CompatibilityLevel(14)]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Obsolete("This property is obsolete and deprecated.")]
	public string ServiceMethod
	{
		get
		{
			return GetPropertyValue("ServiceMethod", string.Empty);
		}
		set
		{
			SetPropertyValue("ServiceMethod", value);
		}
	}

	[ClientPropertyName("servicePath")]
	[CompatibilityLevel(14)]
	[ExtenderControlProperty]
	[Obsolete("This property is obsolete and deprecated.")]
	[TypeConverter(typeof(ServicePathConverter))]
	[UrlProperty]
	public string ServicePath
	{
		get
		{
			return GetPropertyValue("ServicePath", string.Empty);
		}
		set
		{
			SetPropertyValue("ServicePath", value);
		}
	}

	[ClientPropertyName("contextKey")]
	[CompatibilityLevel(14)]
	[DefaultValue(null)]
	[ExtenderControlProperty]
	[Obsolete("This property is obsolete and deprecated.")]
	public string ContextKey
	{
		get
		{
			return GetPropertyValue<string>("ContextKey", null);
		}
		set
		{
			SetPropertyValue("ContextKey", value);
			UseContextKey = true;
		}
	}

	[ClientPropertyName("useContextKey")]
	[CompatibilityLevel(14)]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Obsolete("This property is obsolete and deprecated.")]
	public bool UseContextKey
	{
		get
		{
			return GetPropertyValue("UseContextKey", nullValue: false);
		}
		set
		{
			SetPropertyValue("UseContextKey", value);
		}
	}

	[ClientPropertyName("serviceIsSearchQuery")]
	[CompatibilityLevel(14)]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Obsolete("This property is obsolete and deprecated.")]
	public bool ServiceIsSearchQuery
	{
		get
		{
			return GetPropertyValue("ServiceIsSearchQuery", nullValue: false);
		}
		set
		{
			SetPropertyValue("ServiceIsSearchQuery", value);
		}
	}

	[ClientPropertyName("enterKeyDownScript")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string EnterKeyDownScript
	{
		get
		{
			return GetPropertyValue("EnterKeyDownScript", "");
		}
		set
		{
			SetPropertyValue("EnterKeyDownScript", value);
		}
	}

	[ClientPropertyName("completionListCssClass")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string CompletionListCssClass
	{
		get
		{
			return GetPropertyValue("CompletionListCssClass", "");
		}
		set
		{
			SetPropertyValue("CompletionListCssClass", value);
		}
	}

	[ClientPropertyName("completionListItemCssClass")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string CompletionListItemCssClass
	{
		get
		{
			return GetPropertyValue("CompletionListItemCssClass", "");
		}
		set
		{
			SetPropertyValue("CompletionListItemCssClass", value);
		}
	}

	[ClientPropertyName("personalResultTitleCssClass")]
	[CompatibilityLevel(15)]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string PersonalResultTitleCssClass
	{
		get
		{
			return GetPropertyValue("PersonalResultTitleCssClass", string.Empty);
		}
		set
		{
			SetPropertyValue("PersonalResultTitleCssClass", value);
		}
	}

	[ClientPropertyName("hrCssClass")]
	[CompatibilityLevel(15)]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string HrCssClass
	{
		get
		{
			return GetPropertyValue("HrCssClass", string.Empty);
		}
		set
		{
			SetPropertyValue("HrCssClass", value);
		}
	}

	[ClientPropertyName("highlightedItemCssClass")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string CompletionListHighlightedItemCssClass
	{
		get
		{
			return GetPropertyValue("CompletionListHighlightedItemCssClass", "");
		}
		set
		{
			SetPropertyValue("CompletionListHighlightedItemCssClass", value);
		}
	}

	[ClientPropertyName("enableCaching")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	public bool EnableCaching
	{
		get
		{
			return GetPropertyValue("EnableCaching", nullValue: true);
		}
		set
		{
			SetPropertyValue("EnableCaching", value);
		}
	}

	[ClientPropertyName("firstRowSelected")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	public bool FirstRowSelected
	{
		get
		{
			return GetPropertyValue("FirstRowSelected", nullValue: false);
		}
		set
		{
			SetPropertyValue("FirstRowSelected", value);
		}
	}

	[ClientPropertyName("sourceId")]
	[CompatibilityLevel(15)]
	[DefaultValue("")]
	[ExtenderControlProperty]
	public string SourceId
	{
		get
		{
			return GetPropertyValue("SourceId", string.Empty);
		}
		set
		{
			SetPropertyValue("SourceId", value);
		}
	}

	[ClientPropertyName("populating")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientPopulating
	{
		get
		{
			return GetPropertyValue("OnClientPopulating", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientPopulating", value);
		}
	}

	[ClientPropertyName("populated")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientPopulated
	{
		get
		{
			return GetPropertyValue("OnClientPopulated", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientPopulated", value);
		}
	}

	[ClientPropertyName("showing")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientShowing
	{
		get
		{
			return GetPropertyValue("OnClientShowing", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientShowing", value);
		}
	}

	[ClientPropertyName("shown")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientShown
	{
		get
		{
			return GetPropertyValue("OnClientShown", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientShown", value);
		}
	}

	[ClientPropertyName("hiding")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientHiding
	{
		get
		{
			return GetPropertyValue("OnClientHiding", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientHiding", value);
		}
	}

	[ClientPropertyName("hidden")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientHidden
	{
		get
		{
			return GetPropertyValue("OnClientHidden", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientHidden", value);
		}
	}

	[ClientPropertyName("itemSelected")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientItemSelected
	{
		get
		{
			return GetPropertyValue("OnClientItemSelected", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientItemSelected", value);
		}
	}

	[ClientPropertyName("itemOver")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientItemOver
	{
		get
		{
			return GetPropertyValue("OnClientItemOver", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientItemOver", value);
		}
	}

	[ClientPropertyName("itemOut")]
	[DefaultValue("")]
	[ExtenderControlEvent]
	public string OnClientItemOut
	{
		get
		{
			return GetPropertyValue("OnClientItemOut", string.Empty);
		}
		set
		{
			SetPropertyValue("OnClientItemOut", value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterScriptAfterUI(Page, "ajaxtoolkit.js", false);
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ScriptLink.RegisterScriptAfterUI(Page, "Search.ClientControls.js", false);
		}
	}

	public static string CreateAutoCompleteItem(string text, string value)
	{
		return new JavaScriptSerializer().Serialize(new Pair(text, value));
	}
}
