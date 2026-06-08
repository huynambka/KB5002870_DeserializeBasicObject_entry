using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryStringFilterWebPart : ContextFilterWebPart
{
	private string queryStringParameter;

	private string defaultValue = string.Empty;

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string QueryStringParameterName
	{
		get
		{
			if (queryStringParameter != null)
			{
				return queryStringParameter;
			}
			return string.Empty;
		}
		set
		{
			queryStringParameter = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources(Category = "Filters_AdvancedFilterOptionsCategoryLabel", Name = "Filters_DefaultValueLabel")]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DefaultValue
	{
		get
		{
			return defaultValue;
		}
		set
		{
			defaultValue = value;
		}
	}

	public override bool FilterConfigured
	{
		get
		{
			if (!string.IsNullOrEmpty(QueryStringParameterName))
			{
				return base.FilterConfigured;
			}
			return false;
		}
	}

	protected override string DesignTimeHtml => WCUtil.Text(false, LocStringId.QueryStringFilterWebPart_EditModeMessage, QueryStringParameterName);

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		controlCollection.Add(new QueryStringParameterNameEditor());
		FilterPropertyEditorControl<QueryStringFilterWebPart> child = new FilterPropertyEditorControl<QueryStringFilterWebPart>(LocStringId.Filters_DefaultValueLabel, new TextPropertyEditor<QueryStringFilterWebPart>("DefaultValue", "QS_default"));
		controlCollection.Add(child);
	}

	protected override string[] GetRawFilterValues()
	{
		string[] array = ((Control)(object)this).Context.Request.QueryString.GetValues(QueryStringParameterName);
		if (array == null || array.Length == 0)
		{
			array = (string.IsNullOrEmpty(DefaultValue) ? null : new string[1] { DefaultValue });
		}
		return array;
	}
}
