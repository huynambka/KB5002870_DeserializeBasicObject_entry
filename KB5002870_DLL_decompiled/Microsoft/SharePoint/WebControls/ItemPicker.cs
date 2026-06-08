using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPControlDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ItemPicker : EntityEditorWithPicker, IDesignerEventAccessor
{
	internal const string SystemParamName = "System";

	internal const string EntityParamName = "Entity";

	internal const string IdColumnParamName = "IdColumn";

	internal const string PrimaryColumnParamName = "PrimaryColumn";

	internal const string SecondaryColumnsParamName = "SecondaryColumns";

	internal const string UsedForDisambiguationPropertyName = "UsedForDisambiguation";

	private List<IEntityInstance> CurrentMatches;

	private bool preserveComplexTypes;

	private ItemPickerExtendedData extendedData;

	private string itemPickerErrorMessage;

	private IMetadataCatalog metadataCatalog;

	private ILobSystemInstance lobSystemInstance;

	private IEntity bdcEntity;

	public override string CheckItemToolTip => SPResource.GetString("BusinessDataItemPicker_ResolveButtonToolTip");

	public override string BrowseButtonToolTip => SPResource.GetString("BusinessDataItemPicker_BrowseButtonToolTip");

	public override string CssClass
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string cssClass = base.CssClass;
			if (string.IsNullOrEmpty(cssClass))
			{
				return "ms-usereditor";
			}
			return cssClass;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.CssClass = value;
		}
	}

	public bool PreserveComplexTypes
	{
		get
		{
			return preserveComplexTypes;
		}
		set
		{
			preserveComplexTypes = value;
		}
	}

	public string SystemInstanceName => ExtendedData.SystemInstanceName;

	public string EntityName => ExtendedData.EntityName;

	public string EntityNamespace => ExtendedData.EntityNamespace;

	public bool UsesFileBackedMetadataCatalog => ExtendedData.UsesFileBackedMetadataCatalog;

	internal IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = (UsesFileBackedMetadataCatalog ? BdcClientUtil.GetFileBackedMetadataCatalog(SPContext.Current.Web) : BdcClientUtil.MetadataCatalog);
			}
			return metadataCatalog;
		}
	}

	private ILobSystemInstance SystemInstance
	{
		get
		{
			if (lobSystemInstance == null)
			{
				lobSystemInstance = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)BdcEntity).GetLobSystem().GetLobSystemInstances())[SystemInstanceName];
			}
			return lobSystemInstance;
		}
	}

	private IEntity BdcEntity
	{
		get
		{
			if (bdcEntity == null)
			{
				bdcEntity = BdcClientUtil.GetEntity(MetadataCatalog, EntityNamespace, EntityName);
			}
			return bdcEntity;
		}
	}

	public string PrimaryColumnName => ExtendedData.PrimaryColumnName;

	public ItemPickerExtendedData ExtendedData
	{
		get
		{
			if (extendedData == null)
			{
				if (base.CustomProperty == null)
				{
					throw new InvalidOperationException();
				}
				byte[] buffer = Convert.FromBase64String(base.CustomProperty);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				using MemoryStream serializationStream = new MemoryStream(buffer);
				Type[] allowList = new Type[1] { typeof(ItemPickerExtendedData) };
				if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, allowList, allowAllEnums: false, null, "ExtendedData"))
				{
					throw new InvalidOperationException();
				}
				binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(allowList), allowAllEnums: false, null);
				extendedData = (ItemPickerExtendedData)binaryFormatter.Deserialize(serializationStream);
			}
			return extendedData;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, value);
			memoryStream.Close();
			base.CustomProperty = Convert.ToBase64String(memoryStream.GetBuffer());
		}
	}

	public override string NoMatchesText => SPResource.GetString("BusinessDataItemPicker_NoMatches_Text");

	public override string MoreItemsText => SPResource.GetString("BusinessDataItemPicker_MoreItems_Text");

	public ItemPicker()
	{
		char[] entitySeparators = new char[1];
		base.EntitySeparators = entitySeparators;
		base.PickerDialogType = typeof(ItemPickerDialog);
		string text = "/" + SPUtility.ContextLayoutsFolder + "/images/";
		base.CheckButtonImageName = text + "EntityInstanceResolver.png";
		BrowseButtonImageName = text + "EntityInstancePicker.png";
		DisabledCheckNamesButtonImageName = text + "DisEntityInstanceResolver.png";
		DisabledBrowseButtonImageName = text + "DisEntityInstancePicker.png";
		DialogImage = text + "bizpicker.gif";
		DialogTitle = SPResource.GetString("BusinessDataItemPicker_DialogTitle_StaticText");
		base.Title = SPResource.GetString("BusinessDataItemPicker_PickerTextBoxToolTip");
		base.ShowEntityDisplayTextInTextBox = true;
		base.DoEncodeErrorMessage = false;
	}

	private ITypeDescriptor GetDefaultSpecificFinderViewTypeDescriptor(IEntity entity, string columnName)
	{
		ITypeDescriptor result = null;
		foreach (IField item in (IEnumerable<IField>)entity.GetDefaultSpecificFinderView().Fields)
		{
			if (item.Name == columnName)
			{
				result = item.TypeDescriptor;
				break;
			}
		}
		return result;
	}

	public string[] GetSecondaryColumnNames()
	{
		return ExtendedData.GetSecondaryColumnNames();
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0071: Expected O, but got Unknown
		base.OnLoad(e);
		if (!Enabled)
		{
			return;
		}
		try
		{
			string format = SPResource.GetString("BusinessDataItemPicker_DialogTitle_Text");
			string text = "";
			text = ((!((IMetadataObject)BdcEntity).ContainsLocalizedDisplayName()) ? ((IMetadataObject)BdcEntity).GetDefaultDisplayName() : ((IMetadataObject)BdcEntity).GetLocalizedDisplayName());
			DialogTitle = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
		}
		catch (MetadataException ex)
		{
			MetadataException ex2 = ex;
			ULS.SendTraceTag(892498540u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ((object)ex2).ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(892498541u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failure loading item picker. {0}", ex3);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_001a: Expected O, but got Unknown
		bool enableBrowse = false;
		try
		{
			enableBrowse = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)BdcEntity).GetMethodInstances((MethodInstanceType)1)).Count > 0;
		}
		catch (MetadataException ex)
		{
			MetadataException ex2 = ex;
			ULS.SendTraceTag(1668903477u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Failure rendering item picker. {0}", ((object)ex2).ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1668903478u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failure rendering item picker. {0}", ex3.ToString());
		}
		base.EnableBrowse = enableBrowse;
		base.OnPreRender(e);
		if (base.IsBrowseButtonEnabled)
		{
			base.Attributes["onmodaldialogclose"] = $"{{ var browseElement = document.getElementById('{base.BrowseButtonAbsoluteId}'); browseElement && browseElement.focus(); }}";
		}
	}

	public override void Validate()
	{
		base.Validate();
		if (!base.IsValid)
		{
			if (base.Entities.Count == 0 && !base.AllowEmpty)
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_MissingRequiredField");
			}
			else if (!string.IsNullOrEmpty(itemPickerErrorMessage))
			{
				base.ErrorMessage = itemPickerErrorMessage;
			}
			else if (PreferContentEditableDiv)
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoExactMatch_IE");
			}
			else if (base.UseContentEditableControl)
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoExactMatch_IE");
			}
			else
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoExactMatch");
			}
		}
	}

	public override PickerEntity ValidateEntity(PickerEntity pe)
	{
		//IL_0076: Expected O, but got Unknown
		//IL_0114: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		bool isSpecificInstance = false;
		bool isAuthenticationFailure = false;
		AuthenticationException authenticationException = null;
		if (pe == null)
		{
			throw new ArgumentNullException("pe");
		}
		IEntityInstance val = null;
		CurrentMatches = new List<IEntityInstance>();
		if (!string.IsNullOrEmpty(pe.Key))
		{
			try
			{
				if (EntityInstanceIdEncoder.IsEncodedIdentifier(pe.Key))
				{
					object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(pe.Key);
					val = BdcEntity.FindSpecific(new Identity(array), SystemInstance);
					isSpecificInstance = true;
					CurrentMatches.Add(val);
				}
			}
			catch (AuthenticationException ex)
			{
				AuthenticationException ex2 = ex;
				ULS.SendTraceTag(1701476400u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ((object)ex2).ToString());
				isAuthenticationFailure = true;
				authenticationException = ex2;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(892498542u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex3.ToString());
			}
		}
		if (val == null && !isAuthenticationFailure)
		{
			try
			{
				IIdentifierCollection identifiers = BdcEntity.GetIdentifiers();
				Type identifierType = ((IReadOnlyCollection<IIdentifier>)(object)identifiers)[0].IdentifierType;
				val = BdcEntity.FindSpecific(new Identity(BdcClientUtil.ChangeValueType(pe.DisplayText, identifierType, CultureInfo.CurrentCulture)), SystemInstance);
				isSpecificInstance = true;
				CurrentMatches.Add(val);
			}
			catch (AuthenticationException ex4)
			{
				AuthenticationException ex5 = ex4;
				ULS.SendTraceTag(1701476401u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: AuthenticationException occurred while calling FindSpecific: " + ((object)ex5).ToString());
				isAuthenticationFailure = true;
				authenticationException = ex5;
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(892498543u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling FindSpecific: " + ex6.ToString());
			}
		}
		if (val == null && !isAuthenticationFailure)
		{
			IFilterCollection defaultFinderFilters = BdcEntity.GetDefaultFinderFilters();
			foreach (FilterBase item in (IEnumerable<IFilter>)defaultFinderFilters)
			{
				if (BdcClientUtil.FilterIsComparisonEqualsFilter(item) && ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)item.FilterDescriptor).GetProperties()).ContainsKey("UsedForDisambiguation"))
				{
					try
					{
						ComparisonFilter comparisonFilter = (ComparisonFilter)item;
						object value = comparisonFilter.Value;
						comparisonFilter.Value = BdcClientUtil.ChangeValueType(pe.DisplayText, comparisonFilter.GetValueType(), CultureInfo.CurrentCulture);
						TryFindFiltered(defaultFinderFilters, out isAuthenticationFailure, out authenticationException);
						comparisonFilter.Value = value;
					}
					catch (FormatException)
					{
					}
				}
			}
			if (1 == CurrentMatches.Count)
			{
				val = CurrentMatches[0];
			}
		}
		if (val == null && !isAuthenticationFailure)
		{
			IFilterCollection defaultFinderFilters2 = BdcEntity.GetDefaultFinderFilters();
			int count = ((IReadOnlyCollection<IFilter>)(object)defaultFinderFilters2).Count;
			for (int i = 0; i < count; i++)
			{
				defaultFinderFilters2 = BdcEntity.GetDefaultFinderFilters();
				IFilter val2 = ((IReadOnlyCollection<IFilter>)(object)defaultFinderFilters2)[i];
				if (val2 is WildcardFilter && ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)val2.FilterDescriptor).GetProperties()).ContainsKey("UsedForDisambiguation"))
				{
					string text = "*";
					WildcardFilter wildcardFilter = (WildcardFilter)(object)val2;
					wildcardFilter.SystemIndependentValue = text + pe.DisplayText + text;
					TryFindFiltered(defaultFinderFilters2, out isAuthenticationFailure, out authenticationException);
				}
			}
			if (1 == CurrentMatches.Count)
			{
				val = CurrentMatches[0];
			}
		}
		if (isAuthenticationFailure)
		{
			pe.IsResolved = false;
			itemPickerErrorMessage = BdcClientUtil.GetAccessDeniedErrorString(authenticationException, displayCredentialsLink: true, redirect: false, openInNewWindow: true);
			return pe;
		}
		if (CurrentMatches.Count > 1)
		{
			pe.Description = SPResource.GetString("BusinessDataItemPicker_MultipleMatches_Text");
		}
		if (CurrentMatches.Count == 0)
		{
			pe.Description = SPResource.GetString("BusinessDataItemPicker_NoMatches_Text");
		}
		try
		{
			pe = EntityInstanceToPickerEntity(val, pe, isSpecificInstance);
		}
		catch (ArgumentException ex8)
		{
			ULS.SendTraceTag(1667838328u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling EntityInstanceToPickerEntity: " + ex8.ToString());
			pe.IsResolved = false;
			pe.Description = ex8.Message;
		}
		return pe;
	}

	private void TryFindFiltered(IFilterCollection fc, out bool isAuthenticationFailure, out AuthenticationException authenticationException)
	{
		//IL_001e: Expected O, but got Unknown
		isAuthenticationFailure = false;
		authenticationException = null;
		IEntityInstanceEnumerator val = null;
		try
		{
			try
			{
				val = BdcEntity.FindFiltered(fc, SystemInstance);
			}
			catch (AuthenticationException ex)
			{
				AuthenticationException ex2 = ex;
				ULS.SendTraceTag(1701476402u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: AuthenticationException occurred while calling FindFiltered: " + ((object)ex2).ToString());
				isAuthenticationFailure = true;
				authenticationException = ex2;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(892498547u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling FindFiltered: " + ex3.ToString());
			}
			if (val != null)
			{
				while (((IEnumerator)val).MoveNext())
				{
					CurrentMatches.Add(((IEnumerator<IEntityInstance>)val).Current);
				}
			}
		}
		finally
		{
			if (val != null)
			{
				((ICloseable)val).Close();
			}
		}
	}

	private PickerEntity EntityInstanceToPickerEntity(IEntityInstance iei, PickerEntity pe, bool isSpecificInstance)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		pe.IsResolved = iei != null;
		if (iei != null)
		{
			IList<object> identifierValues = iei.GetIdentity().GetIdentifierValues();
			object[] array = new object[identifierValues.Count];
			identifierValues.CopyTo(array, 0);
			pe.Key = EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
			if (!isSpecificInstance)
			{
				iei = BdcEntity.FindSpecific(new Identity(array), SystemInstance);
			}
			IEntity entity = iei.Entity;
			string text = null;
			bool hasComplexFormatting = false;
			if (!string.IsNullOrEmpty(PrimaryColumnName))
			{
				ITypeDescriptor defaultSpecificFinderViewTypeDescriptor = GetDefaultSpecificFinderViewTypeDescriptor(entity, PrimaryColumnName);
				string name = ((IMetadataStruct)defaultSpecificFinderViewTypeDescriptor).Name;
				text = ((((IFieldValueDictionary)iei)[Util.EscapeDotNotationPath(name)] != null) ? Convert.ToString(BdcClientUtil.IfDateTimeConvertToString(iei.GetFormatted(name)), CultureInfo.CurrentCulture) : null);
				hasComplexFormatting = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)defaultSpecificFinderViewTypeDescriptor.GetParentTypeDescriptor()).GetProperties()).ContainsKey("ComplexFormatting");
			}
			else
			{
				object[] identifierValues2 = iei.GetIdentity().GetIdentifierValues();
				if (identifierValues2 != null && identifierValues2.Length > 0)
				{
					text = BdcClientUtil.ChangeType(BdcClientUtil.IfDateTimeConvertToString(identifierValues2[0]), typeof(string), CultureInfo.CurrentCulture) as string;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("BusinessDataItemPicker_Blank_Text");
			}
			pe.DisplayText = text;
			if (!string.IsNullOrEmpty(PrimaryColumnName))
			{
				SetEntityData(pe.EntityData, iei, PrimaryColumnName, hasComplexFormatting);
			}
			string[] secondaryColumnNames = GetSecondaryColumnNames();
			foreach (string text2 in secondaryColumnNames)
			{
				if (!string.IsNullOrEmpty(text2))
				{
					SetEntityData(pe.EntityData, iei, text2, hasComplexFormatting);
				}
			}
		}
		return pe;
	}

	protected override void OnEntityDeserialized(PickerEntity entity)
	{
		if (PreserveComplexTypes && entity.EntityData != null)
		{
			Dictionary<string, object> dictionary = null;
			foreach (DictionaryEntry entityDatum in entity.EntityData)
			{
				string text = (string)entityDatum.Key;
				if (text.StartsWith("_", StringComparison.Ordinal))
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<string, object>();
					}
					dictionary[text.Substring(1)] = EntityInstanceIdEncoder.DecodeEntityInstanceId((string)entityDatum.Value);
				}
			}
			if (dictionary != null)
			{
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					entity.EntityData[item.Key] = item.Value;
				}
			}
		}
		base.OnEntityDeserialized(entity);
	}

	protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		if (CurrentMatches == null || CurrentMatches.Count == 0)
		{
			return null;
		}
		PickerEntity[] array = new PickerEntity[CurrentMatches.Count];
		for (int i = 0; i < CurrentMatches.Count; i++)
		{
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.IsResolved = true;
			array[i] = EntityInstanceToPickerEntity(CurrentMatches[i], pickerEntity, isSpecificInstance: false);
		}
		return array;
	}

	private void SetEntityData(Hashtable entityData, IEntityInstance iei, string columnName, bool hasComplexFormatting)
	{
		ITypeDescriptor defaultSpecificFinderViewTypeDescriptor = GetDefaultSpecificFinderViewTypeDescriptor(iei.Entity, columnName);
		object obj = null;
		if (defaultSpecificFinderViewTypeDescriptor != null)
		{
			string name = ((IMetadataStruct)defaultSpecificFinderViewTypeDescriptor).Name;
			if (hasComplexFormatting && ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)defaultSpecificFinderViewTypeDescriptor).GetProperties()).ContainsKey("FormatString"))
			{
				if (PreserveComplexTypes)
				{
					obj = ((IFieldValueDictionary)iei)[Util.EscapeDotNotationPath(name)];
					entityData["_" + columnName] = EntityInstanceIdEncoder.EncodeEntityInstanceId(new object[1] { obj });
				}
				else
				{
					obj = iei.GetFormatted(name);
				}
			}
			else
			{
				obj = ((IFieldValueDictionary)iei)[Util.EscapeDotNotationPath(name)];
			}
		}
		entityData[columnName] = BdcClientUtil.IfDateTimeConvertToString(obj);
	}

	public void LoadExternalSpanData(string spanData)
	{
		EnsureChildControls();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("EntityEditor_SkipCallbackScriptRegistration", "true");
		HiddenSpanData.Value = spanData;
		LoadPostData("EntityEditor_SkipCallbackScriptRegistration", nameValueCollection);
	}

	public void ShowCannotBeBlankError(string errorMessage)
	{
		base.CannotBeBlankErrorMessage = errorMessage;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		OnPreRender(e);
	}
}
