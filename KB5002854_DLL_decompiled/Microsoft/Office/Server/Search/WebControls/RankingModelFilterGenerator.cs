using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RankingModelFilterGenerator : RefinementFilterGenerator
{
	private const string _FilterType = "Microsoft.Office.Server.Search.WebControls.RankingModelFilterGenerator";

	public new static string FilterType => "Microsoft.Office.Server.Search.WebControls.RankingModelFilterGenerator";

	public RankingModelFilterGenerator()
	{
	}

	public RankingModelFilterGenerator(RefinementManager parentRefMngr, List<FilterCategory> filterCategories)
	{
		base.ParentRefinementManager = parentRefMngr;
		SetRelevantFilterCategories(filterCategories, FilterType);
	}

	public override List<XmlElement> GetRefinement(Dictionary<string, Dictionary<string, RefinementDataElement>> refinedData, XmlDocument filterXml, int maxFilterCats)
	{
		if (!_IsInitialized)
		{
			ULS.SendTraceTag(1684943207u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "This generator hasn't yet been initialized with filter categories info.");
			return null;
		}
		if (filterXml == null)
		{
			ULS.SendTraceTag(1684943208u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "The refinement filter XML document, which stores the resulting filters, is null.");
			return null;
		}
		if (refinedData == null)
		{
			ULS.SendTraceTag(1684943209u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Trying to get refinement filters while there is no refinement data available yet.");
			return null;
		}
		SearchFeaturesUtility.ConfirmNotNull(base.ParentRefinementManager, "ParentRefinementManager");
		SearchFeaturesUtility.ConfirmNotNull(base.ParentRefinementManager.ParentWebPart, "ParentRefinementManager.ParentWebPart");
		SearchFeaturesUtility.ConfirmNotNull(base.ParentRefinementManager.Location, "ParentRefinementManager.Location");
		RankingModel currentRankingModel = SearchCommon.GetCurrentRankingModel(((Control)(object)base.ParentRefinementManager.ParentWebPart).Page, base.ParentRefinementManager.ParentWebPart.QueryNumber);
		if (currentRankingModel == RankingModel.MainPeople && base.ParentRefinementManager.Location.ReturnedResults < 1)
		{
			return null;
		}
		string rawUrl = HttpContext.Current.Request.RawUrl;
		IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split('?')[0]);
		urlBuilder.CopyAllParams();
		urlBuilder.RemoveParam(SearchCommon.m_csQIStartAtArr[(int)base.ParentRefinementManager.QueryNumber]);
		List<XmlElement> list = new List<XmlElement>();
		if (_Categories != null)
		{
			foreach (FilterCategory category in _Categories)
			{
				if (category != null && string.Compare(FilterType, category.FilterType, StringComparison.Ordinal) == 0)
				{
					list.Add(GetRankingModelFilterCategory(filterXml, category, currentRankingModel, urlBuilder));
				}
			}
		}
		return list;
	}

	private XmlElement GetRankingModelFilterCategory(XmlDocument filterXml, FilterCategory fc, RankingModel selectedRankingModel, IUrlBuilder urlbld)
	{
		XmlElement xmlElement = filterXml.CreateElement("FilterCategory");
		xmlElement.SetAttribute("Id", fc.Id);
		xmlElement.SetAttribute("ConfigId", fc.Id);
		xmlElement.SetAttribute("Type", fc.FilterType);
		xmlElement.SetAttribute("DisplayName", RefinementFilterGenerator.TruncatedString(fc.Title, base.NumberOfCharsToDisplay));
		xmlElement.SetAttribute("ManagedProperty", fc.MappedProperty);
		XmlElement xmlElement2 = filterXml.CreateElement("Filters");
		xmlElement.AppendChild(xmlElement2);
		string text = null;
		string text2 = null;
		PeopleSortBy currentPeopleSortBy = SearchCommon.GetCurrentPeopleSortBy(((Control)(object)base.ParentRefinementManager.ParentWebPart).Page, base.ParentRefinementManager.ParentWebPart.QueryNumber);
		string val = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
		string val2 = "0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53";
		string val3 = "C8BDD081-7379-4c71-AAC8-61B6AA6E25A6";
		if (currentPeopleSortBy == PeopleSortBy.SocialDistance)
		{
			urlbld.RemoveParam(SearchCommon.m_csQIViewArr[(int)base.ParentRefinementManager.QueryNumber]);
			val = "4790B250-E2AF-4E4A-8136-600739EE3163";
			val2 = "5DF7BA10-55D6-4da1-B55F-896F7BCB486B";
			val3 = "02B657FE-924F-4b2b-BB91-4A12BAF9929A";
		}
		urlbld.SetParam(SearchCommon.m_csQIRankingModelIDArr[(int)base.ParentRefinementManager.QueryNumber], val);
		text = urlbld.URL;
		text2 = ((selectedRankingModel != RankingModel.MainPeople) ? "Deselected" : "Implied");
		XmlElement newChild = CreateRankingModelFilter(filterXml, StringResourceManager.GetString(LocStringId.RefinementPanel_RankingModelFilterValue_Default_Text), text, text2);
		xmlElement2.AppendChild(newChild);
		if (selectedRankingModel == RankingModel.Name)
		{
			urlbld.RemoveParam(SearchCommon.m_csQIRankingModelIDArr[(int)base.ParentRefinementManager.QueryNumber]);
			text = urlbld.URL;
			text2 = "Selected";
		}
		else
		{
			urlbld.SetParam(SearchCommon.m_csQIRankingModelIDArr[(int)base.ParentRefinementManager.QueryNumber], val2);
			text = urlbld.URL;
			text2 = "Deselected";
		}
		newChild = CreateRankingModelFilter(filterXml, StringResourceManager.GetString(LocStringId.RefinementPanel_RankingModelFilterValue_Name_Text), text, text2);
		xmlElement2.AppendChild(newChild);
		if (selectedRankingModel == RankingModel.Expertise)
		{
			urlbld.RemoveParam(SearchCommon.m_csQIRankingModelIDArr[(int)base.ParentRefinementManager.QueryNumber]);
			text = urlbld.URL;
			text2 = "Selected";
		}
		else
		{
			urlbld.SetParam(SearchCommon.m_csQIRankingModelIDArr[(int)base.ParentRefinementManager.QueryNumber], val3);
			text = urlbld.URL;
			text2 = "Deselected";
		}
		newChild = CreateRankingModelFilter(filterXml, StringResourceManager.GetString(LocStringId.RefinementPanel_RankingModelFilterValue_Expertise_Text), text, text2);
		xmlElement2.AppendChild(newChild);
		return xmlElement;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private XmlElement CreateRankingModelFilter(XmlDocument filterXml, string title, string url, string selection)
	{
		XmlElement xmlElement = filterXml.CreateElement("Filter");
		XmlElement xmlElement2 = filterXml.CreateElement("Value");
		xmlElement2.InnerText = title;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Tooltip");
		xmlElement2.InnerText = title;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Url");
		xmlElement2.InnerText = url;
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = filterXml.CreateElement("Selection");
		xmlElement2.InnerText = selection;
		xmlElement.AppendChild(xmlElement2);
		return xmlElement;
	}
}
