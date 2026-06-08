using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserContextFilterWebPart : ContextFilterWebPart
{
	private UserContextFilterValueKind valueKind;

	private string profilePropertyName;

	private string prefixText;

	private string suffixText;

	private bool? cachedAllowMultipleValues;

	public override bool AllowAllValue
	{
		get
		{
			if (ValueKind != UserContextFilterValueKind.UserName)
			{
				return base.AllowAllValue;
			}
			return false;
		}
	}

	public override bool AllowEmptyValue
	{
		get
		{
			if (ValueKind != UserContextFilterValueKind.UserName)
			{
				return base.AllowEmptyValue;
			}
			return false;
		}
	}

	public override bool AllowMultipleValues
	{
		get
		{
			if (ValueKind == UserContextFilterValueKind.UserName || string.IsNullOrEmpty(ProfilePropertyName) || !base.AllowMultipleValues || !UserProfileManager.IsAvailable(SPServiceContext.Current))
			{
				return false;
			}
			if (!cachedAllowMultipleValues.HasValue)
			{
				ProfileSubtypePropertyManager defaultProfileSubtypeProperties = ProfileLoader.GetProfileLoader().GetUserProfileManager().DefaultProfileSubtypeProperties;
				cachedAllowMultipleValues = defaultProfileSubtypeProperties.GetPropertyByName(ProfilePropertyName)?.CoreProperty.IsMultivalued ?? false;
			}
			return cachedAllowMultipleValues.Value;
		}
	}

	[DefaultValue(UserContextFilterValueKind.UserName)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public UserContextFilterValueKind ValueKind
	{
		get
		{
			return valueKind;
		}
		set
		{
			valueKind = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PrefixText
	{
		get
		{
			if (!string.IsNullOrEmpty(prefixText))
			{
				return prefixText;
			}
			return string.Empty;
		}
		set
		{
			prefixText = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SuffixText
	{
		get
		{
			if (!string.IsNullOrEmpty(suffixText))
			{
				return suffixText;
			}
			return string.Empty;
		}
		set
		{
			suffixText = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ProfilePropertyName
	{
		get
		{
			if (!string.IsNullOrEmpty(profilePropertyName))
			{
				return profilePropertyName;
			}
			return string.Empty;
		}
		set
		{
			if (value != profilePropertyName)
			{
				profilePropertyName = value;
				cachedAllowMultipleValues = null;
			}
		}
	}

	public override bool FilterConfigured
	{
		get
		{
			if (valueKind == UserContextFilterValueKind.UserName || !string.IsNullOrEmpty(profilePropertyName))
			{
				return base.FilterConfigured;
			}
			return false;
		}
	}

	protected override string DesignTimeHtml
	{
		get
		{
			if (valueKind == UserContextFilterValueKind.UserName)
			{
				return WCUtil.Text(htmlEncode: false, LocStringId.Filters_UserContextUsernameDesignTimeText);
			}
			if (UserProfileManager.IsAvailable(SPServiceContext.Current))
			{
				ProfileSubtypeProperty propertyByName = ProfileLoader.GetProfileLoader().GetUserProfileManager().DefaultProfileSubtypeProperties.GetPropertyByName(profilePropertyName);
				if (propertyByName != null)
				{
					return WCUtil.Text(false, LocStringId.Filters_UserContextProfileDesignTimeTextFormat, propertyByName.DisplayName);
				}
				ULS.SendTraceTag(962753142u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The Current User filter named '{0}' attempted to access a user profile field called '{1}', which does not exist. Perhaps the field was removed?", base.FilterName, profilePropertyName);
				base.MessagePanel.AddMessage(MessageKind.Error, htmlEncode: false, WCUtil.Text(LocStringId.Filter_FieldPossiblyRemoved, profilePropertyName));
				return WCUtil.Text(false, LocStringId.Filters_UserContextProfileDesignTimeTextFormat, WCUtil.Text(htmlEncode: false, LocStringId.Filter_RemovedField));
			}
			ULS.SendTraceTag(1647934004u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The Current User filter named '{0}' attempted to access a user profile field called '{1}', but the User Profile Service is not available.", base.FilterName, profilePropertyName);
			base.MessagePanel.AddMessage(MessageKind.Error, htmlEncode: false, WCUtil.Text(LocStringId.Filter_UserProfileUnavailable, profilePropertyName));
			return WCUtil.Text(false, LocStringId.Filters_UserContextProfileDesignTimeTextFormat, WCUtil.Text(htmlEncode: false, LocStringId.Filter_RemovedField));
		}
	}

	public UserContextFilterWebPart()
	{
		base.SendEmptyWhenNoValues = true;
		ValueKind = UserContextFilterValueKind.UserName;
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		controlCollection.Add(new ProfilePropertyEditor());
		ControlCollection controlCollection2 = customEditorPart.EnsureGrouping(StringResourceManager.GetString(LocStringId.Filters_AdvancedFilterOptionsCategoryLabel));
		FilterPropertyEditorControl<UserContextFilterWebPart> child = new FilterPropertyEditorControl<UserContextFilterWebPart>(LocStringId.UserContextFilter_PrefixText, new TextPropertyEditor<UserContextFilterWebPart>("PrefixText", "USR_prefix"));
		controlCollection2.Add(child);
		child = new FilterPropertyEditorControl<UserContextFilterWebPart>(LocStringId.UserContextFilter_SuffixText, new TextPropertyEditor<UserContextFilterWebPart>("SuffixText", "USR_suffix"));
		controlCollection2.Add(child);
	}

	protected override string[] GetRawFilterValues()
	{
		if (valueKind == UserContextFilterValueKind.UserName)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser != null)
			{
				return new string[1] { GetFormattedFilterValue(((SPPrincipal)currentUser).LoginName.ToLower(CultureInfo.CurrentUICulture)) };
			}
			return null;
		}
		List<string> list = null;
		if (!string.IsNullOrEmpty(profilePropertyName) && UserProfileManager.IsAvailable(SPServiceContext.Current))
		{
			UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
			if (userProfile != null)
			{
				UserProfileValueCollection userProfileValueCollection = userProfile[profilePropertyName];
				if (userProfileValueCollection != null)
				{
					foreach (object item in userProfileValueCollection)
					{
						string text = item?.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							if (list == null)
							{
								list = new List<string>();
							}
							list.Add(GetFormattedFilterValue(text));
						}
					}
				}
			}
		}
		return list?.ToArray();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).IsVisible = base.WebPartManager == null || ((WebPartManager)(object)base.WebPartManager).DisplayMode.AllowPageDesign;
		base.OnPreRender(e);
	}

	private string GetFormattedFilterValue(string filterValue)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(prefixText))
		{
			text += prefixText;
		}
		text += filterValue;
		if (!string.IsNullOrEmpty(suffixText))
		{
			text += suffixText;
		}
		return text;
	}
}
