using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace;

internal class DefaultSPCategories
{
	internal const string BlankCustom = "BlankCustom";

	internal const string Collaboration = "Collaboration";

	internal const string Communication = "Communication";

	internal const string Content = "Content";

	internal const string Data = "Data";

	internal const string Search = "Search";

	internal const string Tracking = "Tracking";

	internal static readonly string[] AllCategories = new string[7] { "BlankCustom", "Collaboration", "Communication", "Content", "Data", "Search", "Tracking" };

	internal static string GetLocalizedTitle(string category)
	{
		string text = null;
		switch (category)
		{
		case "BlankCustom":
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_BlankCustom");
		case "Collaboration":
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Collaboration");
		case "Communication":
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Communication");
		case "Content":
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Content");
		case "Data":
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Data");
		case "Search":
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Search");
		case "Tracking":
			return SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_DefaultCategories_Tracking");
		default:
			ULS.SendTraceTag(889372u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Category ID {0}", category);
			throw new ArgumentException("Invalid Category ID");
		}
	}
}
