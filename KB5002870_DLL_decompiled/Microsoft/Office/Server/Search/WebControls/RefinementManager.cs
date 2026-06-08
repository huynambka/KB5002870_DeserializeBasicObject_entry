using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RefinementManager
{
	private QueryId _QryId;

	private Dictionary<string, RefinementFilterGenerator> _FilterGenerators = new Dictionary<string, RefinementFilterGenerator>();

	private bool _UseDefaultConfiguration = true;

	private string _FilterCategories;

	private int _DisplayedCategories = 6;

	private int _AccuracyIndex = 50;

	private int _NumberOfCharsToDisplay = 19;

	private RefinementWebPart _ParentWebPart;

	private int _TotalResults;

	private Dictionary<string, string> _RefinementProperties = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

	private Location _Location;

	private CultureInfo _DisplayCulture;

	private static readonly string SharedRefinementManagerKeySuffix = "_Shared_RefinementManager";

	private QueryManager _Qdra;

	internal List<FilterCategory> _Categories;

	private Dictionary<string, Dictionary<string, RefinementDataElement>> _RefinedData = new Dictionary<string, Dictionary<string, RefinementDataElement>>(StringComparer.InvariantCultureIgnoreCase);

	public QueryId QueryNumber
	{
		get
		{
			return _QryId;
		}
		set
		{
			_QryId = value;
		}
	}

	public Dictionary<string, RefinementFilterGenerator> FilterGenerators
	{
		get
		{
			return _FilterGenerators;
		}
		set
		{
			_FilterGenerators = value;
		}
	}

	public bool UseDefaultConfiguration
	{
		get
		{
			return _UseDefaultConfiguration;
		}
		set
		{
			_UseDefaultConfiguration = value;
		}
	}

	public string FilterCategories
	{
		get
		{
			return _FilterCategories;
		}
		set
		{
			_FilterCategories = value;
		}
	}

	public int DisplayedCategories
	{
		get
		{
			return _DisplayedCategories;
		}
		set
		{
			if (value < 0)
			{
				_DisplayedCategories = 0;
			}
			else if (_DisplayedCategories > 50)
			{
				_DisplayedCategories = 50;
			}
			else
			{
				_DisplayedCategories = value;
			}
		}
	}

	public int AccuracyIndex
	{
		get
		{
			return _AccuracyIndex;
		}
		set
		{
			if (value < 0)
			{
				_AccuracyIndex = 0;
			}
			else if (value > 500)
			{
				_AccuracyIndex = 500;
			}
			else
			{
				_AccuracyIndex = value;
			}
		}
	}

	public int NumberOfCharsToDisplay
	{
		get
		{
			return _NumberOfCharsToDisplay;
		}
		set
		{
			_NumberOfCharsToDisplay = ((value >= 0) ? value : 0);
		}
	}

	public RefinementWebPart ParentWebPart
	{
		get
		{
			return _ParentWebPart;
		}
		set
		{
			_ParentWebPart = value;
		}
	}

	public int TotalResults
	{
		get
		{
			return _TotalResults;
		}
		set
		{
			_TotalResults = value;
		}
	}

	public bool IsInitialized
	{
		get
		{
			if (_Categories != null && _Categories.Count > 0 && _RefinementProperties.Count > 0)
			{
				return _FilterGenerators.Count > 0;
			}
			return false;
		}
	}

	public StringCollection RefinementProperties
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			if (_RefinementProperties != null)
			{
				foreach (string key in _RefinementProperties.Keys)
				{
					stringCollection.Add(key);
				}
			}
			return stringCollection;
		}
	}

	public Location Location
	{
		get
		{
			return _Location;
		}
		set
		{
			_Location = value;
		}
	}

	internal IRefinableRuntime Runtime
	{
		get
		{
			if (Location == null || Location.LocationRuntime == null)
			{
				return null;
			}
			return Location.LocationRuntime as IRefinableRuntime;
		}
	}

	public CultureInfo DisplayCulture
	{
		get
		{
			if (_DisplayCulture == null)
			{
				if (HttpContext.Current != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
					SPUser spuser = null;
					if (contextWeb != null)
					{
						spuser = contextWeb.CurrentUser;
					}
					_DisplayCulture = SearchCommon.GetDisplayCulture(contextWeb, spuser);
				}
				else
				{
					_DisplayCulture = CultureInfo.CurrentCulture;
				}
			}
			return _DisplayCulture;
		}
	}

	public CultureInfo QueryCulture
	{
		get
		{
			if (Location != null)
			{
				CultureInfo requestedLanguage = Location.RequestedLanguage;
				if (!requestedLanguage.IsNeutralCulture)
				{
					return requestedLanguage;
				}
				return CultureInfo.InvariantCulture;
			}
			return CultureInfo.CurrentCulture;
		}
	}

	private RefinementManager()
	{
	}

	public static RefinementManager GetInstance(Page CurrentPage)
	{
		return GetInstance(CurrentPage, QueryId.Query1);
	}

	public static RefinementManager GetInstance(Page CurrentPage, QueryId queryId)
	{
		if (CurrentPage == null || CurrentPage.Items == null)
		{
			return null;
		}
		string key = CurrentPage.UniqueID + "_" + SharedRefinementManagerKeySuffix + "_" + queryId;
		RefinementManager refinementManager = null;
		if (CurrentPage.Items.Contains(key))
		{
			refinementManager = CurrentPage.Items[key] as RefinementManager;
		}
		if (refinementManager == null)
		{
			refinementManager = new RefinementManager();
			CurrentPage.Items[key] = refinementManager;
		}
		return refinementManager;
	}

	public void Initialize(Location location)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "RefinementManager.Initialize(Location)";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (location == null)
			{
				string text2 = $"Refinement manager requires a non-null valid location.";
				ULS.SendTraceTag(1701001070u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text2);
				throw new InvalidOperationException(text2);
			}
			if (!(location.LocationRuntime is IRefinableRuntime) && location.Config.Type != LocationType.FASTSearch)
			{
				string text3 = $"Refinement manager doesn't support this location type: {location.Config.Type.ToString()}";
				ULS.SendTraceTag(1684943210u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, text3);
				throw new InvalidOperationException(text3);
			}
			if (Location != null)
			{
				string output = string.Format("Refinement manager has been initialized with location: {0}. Skip later repeating initialization with location: {1}", (Location.Config != null && Location.Config.InternalName != null) ? Location.Config.InternalName.ToString() : "null", (location != null && location.Config != null && location.Config.InternalName != null) ? location.Config.InternalName.ToString() : "null");
				ULS.SendTraceTag(1684943211u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
				return;
			}
			Location = location;
			if (Runtime != null && Runtime.RefinementManager == null)
			{
				Runtime.RefinementManager = this;
			}
			if (UseDefaultConfiguration)
			{
				if (ParentWebPart != null)
				{
					FilterCategories = ParentWebPart.GetDefaultConfiguration(location);
				}
				else if (location.Config.Type == LocationType.FASTSearch)
				{
					FilterCategories = RefinementUtility.DefaultFASTConfiguration;
				}
				else
				{
					FilterCategories = RefinementUtility.DefaultSharePointConfiguration;
				}
				if (ParentWebPart != null)
				{
					ParentWebPart.FilterCategoriesDefinition = FilterCategories;
				}
			}
			if (_Categories == null || _Categories.Count == 0)
			{
				ConfigureCategories();
				RegisterFilterGenerators();
				PopulateRefinementProperties();
			}
			else
			{
				string output2 = $"Refinement manager has already been initialized. Skip later repeating initialization.";
				ULS.SendTraceTag(1684943212u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, output2);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public bool IsRefinedProperty(string propertyName)
	{
		return _RefinementProperties.ContainsKey(propertyName);
	}

	public void AddDataToRefinement(string ColName, string FilterDisplayValue, Type colType)
	{
		string text = null;
		if (DisplayCulture.Equals(QueryCulture))
		{
			text = FilterDisplayValue;
		}
		else
		{
			try
			{
				text = ((colType == typeof(DateTime)) ? DateTime.Parse(FilterDisplayValue, DisplayCulture).ToString("d", QueryCulture) : ((colType == typeof(long)) ? long.Parse(FilterDisplayValue, DisplayCulture).ToString(QueryCulture) : ((!(colType == typeof(double))) ? FilterDisplayValue : double.Parse(FilterDisplayValue, DisplayCulture).ToString(QueryCulture))));
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(1731225960u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "The property value in the results mismatch with the custom filer configuration: " + ex.GetType());
				text = FilterDisplayValue;
			}
		}
		AddDataToRefinement(ColName, text, FilterDisplayValue, 1L, -1f);
	}

	public void AddDataToRefinement(string ColName, string FilterToken, string FilterDisplayValue, long FilterCount)
	{
		AddDataToRefinement(ColName, FilterToken, FilterDisplayValue, FilterCount, -1f);
	}

	public void AddDataToRefinement(string ColName, string FilterToken, string FilterDisplayValue, long FilterCount, float FilterPercentage)
	{
		Dictionary<string, RefinementDataElement> dictionary = null;
		if (_RefinedData.ContainsKey(ColName))
		{
			dictionary = _RefinedData[ColName];
		}
		else
		{
			dictionary = new Dictionary<string, RefinementDataElement>();
			_RefinedData.Add(ColName, dictionary);
		}
		if (dictionary.ContainsKey(FilterToken))
		{
			dictionary[FilterToken].FilterValueCount += FilterCount;
		}
		else
		{
			dictionary.Add(FilterToken, new RefinementDataElement(FilterDisplayValue, FilterCount, FilterPercentage));
		}
	}

	public RefinementFilterGenerator GetRegisteredFilterGeneratorByFilterType(string filterType)
	{
		if (FilterGenerators.ContainsKey(filterType))
		{
			return FilterGenerators[filterType];
		}
		return null;
	}

	public XmlDocument GetRefinementXml()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "RefinementManager.GetRefinementXml()";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (!IsInitialized)
			{
				ULS.SendTraceTag(1684943213u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "RefinementManager is called to get refinements before it's fully configured.");
				return null;
			}
			if (ParentWebPart == null || ((Control)(object)ParentWebPart).Page == null)
			{
				ULS.SendTraceTag(1718839349u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "RefinementManager's parent webpart has a Page property with null value.");
				return null;
			}
			_Qdra = SharedQueryManager.GetInstance(((Control)(object)ParentWebPart).Page).QueryManager;
			FullResultLocationList fullResultLocationList = null;
			foreach (LocationList item in _Qdra)
			{
				if (item is FullResultLocationList)
				{
					fullResultLocationList = (FullResultLocationList)item;
					break;
				}
			}
			if (fullResultLocationList == null)
			{
				return null;
			}
			_Qdra.SendRequest(fullResultLocationList, fullResultLocationList.ItemsPerPage);
			Location location = null;
			foreach (Location item2 in fullResultLocationList)
			{
				if (item2 != null)
				{
					if (item2._result == null)
					{
						item2.Wait();
					}
					if (item2._result != null && (item2.LocationRuntime is IRefinableRuntime || item2.Config.Type == LocationType.FASTSearch))
					{
						location = item2;
						break;
					}
				}
				if (_RefinedData == null || location == null)
				{
					ULS.SendTraceTag(1684943214u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "No refinement data is available after running the query on the location.");
					return null;
				}
			}
			return MergeFiltersFromGenerators();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public bool HasMoreResults()
	{
		if (_Qdra == null)
		{
			_Qdra = SharedQueryManager.GetInstance(((Control)(object)ParentWebPart).Page).QueryManager;
		}
		FullResultLocationList fullResultLocationList = null;
		foreach (LocationList item in _Qdra)
		{
			if (item is FullResultLocationList)
			{
				fullResultLocationList = (FullResultLocationList)item;
				break;
			}
		}
		if (fullResultLocationList == null)
		{
			return false;
		}
		if (fullResultLocationList.TotalResults < _AccuracyIndex)
		{
			return false;
		}
		return true;
	}

	public FilterCategory GetFilterCategoryById(string filterCatId)
	{
		if (string.IsNullOrEmpty(filterCatId))
		{
			return null;
		}
		foreach (FilterCategory category in _Categories)
		{
			if (!string.IsNullOrEmpty(category.Id) && category.Id.Equals(filterCatId, StringComparison.InvariantCultureIgnoreCase))
			{
				return category;
			}
		}
		return null;
	}

	protected void ConfigureCategories()
	{
		if (string.IsNullOrEmpty(FilterCategories))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		XmlReaderSettings settings = xmlReaderSettings;
		using (XmlReader reader = XmlReader.Create(new StringReader(FilterCategories), settings))
		{
			xmlDocument.Load(reader);
		}
		if (_Categories == null)
		{
			_Categories = new List<FilterCategory>();
		}
		else
		{
			_Categories.Clear();
		}
		foreach (XmlNode item in xmlDocument.SelectNodes("/FilterCategories/Category"))
		{
			XmlElement xmlElement = item as XmlElement;
			FilterCategory filterCategory = new FilterCategory();
			filterCategory.Title = xmlElement.GetAttribute("Title");
			filterCategory.Description = xmlElement.GetAttribute("Description");
			filterCategory.MappedProperty = xmlElement.GetAttribute("MappedProperty");
			filterCategory.FilterType = xmlElement.GetAttribute("Type");
			filterCategory.SortBy = xmlElement.GetAttribute("SortBy");
			filterCategory.SortByForMoreFilters = xmlElement.GetAttribute("SortByForMoreFilters");
			filterCategory.SortDirection = xmlElement.GetAttribute("SortDirection");
			filterCategory.SortDirectionForMoreFilters = xmlElement.GetAttribute("SortDirectionForMoreFilters");
			filterCategory.CustomFiltersConfiguration = xmlElement.SelectSingleNode("CustomFilters") as XmlElement;
			filterCategory.ShowMoreLink = xmlElement.GetAttribute("ShowMoreLink");
			filterCategory.FreeFormFilterHint = xmlElement.GetAttribute("FreeFormFilterHint");
			filterCategory.MoreLinkText = xmlElement.GetAttribute("MoreLinkText");
			filterCategory.LessLinkText = xmlElement.GetAttribute("LessLinkText");
			filterCategory.ShowCounts = xmlElement.GetAttribute("ShowCounts");
			try
			{
				filterCategory.MetadataThreshold = int.Parse(xmlElement.GetAttribute("MetadataThreshold"), NumberFormatInfo.CurrentInfo);
				filterCategory.NumberOfFiltersToDisplay = int.Parse(xmlElement.GetAttribute("NumberOfFiltersToDisplay"));
				filterCategory.MaxNumberOfFilters = int.Parse(xmlElement.GetAttribute("MaxNumberOfFilters"));
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1684943215u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Filter category MetadataThreshold in the config is empty." + ex.GetType());
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(1684943216u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Filter category MetadataThreshold in the config is in wrong format." + ex2.GetType());
			}
			catch (OverflowException ex3)
			{
				ULS.SendTraceTag(1684943217u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Filter category MetadataThreshold in the config overflows." + ex3.GetType());
			}
			_Categories.Add(filterCategory);
		}
	}

	protected virtual RefinementFilterGenerator GetRefinementFilterGeneratorByFilterType(string filterType)
	{
		if (string.IsNullOrEmpty(filterType))
		{
			return null;
		}
		if (filterType.Equals(ManagedPropertyFilterGenerator.FilterType, StringComparison.InvariantCultureIgnoreCase))
		{
			return new ManagedPropertyFilterGenerator(this, _Categories);
		}
		if (filterType.Equals(TaxonomyFilterGenerator.FilterType, StringComparison.InvariantCultureIgnoreCase))
		{
			return new TaxonomyFilterGenerator(this, _Categories);
		}
		if (filterType.Equals(RankingModelFilterGenerator.FilterType, StringComparison.InvariantCultureIgnoreCase))
		{
			return new RankingModelFilterGenerator(this, _Categories);
		}
		try
		{
			Type type = Type.GetType(filterType, throwOnError: true);
			RefinementFilterGenerator refinementFilterGenerator = Activator.CreateInstance(type) as RefinementFilterGenerator;
			refinementFilterGenerator.SetRelevantFilterCategories(_Categories, filterType);
			refinementFilterGenerator.ParentRefinementManager = this;
			return refinementFilterGenerator;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943218u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Error when instantiating custom refinement filter generator object. FilterType=" + filterType + ":" + ex.GetType());
			return null;
		}
	}

	protected virtual void RegisterFilterGenerators()
	{
		if (_Categories == null)
		{
			return;
		}
		foreach (FilterCategory category in _Categories)
		{
			if (!FilterGenerators.ContainsKey(category.FilterType))
			{
				RefinementFilterGenerator refinementFilterGeneratorByFilterType = GetRefinementFilterGeneratorByFilterType(category.FilterType);
				if (refinementFilterGeneratorByFilterType != null)
				{
					refinementFilterGeneratorByFilterType.NumberOfCharsToDisplay = NumberOfCharsToDisplay;
					FilterGenerators[category.FilterType] = refinementFilterGeneratorByFilterType;
				}
			}
		}
	}

	protected void PopulateRefinementProperties()
	{
		if (_RefinementProperties.Count > 0 || _Categories == null)
		{
			return;
		}
		foreach (FilterCategory category in _Categories)
		{
			string[] array = category.MappedProperty.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]) && !_RefinementProperties.ContainsKey(array[i]))
				{
					_RefinementProperties.Add(array[i], string.Empty);
				}
			}
		}
	}

	protected XmlDocument MergeFiltersFromGenerators()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("FilterPanel");
		StringCollection stringCollection = new StringCollection();
		Dictionary<string, List<XmlElement>> dictionary = new Dictionary<string, List<XmlElement>>();
		int num = 0;
		foreach (FilterCategory category in _Categories)
		{
			if (!dictionary.ContainsKey(category.Id) && !stringCollection.Contains(category.FilterType))
			{
				stringCollection.Add(category.FilterType);
				RefinementFilterGenerator refinementFilterGenerator = null;
				if (FilterGenerators.ContainsKey(category.FilterType))
				{
					refinementFilterGenerator = FilterGenerators[category.FilterType];
				}
				List<XmlElement> list = refinementFilterGenerator?.GetRefinement(_RefinedData, xmlDocument, DisplayedCategories);
				if (list == null)
				{
					continue;
				}
				foreach (XmlElement item in list)
				{
					string attribute = item.GetAttribute("ConfigId");
					if (!string.IsNullOrEmpty(attribute))
					{
						if (!dictionary.ContainsKey(attribute))
						{
							dictionary[attribute] = new List<XmlElement>();
						}
						dictionary[attribute].Add(item);
					}
				}
			}
			if (dictionary.ContainsKey(category.Id))
			{
				foreach (XmlElement item2 in dictionary[category.Id])
				{
					xmlElement.AppendChild(item2);
					if (++num >= DisplayedCategories)
					{
						break;
					}
				}
			}
			if (num >= DisplayedCategories)
			{
				break;
			}
		}
		xmlDocument.AppendChild(xmlElement);
		return xmlDocument;
	}
}
