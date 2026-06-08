using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ScriptDescriptorComponentType("Srch.TaxonomyRefinement")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:TaxonomyRefinementScriptWebPart")]
public class TaxonomyRefinementScriptWebPart : DisplayScriptWebPart, IRefinerProvider
{
	internal enum TaxonomyRefinementSortModes
	{
		Frequency,
		TermSet
	}

	private const string DefaultControlDisplayTemplateID = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Control_TaxonomyRefinement.js";

	private const string DefaultFilterDisplayTemplateID = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_TaxonomyRefinement.js";

	internal const int MAX_NUM_TERMS_IN_FILTER = 95;

	private const string FILTER2_SUFFIX = ")";

	private string taxonomyRefinerName = "";

	private bool renderCounts = true;

	internal TaxonomyRefinementSortModes _taxonomyRefinementSortMode;

	private TaxonomyRefinementNodeInfo[] _currentTaxonomyRefinementNodes = new TaxonomyRefinementNodeInfo[0];

	private string itemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_TaxonomyRefinement.js";

	private readonly string FILTER2_PREFIX = "(filter2=" + 190 + "/0";

	[ClientPropertyName("taxonomyRefinerName")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string TaxonomyRefinerName
	{
		get
		{
			if (string.IsNullOrEmpty(taxonomyRefinerName))
			{
				taxonomyRefinerName = GetDefaultTaxonomyRefinerName();
			}
			return taxonomyRefinerName;
		}
		set
		{
			taxonomyRefinerName = value;
		}
	}

	[ClientPropertyName("renderCounts")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool RenderCounts
	{
		get
		{
			return renderCounts;
		}
		set
		{
			renderCounts = value;
		}
	}

	[ClientPropertyName("sortMode")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string SortMode
	{
		get
		{
			return _taxonomyRefinementSortMode.ToString("G");
		}
		set
		{
			if (TaxonomyRefinementSortModes.TermSet.ToString("G").Equals(value))
			{
				_taxonomyRefinementSortMode = TaxonomyRefinementSortModes.TermSet;
			}
			else
			{
				_taxonomyRefinementSortMode = TaxonomyRefinementSortModes.Frequency;
			}
		}
	}

	[Browsable(false)]
	[ClientPropertyName("currentTaxonomyNodes")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ExtenderControlProperty]
	public TaxonomyRefinementNodeInfo[] CurrentTaxonomyRefinementNodes
	{
		get
		{
			return _currentTaxonomyRefinementNodes;
		}
		set
		{
			_currentTaxonomyRefinementNodes = value;
		}
	}

	[ClientPropertyName("itemTemplateId")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string ItemTemplateId
	{
		get
		{
			return itemTemplateId;
		}
		set
		{
			value = RevertSiteCollectionToken(value);
			itemTemplateId = value;
		}
	}

	internal bool BypassCBSFeatureCheck { get; set; }

	public string[] SelectedRefiners
	{
		get
		{
			if (string.IsNullOrWhiteSpace(TaxonomyRefinerName))
			{
				return new string[0];
			}
			if (CurrentTaxonomyRefinementNodes == null || CurrentTaxonomyRefinementNodes.Length == 0)
			{
				return new string[0];
			}
			StringBuilder stringBuilder = new StringBuilder(TaxonomyRefinerName);
			stringBuilder.Append(FILTER2_PREFIX);
			foreach (TaxonomyRefinementNodeInfo item in CurrentTaxonomyRefinementNodes.Take(95))
			{
				string value = item.Id.ToString("D");
				stringBuilder.Append("/GPP|#");
				stringBuilder.Append(value);
				stringBuilder.Append("/GP0|#");
				stringBuilder.Append(value);
			}
			stringBuilder.Append(")");
			if (CurrentTaxonomyRefinementNodes.Length > 95)
			{
				ULS.SendTraceTag(5301010u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "TaxonomyRefinementScriptWebPart - SelectedRefiners reached maximum number of terms added to filter2 parameter. {0} terms omitted", CurrentTaxonomyRefinementNodes.Length - 95);
			}
			string text = stringBuilder.ToString();
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(5301011u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyRefinementScriptWebPart - SelectedRefiners generated the refiner specification {0}", (text.Length <= 200) ? text : (text.Substring(0, 200) + " ... (" + (text.Length - 200) + " more chars)"));
			}
			return new string[1] { text };
		}
	}

	private static string GetDefaultTaxonomyRefinerName()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		if (SPContext.Current != null)
		{
			CatalogConnectionManager val = new CatalogConnectionManager(SPContext.Current.Site);
			List<CatalogConnectionSettings> connectedPublishingCatalogs = val.ConnectedPublishingCatalogs;
			if (connectedPublishingCatalogs != null)
			{
				foreach (CatalogConnectionSettings item in connectedPublishingCatalogs)
				{
					if (!string.IsNullOrWhiteSpace(item.CatalogTaxonomyManagedProperty))
					{
						return item.CatalogTaxonomyManagedProperty;
					}
				}
			}
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SearchPublicSitesFeatures) && !BypassCBSFeatureCheck)
		{
			ULS.SendTraceTag(1847634u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Search Driven Content feature '{0}' is no activated.", FeatureIds.SearchDrivenContent);
			throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ErrorMessage_FeatureNotActivated));
		}
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		SPUserEngagement.WriteLog("TaxonomyRefinement_ScriptWebPartOnLoad", (Dictionary<string, object>)null);
		if (string.IsNullOrEmpty(base.RenderTemplateId))
		{
			base.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Control_TaxonomyRefinement.js";
		}
		if (string.IsNullOrEmpty(itemTemplateId))
		{
			ItemTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_TaxonomyRefinement.js";
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		GenerateDataProviderMessage();
		RegisterTemplateScript(base.RenderTemplateId);
		RegisterTemplateScript(ItemTemplateId);
		GatherCurrentTaxonomyNodeChildren();
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			new TaxonomyRefinementToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	private void GatherCurrentTaxonomyNodeChildren()
	{
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		if (current.FriendlyUrlTerm != null)
		{
			NavigationTerm friendlyUrlTerm = current.FriendlyUrlTerm;
			ULS.SendTraceTag(1650689u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyRefinementScriptWebPart - Navigation Context found - {0}", ((NavigationTermSetItem)friendlyUrlTerm).Id);
			_currentTaxonomyRefinementNodes = CreateTaxonomyNodeInfos(((NavigationTermSetItem)friendlyUrlTerm).Terms);
			return;
		}
		NavigationTermSet termSetForWeb = TaxonomyNavigation.GetTermSetForWeb(SPContext.Current.Web, "CurrentNavigationTaxonomyProvider", true);
		if (termSetForWeb != null)
		{
			ULS.SendTraceTag(1360915u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyRefinementScriptWebPart - No Navigation Context found - Using root node of Current Nav");
			_currentTaxonomyRefinementNodes = CreateTaxonomyNodeInfos(((NavigationTermSetItem)termSetForWeb).Terms);
		}
		else
		{
			ULS.SendTraceTag(1360916u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyRefinementScriptWebPart - No current taxonomy navigation found for current web.");
		}
	}

	private static TaxonomyRefinementNodeInfo[] CreateTaxonomyNodeInfos(IEnumerable<NavigationTerm> terms)
	{
		TaxonomyRefinementNodeInfo[] array = (from child in terms
			where ((int)((NavigationTermSetItem)child).LinkType == 1) & !child.ExcludeFromCurrentNavigation
			select new TaxonomyRefinementNodeInfo
			{
				Id = ((NavigationTermSetItem)child).Id,
				DisplayName = ((NavigationTermSetItem)child).Title.Value,
				TopicPageUrl = ((NavigationTermSetItem)child).GetResolvedDisplayUrl()
			}).ToArray();
		ULS.SendTraceTag(5301009u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "TaxonomyRefinementScriptWebPart - CreateTaxonomyNodeInfos defined {0} TaxonomyNodeInfo instances", array.Length);
		return array;
	}

	protected override void RegisterFrameworkScript()
	{
		base.RegisterFrameworkScript();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.TaxonomyRefinement.js", false);
	}
}
