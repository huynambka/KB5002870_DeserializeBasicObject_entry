using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.RefinementUtilities;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RefinementConfigurationDialog : LayoutsPageBase
{
	[Serializable]
	private class PropertyDescriptor
	{
		public int SchemaID;

		public string ManagedDataType;

		public string FriendlyManagedDataType;

		public string PropertyName;

		public string Description;

		public decimal RefinementScore;

		public long PropertyHitCount;

		public long TotalHitCount;

		public string[] Aliases;
	}

	private class PropertyInfoCache
	{
		[Serializable]
		private class InnerCache
		{
			public readonly List<PropertyDescriptor> PropertyDescriptors = new List<PropertyDescriptor>();

			public int MaxNumRefinersLimitWarning;

			public int MaxNumRefinersLimitError;

			public string QueryingForRefinablePropertiesErrorMessage;

			public bool IsQueryingForRefinablePropertiesErrorSevere;
		}

		private readonly InnerCache innerCache = new InnerCache();

		public int MaxNumRefinersLimitWarning
		{
			set
			{
				innerCache.MaxNumRefinersLimitWarning = value;
			}
		}

		public int MaxNumRefinersLimitError
		{
			set
			{
				innerCache.MaxNumRefinersLimitError = value;
			}
		}

		public string QueryingForRefinablePropertiesErrorMessage
		{
			set
			{
				innerCache.QueryingForRefinablePropertiesErrorMessage = value;
			}
		}

		public bool IsQueryingForRefinablePropertiesErrorSevere
		{
			set
			{
				innerCache.IsQueryingForRefinablePropertiesErrorSevere = value;
			}
		}

		public void AddDescription(PropertyDescriptor propertyDescriptor)
		{
			innerCache.PropertyDescriptors.Add(propertyDescriptor);
		}

		public void Save(HiddenField hiddenField)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(InnerCache));
			string value;
			using (MemoryStream memoryStream = new MemoryStream(2048))
			{
				dataContractJsonSerializer.WriteObject(memoryStream, innerCache);
				value = Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			hiddenField.Value = value;
		}
	}

	private const int MaxNumRefinersLimitWarningFallback = 10;

	private const int MaxNumRefinersLimitErrorFallback = 20;

	protected HtmlSelect lbAvailableRefiners;

	protected ListBox lbSelectedRefiners;

	protected Button btnAddRefiner;

	protected Button btnRemoveRefiner;

	protected Button btnMoveUpRefiner;

	protected Button btnMoveDownRefiner;

	protected Table tblIntervalLabels;

	protected Panel panelConfigurationTextRefiner;

	protected Panel panelConfigurationNumericRefiner;

	protected Panel panelConfigurationUnsupported;

	protected Panel panelConfigurationAvailable;

	protected Panel panelConfigurationNoSelection;

	protected DropDownList ddlSortDirectionSelector;

	protected DropDownList ddlSortBySelector;

	protected TextBox txtDeepHits;

	protected TextBox txtMaxNumRefinementOptions;

	protected CheckBox chkUseDefaultMaxNumRefinementOptions;

	protected Literal litMaxNumRefinementOptionsInvalid;

	protected HiddenField hfPropertyInfoCache;

	protected DisplayTemplateDropDown ddlDisplayTemplateSelector;

	protected SPPageStatusSetter PageStatusSetter;

	protected CheckBox chkShowOnlyWithValues;

	private readonly PropertyInfoCache propertyInfoCache = new PropertyInfoCache();

	protected HtmlInputButton btnOK;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)200704;

	protected string OKButtonClientID => btnOK.ClientID;

	protected string PropertyInfoFieldClientID => hfPropertyInfoCache.ClientID;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Search.Refinementconfiguration.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Search.Refinementconfigurationdialog.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "sp.search.js", false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Srch.Resources.resx", false, true);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.ClientControls.js", false);
			string termId = ((Page)this).Request.Params["TermId"];
			LoadAvailableProperties(termId);
			ddlDisplayTemplateSelector.FillTemplateDropDown(null);
		}
	}

	private void LoadAvailableProperties(string termId)
	{
		IManagedPropertyInfoProvider managedPropertyInfoProvider = new ManagedPropertyInfoProvider();
		TermReference? termReference = (string.IsNullOrEmpty(termId) ? ((TermReference?)null) : new TermReference?(new TermReference(new Guid(termId))));
		IEnumerable<RefinableManagedPropertyInfo> enumerable = new List<RefinableManagedPropertyInfo>();
		SiteCollectionReference siteCollectionReference = new SiteCollectionReference(SPContext.Current.Site.ID);
		AliasInfoCollection aliasInfoCollection;
		try
		{
			enumerable = managedPropertyInfoProvider.GetRefinableManagedPropertyInfos(siteCollectionReference, 0.8, termReference);
			aliasInfoCollection = managedPropertyInfoProvider.GetAllAliases(siteCollectionReference);
		}
		catch (QueryFailedException ex)
		{
			enumerable = ex.RefinablePropertiesFromSchema;
			aliasInfoCollection = new AliasInfoCollection();
			propertyInfoCache.QueryingForRefinablePropertiesErrorMessage = ex.Message;
			propertyInfoCache.IsQueryingForRefinablePropertiesErrorSevere = false;
		}
		catch (SchemaUnavailableException)
		{
			aliasInfoCollection = new AliasInfoCollection();
			propertyInfoCache.QueryingForRefinablePropertiesErrorMessage = StringResourceManager.GetString(LocStringId.IBFN_RefinementConfigurationDialog_SchemaUnavailable);
			propertyInfoCache.IsQueryingForRefinablePropertiesErrorSevere = true;
		}
		catch (SearchServiceNotFoundException)
		{
			aliasInfoCollection = new AliasInfoCollection();
			propertyInfoCache.QueryingForRefinablePropertiesErrorMessage = StringResourceManager.GetString(LocStringId.IBFN_RefinementConfigurationDialog_SchemaUnavailable);
			propertyInfoCache.IsQueryingForRefinablePropertiesErrorSevere = true;
		}
		Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
		foreach (AliasInfo item in aliasInfoCollection)
		{
			int managedPid = item.ManagedPid;
			List<string> list = ((!dictionary.ContainsKey(managedPid)) ? (dictionary[managedPid] = new List<string>()) : dictionary[managedPid]);
			list.Add(item.Name);
		}
		foreach (RefinableManagedPropertyInfo item2 in enumerable)
		{
			int pid = item2.ManagedPropertyInfo.Pid;
			PropertyDescriptor propertyDescriptor = new PropertyDescriptor();
			propertyDescriptor.PropertyName = item2.ManagedPropertyInfo.Name;
			propertyDescriptor.SchemaID = pid;
			propertyDescriptor.ManagedDataType = Enum.Format(typeof(ManagedDataType), item2.ManagedPropertyInfo.ManagedType, "G");
			propertyDescriptor.FriendlyManagedDataType = SchemaUtilities.GetAsFriendlyName(item2.ManagedPropertyInfo.ManagedType);
			propertyDescriptor.Description = item2.ManagedPropertyInfo.Description;
			propertyDescriptor.RefinementScore = item2.Score;
			propertyDescriptor.PropertyHitCount = item2.PropertyHitCount;
			propertyDescriptor.TotalHitCount = item2.HitCount;
			PropertyDescriptor propertyDescriptor2 = propertyDescriptor;
			if (dictionary.ContainsKey(pid))
			{
				propertyDescriptor2.Aliases = dictionary[pid].ToArray();
			}
			propertyInfoCache.AddDescription(propertyDescriptor2);
		}
		RetrieveMaxNumRefinerLimits();
		propertyInfoCache.Save(hfPropertyInfoCache);
	}

	private void RetrieveMaxNumRefinerLimits()
	{
		int warningLimit = -1;
		int errorLimit = -1;
		ISearchServiceApplication searchServiceApplicationProxy = ManagedPropertyInfoProvider.GetSearchServiceApplicationProxy(SPContext.Current.Site);
		if (searchServiceApplicationProxy != null)
		{
			try
			{
				searchServiceApplicationProxy.GetMaxNumberRefinersLimits(out warningLimit, out errorLimit);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2406301u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "RefinementConfigurationDialog:GetMaxNumberRefinersLimits failed, exception:{0}", ex.GetType());
			}
		}
		else
		{
			ULS.SendTraceTag(2406302u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "RefinementConfigurationDialog:Failed to find search application");
		}
		if (errorLimit >= 0 && warningLimit >= 0)
		{
			propertyInfoCache.MaxNumRefinersLimitWarning = warningLimit;
			propertyInfoCache.MaxNumRefinersLimitError = errorLimit;
		}
		else
		{
			propertyInfoCache.MaxNumRefinersLimitWarning = 10;
			propertyInfoCache.MaxNumRefinersLimitError = 20;
		}
	}
}
