using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Search.RefinementUtilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ScriptDescriptorComponentType("Srch.Refinement")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:RefinementScriptWebPart")]
public class RefinementScriptWebPart : DisplayScriptWebPart, IRefinerProvider
{
	private const string LogPrefix = "RefinementScriptWebPart:";

	private const string RegisterTaxonomyTypeHandlerOverridesScriptFormat = "Srch.ValueInfo.overrideRenderingForProperty('{0}', '{1}');\n";

	internal const string TaxonomyFacetInfoOffice14Property = "owsmetadatafacetinfo";

	internal const string TaxonomyAllTagsProperty = "owstaxidmetadataalltagsinfo";

	private const string TaxonomyValueLabelsOnlyFilter = "L*";

	private bool hideApplyForMultiValueFilter;

	private string selectedRefinementControlsJson;

	private static RefinementConfiguration defaultRefinementConfiguration = new RefinementConfiguration(new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration[6]
	{
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "FileType",
			maxNumberRefinementOptions = 21,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "contentclass",
			maxNumberRefinementOptions = 10,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "ContentTypeId",
			maxNumberRefinementOptions = 15,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "WebTemplate",
			maxNumberRefinementOptions = 10,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "DisplayAuthor",
			maxNumberRefinementOptions = 9,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "LastModifiedTime",
			useDefaultDateIntervals = true,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js",
			ManagedDataType = ManagedDataType.DateTime
		}
	});

	private static RefinementConfiguration defaultPeopleRefinementConfiguration = new RefinementConfiguration(new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration[4]
	{
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "Department",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "JobTitle",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "PeopleKeywords",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "BaseOfficeLocation",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js",
			ManagedDataType = ManagedDataType.Text
		}
	});

	private static RefinementControl[] oldRefinementControlsV1 = new RefinementControl[4]
	{
		new RefinementControl("Author", "(filter=7)", "4"),
		new RefinementControl("Write", "", "DateExponentialSliderRefinementItem"),
		new RefinementControl("FileExtension", "(filter=7)", "4"),
		new RefinementControl("owstaxidmetadataalltagsinfo", "(filter=7)", "4")
	};

	private static RefinementControl[] oldRefinementControlsV2 = new RefinementControl[3]
	{
		new RefinementControl("Author", "(filter=7)", "4"),
		new RefinementControl("Write", "", "DateExponentialSliderRefinementItem"),
		new RefinementControl("FileExtension", "(filter=7)", "4")
	};

	private static RefinementControl[] oldRefinementControlsV3 = new RefinementControl[4]
	{
		new RefinementControl("Author", "(filter=7)", "~sitecollection/_catalogs/masterpage/Display Templates/Filters/RefinementItem.js"),
		new RefinementControl("Write", "", "DateExponentialSliderRefinementItem"),
		new RefinementControl("FormatId", "(filter=7)", "~sitecollection/_catalogs/masterpage/Display Templates/Filters/RefinementItem.js"),
		new RefinementControl("contentclass", "(filter=7)", "~sitecollection/_catalogs/masterpage/Display Templates/Filters/RefinementItem.js")
	};

	private static RefinementControl[] oldRefinementControlsV4 = new RefinementControl[4]
	{
		new RefinementControl("Author", "(filter=7/0/*)", "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"),
		new RefinementControl("LastModifiedTime", "", "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js")
		{
			useDefaultDateIntervals = true
		},
		new RefinementControl("FormatId", "(filter=7/0/*)", "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"),
		new RefinementControl("contentclass", "(filter=7/0/*)", "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js")
	};

	private static RefinementConfiguration oldRefinementConfigurationV1 = new RefinementConfiguration(new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration[4]
	{
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "Author",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "LastModifiedTime",
			useDefaultDateIntervals = true,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_SliderBarGraph.js"
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "FileType",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "contentclass",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"
		}
	});

	private static RefinementControl[] oldPeopleRefinementControlsV1 = new RefinementControl[4]
	{
		new RefinementControl("Department", "(filter=7)", "4"),
		new RefinementControl("JobTitle", "(filter=7)", "4"),
		new RefinementControl("BaseOfficeLocation", "(filter=7)", "4"),
		new RefinementControl("Responsibilities", "(filter=7)", "4")
	};

	private static RefinementConfiguration oldPeopleRefinementConfigurationV1 = new RefinementConfiguration(new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration[4]
	{
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "Department",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "JobTitle",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "PeopleKeywords",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"
		},
		new Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration
		{
			propertyName = "BaseOfficeLocation",
			maxNumberRefinementOptions = 7,
			displayTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js"
		}
	});

	private bool? useManagedNavigationRefiners;

	private Dictionary<string, string> taxonomyAliasedTypesToRegister = new Dictionary<string, string>();

	public string[] SelectedRefiners
	{
		get
		{
			if (SelectedRefinementControls == null)
			{
				return new string[0];
			}
			return (from rc in SelectedRefinementControls
				where !string.Equals(rc.propertyName, "Specify Other", StringComparison.OrdinalIgnoreCase)
				select rc.propertyName + rc.spec).ToArray();
		}
	}

	[Browsable(false)]
	[ClientPropertyName("selectedRefinementControls")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ExtenderControlProperty]
	public RefinementControl[] SelectedRefinementControls
	{
		get
		{
			RefinementControl[] result = new RefinementControl[0];
			Term term = null;
			if (UseManagedNavigationRefiners)
			{
				TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
				if (current != null)
				{
					term = current.GetReaderElevatedNavigationTermIfAuthorized();
				}
			}
			if (term != null)
			{
				using (term.TermStore.BeginReaderElevation())
				{
					RefinementConfiguration refinementConfigurationForTerm = RefinementConfigPersistence.GetRefinementConfigurationForTerm(term);
					result = ((refinementConfigurationForTerm != null) ? GetRefinementControls(refinementConfigurationForTerm) : new RefinementControl[0]);
				}
			}
			else if (SelectedRefinementControlsJson == null)
			{
				ULS.SendTraceTag(1673110u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "The SelectedRefinementControlsJson property should not return null");
			}
			else
			{
				result = DeserializeRefinementControls(SelectedRefinementControlsJson, out var _, out var _);
			}
			return result;
		}
	}

	[Browsable(false)]
	[ClientPropertyName("hideApplyForMultiValueFilter")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ExtenderControlProperty]
	public bool HideApplyForMultiValueFilter
	{
		get
		{
			return hideApplyForMultiValueFilter;
		}
		set
		{
			hideApplyForMultiValueFilter = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string SelectedRefinementControlsJson
	{
		get
		{
			if (selectedRefinementControlsJson == null)
			{
				ULS.SendTraceTag(1673111u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RefinementScriptWebPart:Returning default refinement controls, since selectedRefinementControlsJson is null");
				return base.ScriptSerializer.Serialize(defaultRefinementConfiguration);
			}
			return selectedRefinementControlsJson;
		}
		set
		{
			selectedRefinementControlsJson = (string.IsNullOrEmpty(value) ? null : UpgradeRefinementControlsJson(value));
		}
	}

	[ClientPropertyName("useManagedNavigationRefiners")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool UseManagedNavigationRefiners
	{
		get
		{
			return useManagedNavigationRefiners ?? false;
		}
		set
		{
			useManagedNavigationRefiners = value;
		}
	}

	internal RefinementConfiguration RefinementConfiguration
	{
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			SelectedRefinementControlsJson = base.ScriptSerializer.Serialize(value);
		}
	}

	private bool YammerSearchLinkVisible
	{
		get
		{
			SPContext current = SPContext.Current;
			if (current == null)
			{
				return false;
			}
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.YammerSearchLink) || !YammerSwitch.IsEnabled || current.Site == null || SmallBusinessWebsiteFeature.IsSmallBusinessWebsite(current.Site))
			{
				return false;
			}
			if (((Control)(object)this).Page is OssSearchResults)
			{
				return true;
			}
			Uri contextUri = SPAlternateUrl.ContextUri;
			string[] segments;
			if (contextUri == null || (segments = contextUri.Segments).Length == 0)
			{
				return false;
			}
			string value = segments[segments.Length - 1];
			if (("results.aspx".Equals(value, StringComparison.OrdinalIgnoreCase) || "conversationresults.aspx".Equals(value, StringComparison.OrdinalIgnoreCase)) && current.Web != null)
			{
				return current.Web.Features[FeatureIds.SearchCenterFiles] != null;
			}
			return false;
		}
	}

	internal bool HasChosenRefinerConfigSource => useManagedNavigationRefiners.HasValue;

	protected override void OnInit(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnInit", "Start");
		base.OnInit(e);
		LogWebPartEventForAllResultsQuery("OnInit", "End");
	}

	protected override void OnLoad(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnLoad", "Start");
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "RefinementScriptWebPart::OnLoad");
		try
		{
			if (string.IsNullOrEmpty(base.RenderTemplateId))
			{
				base.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Control_Refinement.js";
			}
			base.OnLoad(e);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("OnLoad", "End");
	}

	protected override void OnPreRender(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnPreRender", "Start");
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "RefinementScriptWebPart::OnPreRender");
		try
		{
			GenerateDataProviderMessage();
			GenerateFacetedNavigationMessage();
			if (!RenderOnServer && !IsSharePointCrawler() && SelectedRefinementControls != null)
			{
				RefinementControl[] selectedRefinementControls = SelectedRefinementControls;
				foreach (RefinementControl refinementControl in selectedRefinementControls)
				{
					if (refinementControl != null)
					{
						RegisterTemplateScript(refinementControl.renderTemplateId);
					}
				}
			}
			base.OnPreRender(e);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("OnPreRender", "End");
	}

	private static void RenderYammerSearchLink(HtmlTextWriter w)
	{
		ULS.SendTraceTag(3764996u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Yammer Integration; Rendering [Search on Yammer] link.");
		ISearchWebPartPlatform current = WebPartPlatform.Current;
		string locResourceString = current.GetLocResourceString(LocStringId.YammerSearchLinkText);
		string locResourceString2 = current.GetLocResourceString(LocStringId.YammerSearchLinkTooltip);
		string value = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-ref-ctrl\"><div class=\"ms-ref-refiner\"><div id=\"Container\">\r\n<h2 class=\"ms-displayInline\">\r\n<a class=\"ms-ref-name ms-displayInlineBlock ms-srchnav-link-selected ms-link\" \r\n href=\"javascript:void(window.open(\r\n'https://www.yammer.com/search?trk_event=o365_search&search='+\r\nencodeURIComponent(Srch.ScriptApplicationManager.get_current().queryGroups.\r\nDefault.dataProvider.get_currentQueryState().k),'_blank'));\" title=\"{1}\">{0}</a>\r\n</h2>\r\n</div></div></div>", new object[2]
		{
			HttpUtility.HtmlEncode(locResourceString),
			HttpUtility.HtmlAttributeEncode(locResourceString2)
		});
		w.Write(value);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		LogWebPartEventForAllResultsQuery("Render", "Start");
		if (YammerSearchLinkVisible)
		{
			RenderYammerSearchLink(writer);
		}
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "RefinementScriptWebPart::Render");
		try
		{
			((WebPart)this).Render(writer);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("Render", "End");
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "RefinementScriptWebPart::RenderWebPart");
		try
		{
			base.RenderWebPart(output);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			new RefinementToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	private void RegisterTaxonomyTypeOverrides()
	{
		if (SelectedRefinementControls == null || SelectedRefinementControls.Length <= 0 || taxonomyAliasedTypesToRegister.Count <= 0 || ((Control)(object)this).Page == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in taxonomyAliasedTypesToRegister)
		{
			stringBuilder.AppendFormat("Srch.ValueInfo.overrideRenderingForProperty('{0}', '{1}');\n", SPHttpUtility.EcmaScriptStringLiteralEncode(item.Key), SPHttpUtility.EcmaScriptStringLiteralEncode(item.Value));
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "RegisterRefinementTypeOverrides" + ((Control)(object)this).UniqueID, stringBuilder.ToString());
	}

	protected override void RegisterFrameworkScript()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "ajaxtoolkit.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "clientforms.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "clientpeoplepicker.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "autofill.js", false);
		RegisterTaxonomyTypeOverrides();
		base.RegisterFrameworkScript();
	}

	internal bool IdenticalSelectedRefinementConfigurations(RefinementConfiguration left, RefinementConfiguration right)
	{
		if (left == right)
		{
			return true;
		}
		if (left.refinerConfigurations == null || right.refinerConfigurations == null)
		{
			return false;
		}
		if (left.refinerConfigurations.Length != right.refinerConfigurations.Length)
		{
			return false;
		}
		for (int i = 0; i < left.refinerConfigurations.Length; i++)
		{
			Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration refinerConfiguration = left.refinerConfigurations[i];
			Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration refinerConfiguration2 = right.refinerConfigurations[i];
			if (!(refinerConfiguration.propertyName == refinerConfiguration2.propertyName) || !(refinerConfiguration.type == refinerConfiguration2.type) || refinerConfiguration.maxNumberRefinementOptions != refinerConfiguration2.maxNumberRefinementOptions || !(refinerConfiguration.displayTemplate == refinerConfiguration2.displayTemplate) || refinerConfiguration.sortBy != refinerConfiguration2.sortBy || refinerConfiguration.sortOrder != refinerConfiguration2.sortOrder || !(refinerConfiguration.refinerSpecStringOverride == refinerConfiguration2.refinerSpecStringOverride) || refinerConfiguration.intervals != refinerConfiguration2.intervals || (refinerConfiguration.intervals != null && !refinerConfiguration.intervals.SequenceEqual(refinerConfiguration2.intervals)) || refinerConfiguration.useDefaultDateIntervals != refinerConfiguration2.useDefaultDateIntervals)
			{
				return false;
			}
		}
		return true;
	}

	internal bool IdenticalSelectedRefinementControls(RefinementControl[] left, RefinementControl[] right)
	{
		if (left == right)
		{
			return true;
		}
		if (left.Count() != right.Count())
		{
			return false;
		}
		foreach (RefinementControl refinementControl in left)
		{
			bool flag = false;
			foreach (RefinementControl refinementControl2 in right)
			{
				if (string.Equals(refinementControl.propertyName, refinementControl2.propertyName, StringComparison.OrdinalIgnoreCase) && string.Equals(refinementControl.spec, refinementControl2.spec, StringComparison.OrdinalIgnoreCase) && string.Equals(refinementControl.renderTemplateId, refinementControl2.renderTemplateId, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private RefinementControl[] DeserializeRefinementControls(string refinementControlsJson, out bool foundOldFormat, out RefinementConfiguration resultRefinementConfiguration)
	{
		if (refinementControlsJson == null)
		{
			throw new ArgumentNullException("refinementControlsJson");
		}
		RefinementConfiguration refinementConfiguration = null;
		try
		{
			refinementConfiguration = base.ScriptSerializer.Deserialize<RefinementConfiguration>(refinementControlsJson);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1673112u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RefinementScriptWebPart:Failed to deserialize the new refinement configuration format from string '{0}'. Exception: '{1}'", refinementControlsJson, ex.GetType());
		}
		RefinementControl[] array;
		if (refinementConfiguration != null && refinementConfiguration.refinerConfigurations != null)
		{
			Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration[] refinerConfigurations = refinementConfiguration.refinerConfigurations;
			foreach (Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration refinerConfiguration in refinerConfigurations)
			{
				if (refinerConfiguration != null)
				{
					refinerConfiguration.displayTemplate = RevertSiteCollectionToken(refinerConfiguration.displayTemplate);
				}
			}
			foundOldFormat = false;
			resultRefinementConfiguration = refinementConfiguration;
			array = GetRefinementControls(refinementConfiguration);
		}
		else
		{
			ULS.SendTraceTag(1673113u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RefinementScriptWebPart:Failed to deserialize a refinement configuration string in the new format, trying the old format:'{0}'", refinementControlsJson);
			foundOldFormat = true;
			resultRefinementConfiguration = null;
			try
			{
				array = ScriptDeserialize<RefinementControl[]>(refinementControlsJson);
				if (array != null)
				{
					RefinementControl[] array2 = array;
					foreach (RefinementControl refinementControl in array2)
					{
						if (refinementControl != null)
						{
							refinementControl.renderTemplateId = RevertSiteCollectionToken(refinementControl.renderTemplateId);
						}
					}
				}
				RefinementControl.SetAllDefaultDateIntervalsSpecStrings(array, setToEmpty: false);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1673114u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "RefinementScriptWebPart:Failed to deserialize the old format too, unknown format:'{0}'. Exception: '{1}'", refinementControlsJson, ex2.GetType());
				throw;
			}
		}
		return array;
	}

	private void GenerateFacetedNavigationMessage()
	{
		if (UseManagedNavigationRefiners && !RefinementToolPartUtilities.IsManagedNavigationEnabledOnSPWeb())
		{
			string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.Refinement_ErrorMessage_InFacetModeNoManagedNavigation);
			ControlMessage item = new ControlMessage(null, MessageLevel.Error, -1, "FacetedNavigationMessage", locResourceString, "", "", null, showInEditModeOnly: false, showForViewerUsers: false, encodeDetails: false);
			base.Messages.Add(item);
		}
	}

	private string FindCorrectValueFilter(Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration refinerConfig)
	{
		string result = "*";
		if ((AutoCreatedPropertyUtils.IsTaxonomyProperty(refinerConfig.propertyName) && !"owsmetadatafacetinfo".Equals(refinerConfig.propertyName, StringComparison.OrdinalIgnoreCase) && !"owstaxidmetadataalltagsinfo".Equals(refinerConfig.propertyName, StringComparison.OrdinalIgnoreCase)) || taxonomyAliasedTypesToRegister.ContainsKey(refinerConfig.propertyName))
		{
			result = "L*";
		}
		else if (refinerConfig.aliases != null)
		{
			string[] aliases = refinerConfig.aliases;
			foreach (string text in aliases)
			{
				if (AutoCreatedPropertyUtils.IsTaxonomyProperty(text))
				{
					taxonomyAliasedTypesToRegister[refinerConfig.propertyName] = text;
					result = "L*";
					break;
				}
			}
		}
		return result;
	}

	private RefinementControl[] GetRefinementControls(RefinementConfiguration refinementConfiguration)
	{
		IEnumerable<RefinementControl> source = refinementConfiguration.refinerConfigurations.Select((Microsoft.Office.Server.Search.RefinementUtilities.RefinerConfiguration refinerConfig) => new RefinementControl(refinerConfig.propertyName, refinerConfig.RefinerString(includePropertyName: false, FindCorrectValueFilter(refinerConfig)), refinerConfig.displayTemplate ?? "~sitecollection/_catalogs/masterpage/Display Templates/Filters/Filter_Default.js", refinerConfig.displayName, refinerConfig.useDefaultDateIntervals, refinerConfig.deepHits));
		return source.ToArray();
	}

	private string UpgradeRefinementControlsJson(string value)
	{
		bool foundOldFormat;
		RefinementConfiguration resultRefinementConfiguration;
		RefinementControl[] array = DeserializeRefinementControls(value, out foundOldFormat, out resultRefinementConfiguration);
		RefinementControl.SetAllDefaultDateIntervalsSpecStrings(array, setToEmpty: true);
		if (foundOldFormat)
		{
			if (IdenticalSelectedRefinementControls(array, oldRefinementControlsV1) || IdenticalSelectedRefinementControls(array, oldRefinementControlsV2) || IdenticalSelectedRefinementControls(array, oldRefinementControlsV3) || IdenticalSelectedRefinementControls(array, oldRefinementControlsV4))
			{
				ULS.SendTraceTag(1673115u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RefinementScriptWebPart:Upgrading outdated refinement controls JSON string '{0}' to a new format", value);
				value = base.ScriptSerializer.Serialize(defaultRefinementConfiguration);
			}
			else if (IdenticalSelectedRefinementControls(array, oldPeopleRefinementControlsV1))
			{
				ULS.SendTraceTag(1673116u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RefinementScriptWebPart:Upgrading outdated people refinement controls JSON string '{0}' to a new format", value);
				value = base.ScriptSerializer.Serialize(defaultPeopleRefinementConfiguration);
			}
			else
			{
				value = base.ScriptSerializer.Serialize(array);
			}
		}
		else if (resultRefinementConfiguration != null)
		{
			if (IdenticalSelectedRefinementConfigurations(resultRefinementConfiguration, oldRefinementConfigurationV1))
			{
				ULS.SendTraceTag(1954502u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RefinementScriptWebPart:Upgrading outdated refinement configuration JSON string '{0}' to a new format", value);
				value = base.ScriptSerializer.Serialize(defaultRefinementConfiguration);
			}
			else if (IdenticalSelectedRefinementConfigurations(resultRefinementConfiguration, oldPeopleRefinementConfigurationV1))
			{
				ULS.SendTraceTag(1954503u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "RefinementScriptWebPart:Upgrading outdated people refinement configuration JSON string '{0}' to a new format", value);
				value = base.ScriptSerializer.Serialize(defaultPeopleRefinementConfiguration);
			}
		}
		else
		{
			value = base.ScriptSerializer.Serialize(array);
		}
		return value;
	}
}
