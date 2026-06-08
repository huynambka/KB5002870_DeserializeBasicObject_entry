using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:BusinessDataFilterWebPart")]
public sealed class BusinessDataFilterWebPart : MultiValuedUserInputFilterWebPart, IVersioningPersonalizable
{
	private const string O12_NAME_OF_THE_BDCENTITYNAME_PROPERTY = "EntityName";

	private ItemPicker bdcSearchPicker;

	private string bdcEntityName;

	private string bdcSystemInstanceName;

	private string bdcValueFieldName;

	private string bdcEntityNamespace;

	private string bdcDescriptionFieldName;

	private IEntity bdcEntity;

	private ILobSystemInstance bdcSystemInstance;

	private IMetadataCatalog metadataCatalog;

	private bool autoPostBack;

	private string[] cachedExternals;

	private FilterValuePair cachedFilterValue;

	private ResolutionResult cachedResolution;

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string BdcEntityNamespace
	{
		get
		{
			return bdcEntityNamespace;
		}
		set
		{
			bdcEntityNamespace = value;
			bdcEntity = null;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string FinderName { get; set; }

	public override bool AllowEmptyValue => true;

	public override bool AllowMultipleValues => false;

	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	protected override bool AutoPostBack
	{
		get
		{
			return autoPostBack;
		}
		set
		{
			autoPostBack = value;
			if (bdcSearchPicker != null)
			{
				((EntityEditor)bdcSearchPicker).AutoPostBack = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string BdcEntityName
	{
		get
		{
			return bdcEntityName;
		}
		set
		{
			bdcEntityName = value;
			bdcEntity = null;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SystemInstanceName
	{
		get
		{
			return bdcSystemInstanceName;
		}
		set
		{
			bdcSystemInstanceName = value;
			bdcSystemInstance = null;
			bdcEntity = null;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ValueFieldName
	{
		get
		{
			return bdcValueFieldName;
		}
		set
		{
			bdcValueFieldName = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DescriptionFieldName
	{
		get
		{
			return bdcDescriptionFieldName;
		}
		set
		{
			bdcDescriptionFieldName = value;
		}
	}

	public override bool FilterConfigured
	{
		get
		{
			if (!string.IsNullOrEmpty(bdcEntityName) && !string.IsNullOrEmpty(bdcSystemInstanceName) && !string.IsNullOrEmpty(bdcEntityNamespace) && !string.IsNullOrEmpty(bdcValueFieldName))
			{
				return base.FilterConfigured;
			}
			return false;
		}
	}

	protected override bool ShouldResolveOnServer => true;

	protected override string UpdateSelectedValuesScript
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return "void";
		}
	}

	private IEntity Entity
	{
		get
		{
			if (bdcEntity == null && !string.IsNullOrEmpty(BdcEntityNamespace) && !string.IsNullOrEmpty(BdcEntityName))
			{
				ILobSystemInstance systemInstance = SystemInstance;
				if (systemInstance != null)
				{
					bdcEntity = BdcUtility.GetEntity(MetadataCatalog, BdcEntityNamespace, BdcEntityName);
				}
			}
			return bdcEntity;
		}
	}

	private ILobSystemInstance SystemInstance
	{
		get
		{
			if (bdcSystemInstance == null && !string.IsNullOrEmpty(SystemInstanceName) && !string.IsNullOrEmpty(BdcEntityName) && !string.IsNullOrEmpty(BdcEntityNamespace))
			{
				bdcSystemInstance = BdcUtility.GetLobSystemInstance(MetadataCatalog, BdcEntityNamespace, BdcEntityName, SystemInstanceName);
			}
			return bdcSystemInstance;
		}
	}

	private IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = BdcUtility.GetMetadataCatalog();
			}
			return metadataCatalog;
		}
	}

	public override void ClearCachedState()
	{
		((Control)(object)this).ClearChildState();
		if (bdcSearchPicker != null)
		{
			((EntityEditor)bdcSearchPicker).Entities.Clear();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (FilterConfigured)
		{
			CreateSearchPicker();
		}
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		SlicerEntityEditor slicerEntityEditor = new SlicerEntityEditor();
		controlCollection.Add(slicerEntityEditor);
		controlCollection.Add(new BdcFinderColumnEditor(slicerEntityEditor));
		controlCollection.Add(new BdcValueColumnEditor(slicerEntityEditor));
		controlCollection.Add(new BdcDescriptionColumnEditor(slicerEntityEditor));
		controlCollection.Add(new BdcPickerTypeEditor(slicerEntityEditor));
		ControlCollection controlCollection2 = customEditorPart.EnsureGrouping(StringResourceManager.GetString((LocStringId)2164));
		controlCollection2.Add(new SlicerDefaultItemPicker(slicerEntityEditor));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		((Control)(object)this).EnsureChildControls();
		ConfigureSearchPicker();
		if (bdcSearchPicker != null)
		{
			((WebControl)(object)bdcSearchPicker).Width = base.FilterMainControlWidth;
			if (((EntityEditor)bdcSearchPicker).Entities.Count == 0 && base.ShouldUseDefaultValues)
			{
				selectedDefaultValues = true;
				FilterValuePair[] effectiveDefaultValuePairs = GetEffectiveDefaultValuePairs();
				if (effectiveDefaultValuePairs != null)
				{
					string[] externalValues = GetExternalValues();
					string key;
					if (externalValues.Length == 1 && externalValues[0] != null && EntityInstanceIdEncoder.IsEncodedIdentifier(externalValues[0]))
					{
						key = externalValues[0];
					}
					else
					{
						object[] identifierValues = GetIdentifierValues(Entity.GetIdentifiers(), externalValues);
						key = EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
					}
					PickerEntity val = new PickerEntity();
					val.Key = key;
					val.DisplayText = effectiveDefaultValuePairs[0].Description;
					val.IsResolved = true;
					ArrayList arrayList = new ArrayList(1);
					arrayList.Add(val);
					((EntityEditor)bdcSearchPicker).UpdateEntities(arrayList);
				}
			}
		}
		if (bdcSearchPicker != null)
		{
			((Control)(object)bdcSearchPicker).Visible = true;
		}
		base.OnPreRender(e);
	}

	protected override string[] GetUserSelectedValues()
	{
		if (!FilterConfigured)
		{
			return null;
		}
		((Control)(object)this).EnsureChildControls();
		((EntityEditor)bdcSearchPicker).Validate();
		foreach (object entity in ((EntityEditor)bdcSearchPicker).Entities)
		{
			PickerEntity val = (PickerEntity)((entity is PickerEntity) ? entity : null);
			if (val != null && val.IsResolved)
			{
				string valueString = SPSlicerBaseWebPart.GetValueString(val.EntityData[bdcValueFieldName]);
				return new string[1] { valueString };
			}
		}
		return null;
	}

	protected override string[] GetUserSelectedExternalValues()
	{
		if (bdcSearchPicker != null)
		{
			((EntityEditor)bdcSearchPicker).Validate();
			foreach (object entity in ((EntityEditor)bdcSearchPicker).Entities)
			{
				PickerEntity val = (PickerEntity)((entity is PickerEntity) ? entity : null);
				if (val != null && val.IsResolved)
				{
					return new string[1] { val.Key };
				}
			}
		}
		return null;
	}

	private void ConfigureSearchPicker()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		if (!FilterConfigured)
		{
			return;
		}
		((Control)(object)this).EnsureChildControls();
		CreateSearchPicker();
		ItemPicker val = bdcSearchPicker;
		((EntityEditor)val).MultiSelect = AllowMultipleSelections;
		((EntityEditor)val).AutoPostBack = autoPostBack;
		((EntityEditor)val).OnValueChangedClientScript = "SetApplyFiltersToActiveIfPresent();";
		((EntityEditorWithPicker)val).CheckButtonImageName = "/_layouts/images/FilterResolve.gif";
		string text = bdcValueFieldName;
		string text2 = bdcDescriptionFieldName;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(947483002u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Filter '{0}' is configured with column '{1}', which could not be found on entity '{2}' ({3}). The entity may no longer exist or may have changed since the filter was originally configured.", base.FilterName, text, BdcEntityName, SystemInstanceName);
			base.MessagePanel.AddMessage(MessageKind.Error, (LocStringId)5947);
			base.Controls.Remove((Control)(object)bdcSearchPicker);
			bdcSearchPicker = null;
			return;
		}
		ItemPickerExtendedData val2 = new ItemPickerExtendedData();
		val2.EntityName = ((IMetadataStruct)Entity).Name;
		val2.SystemInstanceName = ((IMetadataStruct)SystemInstance).Name;
		val2.EntityNamespace = ((IDataClass)Entity).Namespace;
		if (string.IsNullOrEmpty(text2))
		{
			val2.PrimaryColumnName = text;
			val2.SetSecondaryColumnNames(new string[0]);
		}
		else
		{
			val2.PrimaryColumnName = text2;
			val2.SetSecondaryColumnNames(new string[1] { text });
		}
		val.ExtendedData = val2;
		((WebControl)(object)val).Enabled = true;
	}

	private void CreateSearchPicker()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ItemPicker val = bdcSearchPicker;
		if (val == null)
		{
			val = new ItemPicker();
			ItemPickerExtendedData extendedData = new ItemPickerExtendedData();
			val.ExtendedData = extendedData;
			((Control)(object)val).ID = "SearchPicker";
			((WebControl)(object)val).Enabled = false;
			bdcSearchPicker = val;
			base.Controls.Add((Control)(object)bdcSearchPicker);
		}
	}

	internal IView GetBdcView(IEntity entity)
	{
		if (string.IsNullOrEmpty(FinderName))
		{
			return entity.GetDefaultSpecificFinderView();
		}
		return entity.GetSpecificFinderView(FinderName);
	}

	protected override string[] ExternalValuesToFilterValues(string[] externalValues)
	{
		if (externalValues != null && externalValues.Length != 0 && ResolveExternalValues(externalValues, out var resolvedPairs) == ResolutionResult.Success)
		{
			return new string[1] { resolvedPairs[0].Value };
		}
		return null;
	}

	protected override ResolutionResult ResolveExternalValues(string[] externalValues, out FilterValuePair[] resolvedPairs)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		resolvedPairs = null;
		if (cachedExternals != null && cachedExternals.Length == externalValues.Length)
		{
			bool flag = true;
			for (int i = 0; i < cachedExternals.Length; i = checked(i + 1))
			{
				if (!string.Equals(cachedExternals[i], externalValues[i], StringComparison.Ordinal))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				if (cachedResolution != ResolutionResult.Success)
				{
					return cachedResolution;
				}
				resolvedPairs = new FilterValuePair[1] { cachedFilterValue };
				return ResolutionResult.Success;
			}
		}
		if (Entity == null)
		{
			cachedResolution = ResolutionResult.Error;
			return cachedResolution;
		}
		if (cachedExternals == null || cachedExternals.Length != externalValues.Length)
		{
			cachedExternals = new string[externalValues.Length];
		}
		try
		{
			IIdentifierCollection identifiers = Entity.GetIdentifiers();
			if (externalValues.Length == 1)
			{
				string text = externalValues[0];
				if (text != null && EntityInstanceIdEncoder.IsEncodedIdentifier(text))
				{
					try
					{
						object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(text);
						if (((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count == array.Length)
						{
							IView bdcView = GetBdcView(Entity);
							if (bdcView == null)
							{
								throw new ArgumentException("Can not get the specified Finder view");
							}
							IEntityInstance iei = BdcUtility.FindEntity(Entity, bdcView.Name, array, SystemInstance);
							resolvedPairs = GetFilterValuePairs(iei);
						}
					}
					catch (ObjectNotFoundException)
					{
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(947206242u, ULSCat.msoulscat_SPS_BusinessData, ex2, "Failed to resolve external value '{0}' for entity {1}", (text == null) ? "[NULL]" : text, BdcEntityName);
					}
				}
			}
			if (resolvedPairs == null)
			{
				try
				{
					if (((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count == externalValues.Length)
					{
						object[] identifierValues = GetIdentifierValues(identifiers, externalValues);
						IEntityInstance iei2 = Entity.FindSpecific(new Identity(identifierValues), SystemInstance);
						resolvedPairs = GetFilterValuePairs(iei2);
					}
				}
				catch (ObjectNotFoundException)
				{
				}
				catch (InvalidCastException)
				{
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
				catch (Exception ex7)
				{
					ULS.SendExceptionTag(947352377u, ULSCat.msoulscat_SPS_BusinessData, ex7, "Failed to resolve external value(s) '{0}' for entity {1}", ExternalValuesToErrorString(externalValues), BdcEntityName);
				}
				if (resolvedPairs == null)
				{
					externalValues.CopyTo(cachedExternals, 0);
					cachedResolution = ResolutionResult.InvalidValue;
					return cachedResolution;
				}
			}
			externalValues.CopyTo(cachedExternals, 0);
			cachedFilterValue = resolvedPairs[0];
			cachedResolution = ResolutionResult.Success;
			return cachedResolution;
		}
		catch (Exception ex8)
		{
			ULS.SendExceptionTag(947206244u, ULSCat.msoulscat_SPS_BusinessData, ex8);
			cachedResolution = ResolutionResult.Error;
			return cachedResolution;
		}
	}

	protected override string SerializeConfiguration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SystemInstanceName=" + SystemInstanceName + ";");
		stringBuilder.Append("EntityNamespace=" + BdcEntityNamespace + ";");
		stringBuilder.Append("EntityName=" + BdcEntityName + ";");
		stringBuilder.Append("ValueFieldName=" + ValueFieldName + ";");
		return stringBuilder.ToString();
	}

	private FilterValuePair[] GetFilterValuePairs(IEntityInstance iei)
	{
		object obj = ((IFieldValueDictionary)iei)[string.IsNullOrEmpty(DescriptionFieldName) ? ValueFieldName : DescriptionFieldName];
		string description = ((obj == null) ? null : Convert.ToString(obj, CultureInfo.CurrentCulture));
		return new FilterValuePair[1]
		{
			new FilterValuePair(SPSlicerBaseWebPart.GetValueString(((IFieldValueDictionary)iei)[ValueFieldName]), description)
		};
	}

	private static object[] GetIdentifierValues(IIdentifierCollection ids, string[] stringValues)
	{
		object[] array = new object[((IReadOnlyCollection<IIdentifier>)(object)ids).Count];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i] = StringUtils.ChangeType(stringValues[i], ((IReadOnlyCollection<IIdentifier>)(object)ids)[i].IdentifierType, CultureInfo.CurrentCulture);
		}
		return array;
	}

	private static string ExternalValuesToErrorString(string[] values)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < values.Length; i = checked(i + 1))
		{
			if (i != 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append((values[i] == null) ? "[NULL]" : values[i]);
		}
		return stringBuilder.ToString();
	}

	public void Load(IDictionary unknownProperties)
	{
		if (PerformUpgrade(unknownProperties) && base.WebPartManager != null)
		{
			((WebPart)(object)this).SetPersonalizationDirty();
		}
	}

	private bool PerformUpgrade(IDictionary unknownProperties)
	{
		bool flag = false;
		ULS.SendTraceTag(964322666u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Format("Upgrading of BDC Filter Webpart - Performing upgrade start", BdcEntityName));
		foreach (DictionaryEntry unknownProperty in unknownProperties)
		{
			string text = (string)unknownProperty.Key;
			if (text == "EntityName")
			{
				BdcEntityName = (string)unknownProperty.Value;
				ULS.SendTraceTag(964322667u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, $"Upgrading of BDC Filter Webpart - BdcEntityName is set to:{BdcEntityName}");
				flag = true;
			}
		}
		if (string.IsNullOrEmpty(BdcEntityNamespace) && !string.IsNullOrEmpty(SystemInstanceName) && flag)
		{
			ILobSystem lobSystemOfInstanceBeforeUpgrade = BdcUtility.GetLobSystemOfInstanceBeforeUpgrade(SystemInstanceName);
			if (lobSystemOfInstanceBeforeUpgrade != null)
			{
				BdcEntityNamespace = ((IMetadataStruct)lobSystemOfInstanceBeforeUpgrade).Name;
				flag = true;
				ULS.SendTraceTag(964322668u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, $"Upgrading of BDC Filter Webpart - Namespace for the entity is set to:{BdcEntityNamespace}");
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(964322669u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Upgrading of BDC Filter Webpart - Nothing was changed.");
		}
		return flag;
	}
}
