using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EntityPicker : EntityEditorWithPicker
{
	internal static uint MatchLimit = 100u;

	private IList<Pair<ILobSystemInstance, IEntity>> currentEntityMatches = new List<Pair<ILobSystemInstance, IEntity>>();

	private BdcAccessor bdcAccessor = new BdcAccessor(MatchLimit);

	private HtmlInputHidden downlevelentitykey;

	private string cacheKey;

	private Pair<ILobSystemInstance, IEntity> cachedPickedValue = default(Pair<ILobSystemInstance, IEntity>);

	public override string CheckItemToolTip => SPResource.GetString("BusinessDataEntityPicker_ResolveButtonToolTip");

	public override string BrowseButtonToolTip => SPResource.GetString("BusinessDataEntityPicker_BrowseButtonToolTip");

	public override string MoreItemsText => SPResource.GetString("BusinessDataEntityPicker_DisambiguationPopup_MoreItems");

	public override string NoMatchesText => SPResource.GetString("BusinessDataEntityPicker_DisambiguationPopup_NoMatchingItems");

	public Pair<ILobSystemInstance, IEntity> PickedValue
	{
		get
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			string text = null;
			if (base.ResolvedEntities != null && base.ResolvedEntities.Count > 0)
			{
				text = ((PickerEntity)base.ResolvedEntities[0]).Key;
			}
			if (text == cacheKey)
			{
				return cachedPickedValue;
			}
			Pair<ILobSystemInstance, IEntity> result = default(Pair<ILobSystemInstance, IEntity>);
			if (text != null)
			{
				string[] array = BdcClientUtil.SplitStrings(text);
				string lobSystemInstanceName = array[0];
				string entityName = array[1];
				string entityNamespace = array[2];
				IEntity entity = null;
				ILobSystemInstance lobSystemInstance = BdcClientUtil.GetLobSystemInstance(BdcClientUtil.MetadataCatalog, entityNamespace, entityName, lobSystemInstanceName, out entity);
				result._002Ector(lobSystemInstance, entity);
			}
			else
			{
				result = default(Pair<ILobSystemInstance, IEntity>);
			}
			cachedPickedValue = result;
			cacheKey = text;
			return result;
		}
		set
		{
			if (value.IsEmpty)
			{
				throw new ArgumentException("value");
			}
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.Key = BdcClientUtil.CombineStrings(new string[3]
			{
				((IMetadataStruct)value.First).Name,
				((IMetadataStruct)value.Second).Name,
				((IDataClass)value.Second).Namespace
			});
			pickerEntity.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text"), new object[2]
			{
				BdcClientUtil.GetLocalizedName((IMetadataObject)(object)value.Second),
				BdcClientUtil.GetLocalizedName((IMetadataObject)(object)value.First)
			});
			pickerEntity.IsResolved = true;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(pickerEntity);
			UpdateEntities(arrayList);
			cacheKey = null;
		}
	}

	internal EntityPickerExtendedData EntityPickerExtendedData
	{
		get
		{
			if (base.CustomProperty == null)
			{
				throw new InvalidOperationException();
			}
			byte[] buffer = Convert.FromBase64String(base.CustomProperty);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			EntityPickerExtendedData entityPickerExtendedData = null;
			using MemoryStream serializationStream = new MemoryStream(buffer);
			Type[] allowList = new Type[1] { typeof(EntityPickerExtendedData) };
			if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, allowList, allowAllEnums: false, null, "EntityPickerExtendedData"))
			{
				throw new InvalidOperationException();
			}
			binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(allowList), allowAllEnums: false, null);
			return (EntityPickerExtendedData)binaryFormatter.Deserialize(serializationStream);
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

	public EntityPicker()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		char[] entitySeparators = new char[1];
		base.EntitySeparators = entitySeparators;
		base.MultiSelect = false;
		base.PickerDialogType = typeof(EntityPickerDialog);
		EntityPickerExtendedData = new EntityPickerExtendedData();
		string text = "/" + SPUtility.ContextLayoutsFolder + "/images/";
		base.CheckButtonImageName = text + "EntityResolver.png";
		BrowseButtonImageName = text + "EntityPicker.png";
		DisabledCheckNamesButtonImageName = text + "DisEntityResolver.png";
		DisabledBrowseButtonImageName = text + "DisEntityPicker.png";
		DialogImage = text + "bizpicker.gif";
		base.Title = SPResource.GetString("BusinessDataEntityPicker_PickerTextBoxToolTip");
		DialogTitle = SPResource.GetString("BusinessDataEntityPicker_PickerDialogTitle");
		base.ShowEntityDisplayTextInTextBox = true;
		base.ShowErrorPlaceHolder = false;
	}

	protected override void CreateChildControls()
	{
		ClearChildViewState();
		base.CreateChildControls();
		downlevelentitykey = new HtmlInputHidden();
		downlevelentitykey.ID = "downlevelentitykey";
		Controls.Add(downlevelentitykey);
	}

	protected override void OnPreRender(EventArgs e)
	{
		CssRegistration.Register(this, "Themable/layouts.css");
		base.OnPreRender(e);
		if (base.IsBrowseButtonEnabled)
		{
			base.Attributes["onmodaldialogclose"] = $"{{ var browseElement = document.getElementById('{base.BrowseButtonAbsoluteId}'); browseElement && browseElement.focus(); }}";
		}
	}

	public void AddBdcAccessorMatchValidator(BdcAccessor.Validator validator)
	{
		bdcAccessor.AddMatchValidator(validator);
		EntityPickerExtendedData entityPickerExtendedData = EntityPickerExtendedData;
		if (entityPickerExtendedData == null)
		{
			entityPickerExtendedData = new EntityPickerExtendedData();
		}
		entityPickerExtendedData.Validators.Add(validator);
		EntityPickerExtendedData = entityPickerExtendedData;
	}

	public override void Validate()
	{
		base.Validate();
		if (!base.IsValid)
		{
			if (base.Entities.Count == 0 && !base.AllowEmpty)
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_MissingRequiredField");
			}
			else if (PreferContentEditableDiv)
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_NoExactMatch_IE");
			}
			else if (base.UseContentEditableControl)
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_NoExactMatch_IE");
			}
			else
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_NoExactMatch");
			}
		}
	}

	public override PickerEntity ValidateEntity(PickerEntity pickerEntityNeedingValidation)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		if (!pickerEntityNeedingValidation.IsResolved)
		{
			if (!string.IsNullOrEmpty(pickerEntityNeedingValidation.Key) && pickerEntityNeedingValidation.Key.Equals(pickerEntityNeedingValidation.DisplayText))
			{
				try
				{
					string[] array = BdcClientUtil.SplitStrings(pickerEntityNeedingValidation.Key);
					if (array.Length == 3)
					{
						string lobSystemInstanceName = array[0];
						string entityName = array[1];
						string entityNamespace = array[2];
						IEntity entity = null;
						ILobSystemInstance lobSystemInstance = BdcClientUtil.GetLobSystemInstance(BdcClientUtil.MetadataCatalog, entityNamespace, entityName, lobSystemInstanceName, out entity);
						pickerEntityNeedingValidation.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text"), new object[2]
						{
							BdcClientUtil.GetLocalizedName((IMetadataObject)(object)entity),
							BdcClientUtil.GetLocalizedName((IMetadataObject)(object)lobSystemInstance)
						});
						pickerEntityNeedingValidation.IsResolved = true;
						return pickerEntityNeedingValidation;
					}
				}
				catch
				{
				}
			}
			bool matchLimitExceeded = false;
			currentEntityMatches = bdcAccessor.FindMatching(pickerEntityNeedingValidation.DisplayText, out matchLimitExceeded);
			if (matchLimitExceeded)
			{
				pickerEntityNeedingValidation.Description = SPResource.GetString("BusinessDataEntityPicker_TooManyMatches_HoverOverRedUnderlinedText");
			}
			else if (currentEntityMatches.Count > 1)
			{
				pickerEntityNeedingValidation.Description = SPResource.GetString("BusinessDataEntityPicker_MultipleMatches_HoverOverRedUnderlinesText");
			}
			else if (currentEntityMatches.Count == 0)
			{
				pickerEntityNeedingValidation.Description = SPResource.GetString("BusinessDataEntityPicker_NoMatches_HoverOverRedUnderlinedText");
			}
			else if (currentEntityMatches.Count == 1)
			{
				pickerEntityNeedingValidation.IsResolved = true;
				pickerEntityNeedingValidation.Key = BdcClientUtil.CombineStrings(new string[3]
				{
					((IMetadataStruct)currentEntityMatches[0].First).Name,
					((IMetadataStruct)currentEntityMatches[0].Second).Name,
					((IDataClass)currentEntityMatches[0].Second).Namespace
				});
				pickerEntityNeedingValidation.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text"), new object[2]
				{
					BdcClientUtil.GetLocalizedName((IMetadataObject)(object)currentEntityMatches[0].Second),
					BdcClientUtil.GetLocalizedName((IMetadataObject)(object)currentEntityMatches[0].First)
				});
			}
		}
		return pickerEntityNeedingValidation;
	}

	protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (currentEntityMatches.Count == 0 || string.IsNullOrEmpty(unresolvedText))
		{
			return null;
		}
		PickerEntity[] array = new PickerEntity[currentEntityMatches.Count];
		for (int i = 0; i < array.Length; i++)
		{
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.IsResolved = true;
			pickerEntity.Key = BdcClientUtil.CombineStrings(new string[3]
			{
				((IMetadataStruct)currentEntityMatches[i].First).Name,
				((IMetadataStruct)currentEntityMatches[i].Second).Name,
				((IDataClass)currentEntityMatches[i].Second).Namespace
			});
			pickerEntity.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text"), new object[2]
			{
				BdcClientUtil.GetLocalizedName((IMetadataObject)(object)currentEntityMatches[i].Second),
				BdcClientUtil.GetLocalizedName((IMetadataObject)(object)currentEntityMatches[i].First)
			});
			array[i] = pickerEntity;
		}
		return array;
	}
}
