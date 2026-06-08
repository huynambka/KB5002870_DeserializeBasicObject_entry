using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal class SchemaUtilities
{
	internal enum SchemaPageType
	{
		ManagedProperties,
		CrawledPropertyCategories,
		CrawledProperties,
		EditCategory,
		AddManagedProperty,
		EditManagedProperty,
		EditCrawledProperty
	}

	internal const string PropertyName = "PropertyName";

	internal const string PropertyId = "PropertyId";

	internal const string PropertyUrl = "PropertyUrl";

	internal const string Type = "Type";

	internal const string MultiValued = "MultiValued";

	internal const string Queryable = "Queryable";

	internal const string Searchable = "Searchable";

	internal const string Retrievable = "Retrievable";

	internal const string Refinable = "Refinable";

	internal const string Sortable = "Sortable";

	internal const string SafeForAnonymous = "SafeForAnonymous";

	internal const string Mappings = "Mappings";

	internal const string Aliases = "Aliases";

	internal const string Implicit = "Implicit";

	internal const string LanguageNeutralWordBreaker = "LanguageNeutralWordBreaker";

	internal const string ExpandSegments = "ExpandSegments";

	internal const int MaxManagedPropertyNameLength = 64;

	private const string IndicatorForNo = "-";

	private const string NameNotFound = " ";

	internal static string GetAsFriendlyName(ManagedDataType type)
	{
		return type switch
		{
			ManagedDataType.Text => StringResourceManager.GetString(LocStringId.ManagedProperty_NameAndType_Type_Text_Label), 
			ManagedDataType.Integer => StringResourceManager.GetString(LocStringId.ManagedProperty_NameAndType_Type_Integer_Label), 
			ManagedDataType.Decimal => StringResourceManager.GetString(LocStringId.ManagedProperty_NameAndType_Type_Decimal_Label), 
			ManagedDataType.DateTime => StringResourceManager.GetString(LocStringId.ManagedProperty_NameAndType_Type_DateAndTime_Label), 
			ManagedDataType.YesNo => StringResourceManager.GetString(LocStringId.ManagedProperty_NameAndType_Type_YesNo_Label), 
			ManagedDataType.Binary => StringResourceManager.GetString(LocStringId.ManagedProperty_NameAndType_Type_BinaryData_Label), 
			ManagedDataType.Double => StringResourceManager.GetString(LocStringId.ManagedProperty_NameAndType_Type_Double_Label), 
			_ => throw new ArgumentException(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Exception_Schema_cs0)), 
		};
	}

	internal static string GetAsString(Mapping mapping)
	{
		return GetAsString(mapping.CrawledPropset, mapping.CrawledPropertyName);
	}

	internal static string GetAsString(CrawledProperty property)
	{
		return GetAsString(property.Propset, property.Name);
	}

	internal static string GetAsString(CrawledPropertyInfo property)
	{
		return GetAsString(property.Propset, property.Name);
	}

	private static string GetAsString(Guid propset, string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(propset.ToString("D"));
		stringBuilder.Append(';');
		stringBuilder.Append(name);
		return stringBuilder.ToString();
	}

	internal static Mapping CreateMappingFromString(string s)
	{
		DecodeProperty(s, out var propset, out var propertyName);
		Mapping mapping = new Mapping();
		mapping.CrawledPropset = propset;
		mapping.CrawledPropertyName = propertyName;
		mapping.ManagedPid = -1;
		return mapping;
	}

	internal static MappingInfo CreateMappingInfoFromString(string s)
	{
		DecodeProperty(s, out var propset, out var propertyName);
		return new MappingInfo(propset, propertyName, -1);
	}

	private static void DecodeProperty(string s, out Guid propset, out string propertyName)
	{
		int num = s.IndexOf(';');
		propset = new Guid(s.Substring(0, num));
		propertyName = s.Substring(num + 1);
	}

	internal static string CreateCrawledPropertyParameters(CrawledProperty property)
	{
		return CreateCrawledPropertyParameters(property.Name, property.Propset);
	}

	internal static string CreateCrawledPropertyParameters(CrawledPropertyInfo property)
	{
		return CreateCrawledPropertyParameters(property.Name, property.Propset);
	}

	private static string CreateCrawledPropertyParameters(string name, Guid propset)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("property=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(name));
		stringBuilder.Append("&propertyset=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(propset.ToString("D")));
		return stringBuilder.ToString();
	}

	internal static string GetAsFriendlyName(bool yesNo)
	{
		return Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(yesNo ? Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_Yes_Text : Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedPropertyList_No_Text);
	}

	internal static string GetAsFriendlyName(bool flagActive, string name)
	{
		if (flagActive)
		{
			return name switch
			{
				"MultiValued" => StringResourceManager.GetString(LocStringId.ManagedPropertyList_MultiValue_Text), 
				"Queryable" => StringResourceManager.GetString(LocStringId.ManagedPropertyList_Queryable_Text), 
				"Searchable" => StringResourceManager.GetString(LocStringId.ManagedPropertyList_Searchable_Text), 
				"Retrievable" => StringResourceManager.GetString(LocStringId.ManagedPropertyList_Retrievable_Text), 
				"Refinable" => StringResourceManager.GetString(LocStringId.ManagedPropertyList_Refinable_Text), 
				"Sortable" => StringResourceManager.GetString(LocStringId.ManagedPropertyList_Sortable_Text), 
				"SafeForAnonymous" => StringResourceManager.GetString(LocStringId.ManagedPropertyList_SafeForAnonymous_Text), 
				_ => " ", 
			};
		}
		return "-";
	}

	internal static string GetAsFriendlyName(string name, ManagedDataType type)
	{
		return FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Schema_FriendlyPropertyName_FormatText, name, GetAsFriendlyName(type));
	}

	internal static string GetAsFriendlyName(ManagedPropertyInfo property)
	{
		return FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Schema_FriendlyPropertyName_FormatText, property.Name, GetAsFriendlyName(property.ManagedType));
	}

	internal static string GetAsFriendlyName(CrawledProperty property)
	{
		return GetAsFriendlyName(property.CategoryName, property.Name, displayFullName: false);
	}

	internal static string GetAsFriendlyName(CrawledPropertyInfo property, bool displayFullName)
	{
		return GetAsFriendlyName(property.CategoryName, property.Name, displayFullName);
	}

	private static string GetAsFriendlyName(string categoryName, string propertyName, bool displayFullName)
	{
		if (displayFullName)
		{
			return propertyName;
		}
		if (int.TryParse(propertyName, NumberStyles.Integer, CultureInfo.InvariantCulture, out var _))
		{
			return FormatString(LocStringId.Schema_FriendlyNoTypePropertyName_FormatText, categoryName, propertyName);
		}
		int num = propertyName.LastIndexOf(':');
		if (num != -1 && num < propertyName.Length - 1 && propertyName.Length > 24)
		{
			return FormatString(LocStringId.Schema_FriendlyNoTypePropertyName_FormatText, categoryName, propertyName.Substring(num + 1));
		}
		return propertyName;
	}

	internal static string FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId locIdString, params object[] args)
	{
		return string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(locIdString), args);
	}

	internal static string FormatString(LocStringId locIdString, params object[] args)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(locIdString), args);
	}

	internal static void AddBreadcrumbs(BreadcrumbSection breadcrumbs, SchemaPageType page)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		if (breadcrumbs == null)
		{
			return;
		}
		Breadcrumb val = new Breadcrumb();
		val.Label = SPHttpUtility.HtmlEncode(SPContext.Current.Web.Title);
		val.NavigateUrl = SPContext.Current.Web.Url;
		Breadcrumb child = val;
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)child);
		Breadcrumb val2 = new Breadcrumb();
		val2.Label = SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo(LocStringId.applications_pagetitle, CultureInfo.CurrentUICulture));
		val2.NavigateUrl = SPContext.Current.Site.RootWeb.Url + "/applications.aspx";
		child = val2;
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)child);
		Breadcrumb val3 = new Breadcrumb();
		val3.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSettings_SearchAdminDashboardBreadcrumb));
		val3.NavigateUrl = SPContext.Current.Site.RootWeb.Url + "/searchadministration.aspx";
		child = val3;
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)child);
		child = new Breadcrumb();
		if (page == SchemaPageType.ManagedProperties || page == SchemaPageType.EditManagedProperty || page == SchemaPageType.AddManagedProperty)
		{
			child.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedProperties_SearchAdminBreadcrumb));
			if (page != SchemaPageType.ManagedProperties)
			{
				child.NavigateUrl = "listmanagedproperties.aspx";
				((Control)(object)breadcrumbs).Controls.Add((Control)(object)child);
				Breadcrumb val4 = new Breadcrumb();
				val4.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString((page == SchemaPageType.AddManagedProperty) ? Microsoft.SharePoint.Portal.WebControls.LocStringId.AddManagedProperty_SearchAdminBreadcrumb : Microsoft.SharePoint.Portal.WebControls.LocStringId.EditManagedProperty_SearchAdminBreadcrumb));
				child = val4;
			}
		}
		else
		{
			child.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledPropertyCategories_SearchAdminBreadcrumb));
			if (page != SchemaPageType.CrawledPropertyCategories)
			{
				child.NavigateUrl = "listcrawledproperties.aspx";
				((Control)(object)breadcrumbs).Controls.Add((Control)(object)child);
				Breadcrumb val5 = new Breadcrumb();
				val5.Label = SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(page switch
				{
					SchemaPageType.EditCategory => Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCategory_SearchAdminBreadcrumb, 
					SchemaPageType.CrawledProperties => Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledProperties_SearchAdminBreadcrumb, 
					_ => Microsoft.SharePoint.Portal.WebControls.LocStringId.EditCrawledProperty_SearchAdminBreadcrumb, 
				}));
				child = val5;
			}
		}
		((Control)(object)breadcrumbs).Controls.Add((Control)(object)child);
	}

	internal static string GetValidManagedPropertyName(string name)
	{
		if (name.Length <= 64)
		{
			return name;
		}
		return name.Remove(64);
	}
}
