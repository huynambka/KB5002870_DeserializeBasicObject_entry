using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class LocationSelectorControl : UserControl, IPostBackEventHandler
{
	private const string ButtonClickEvent = "__ButtonClick__";

	protected CheckBox configuredLocation;

	protected Button buttonBrowseLocations;

	protected Label configuredLocationText;

	private string defaultPageCreationLocation;

	public static string LocationSelectorUrl => "LocationSelector.ascx";

	public static string SiteUrl => SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Site.ServerRelativeUrl);

	public bool ConfigureLocation
	{
		get
		{
			return configuredLocation.Checked;
		}
		set
		{
			configuredLocation.Checked = value;
		}
	}

	public bool AllowSettingUserDefault
	{
		get
		{
			return configuredLocation.Visible;
		}
		set
		{
			configuredLocation.Visible = value;
		}
	}

	public string DefaultPageCreationLocation
	{
		get
		{
			return defaultPageCreationLocation;
		}
		set
		{
			defaultPageCreationLocation = value;
			if (string.IsNullOrEmpty(ConfiguredPageCreationLocation))
			{
				ConfiguredPageCreationLocation = value;
			}
		}
	}

	public string SelectedWebUrl
	{
		get
		{
			if (base.IsPostBack)
			{
				string text = base.Request.Form["LocationID"];
				if (!string.IsNullOrEmpty(text))
				{
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(text);
					if (objectSerializer != null && objectSerializer.Type == "Area")
					{
						return objectSerializer.Web.Url;
					}
					ULS.SendTraceTag(913273964u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "LocationSelector.ascx: no object or wrong type for ID {0}", text);
				}
				else
				{
					ULS.SendTraceTag(913273965u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "LocationSelector.ascx: empty location ID on postback");
				}
			}
			return string.Empty;
		}
	}

	public string ConfiguredPageCreationLocation
	{
		get
		{
			if (base.IsPostBack)
			{
				string selectedWebUrl = SelectedWebUrl;
				if (!string.IsNullOrEmpty(selectedWebUrl))
				{
					return selectedWebUrl;
				}
			}
			if (configuredLocationText != null)
			{
				return configuredLocationText.Text;
			}
			return string.Empty;
		}
		set
		{
			configuredLocationText.Text = SPHttpUtility.HtmlEncode(value);
		}
	}

	public bool Enabled
	{
		get
		{
			return buttonBrowseLocations.Enabled;
		}
		set
		{
			buttonBrowseLocations.Enabled = value;
			configuredLocationText.Enabled = value;
		}
	}

	protected void ButtonBrowseLocationsClick(object sender, EventArgs e)
	{
		string selectedWebUrl = SelectedWebUrl;
		if (!string.IsNullOrEmpty(selectedWebUrl))
		{
			configuredLocationText.Text = SPHttpUtility.HtmlEncode(selectedWebUrl);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		AllowSettingUserDefault = false;
		base.OnLoad(e);
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "__ButtonClick__");
		buttonBrowseLocations.Attributes.Add("onclick", "return ShowLocationPickerOnBrowseClick('" + SiteUrl + "');");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(LocationSelectorControl), "ShowLocationPickerOnBrowseClick", "function ShowLocationPickerOnBrowseClick(siteUrl)\r\n            {\r\n                var callback = function(arr)\r\n                {\r\n                    if (arr != null)\r\n                    {\r\n                        // arr[0] contains the ObjectSerializerId\r\n                        var isValid = ValidateLocationTarget(arr[0]);\r\n                       if(isValid) " + postBackEventReference + ";\r\n                    }\r\n                };\r\n                LaunchPickerTreeDialog('LocationSelectorTitle','LocationSelectorText','websOnly','',siteUrl,'','{" + FeatureIds.Publishing.ToString() + "}','ErrorTargetLocationHasNoPagesList','/_layouts/images/generic.gif','', callback, '', ''); return false;\r\n               \r\n            }");
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "__ButtonClick__")
		{
			ButtonBrowseLocationsClick(this, new EventArgs());
		}
	}
}
