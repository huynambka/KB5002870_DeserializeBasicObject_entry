using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EntityPicker : EntityEditorWithPicker
{
	private const uint MatchUpperBound = 10u;

	private IList<Pair<LobSystemInstance, Entity>> currentEntityMatches = new List<Pair<LobSystemInstance, Entity>>();

	private BdcAccessor bdcAccessor = new BdcAccessor();

	public override string CheckItemToolTip => StringResourceManager.GetString((LocStringId)6247);

	public override string MoreItemsText => StringResourceManager.GetString((LocStringId)6249);

	public override string NoMatchesText => StringResourceManager.GetString((LocStringId)6248);

	public Pair<LobSystemInstance, Entity> PickedValue
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			if (((EntityEditor)this).ResolvedEntities != null && ((EntityEditor)this).ResolvedEntities.Count > 0)
			{
				string key = ((PickerEntity)((EntityEditor)this).ResolvedEntities[0]).Key;
				string[] array = key.Split(' ');
				uint metadataObjectId = Convert.ToUInt32(array[1], CultureInfo.InvariantCulture);
				uint metadataObjectId2 = Convert.ToUInt32(array[0], CultureInfo.InvariantCulture);
				return new Pair<LobSystemInstance, Entity>(LobSystemInstance.GetById(metadataObjectId2), Entity.GetById(metadataObjectId));
			}
			return default(Pair<LobSystemInstance, Entity>);
		}
		set
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			if (value.IsEmpty)
			{
				throw new ArgumentException("value");
			}
			PickerEntity val = new PickerEntity();
			val.Key = value.First.Id + " " + value.Second.Id;
			val.DisplayText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6278), new object[2]
			{
				BdcClientUtil.GetLocalizedName(value.Second),
				BdcClientUtil.GetLocalizedName(value.First)
			});
			val.IsResolved = true;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(val);
			((EntityEditor)this).UpdateEntities(arrayList);
		}
	}

	internal EntityPickerExtendedData EntityPickerExtendedData
	{
		get
		{
			if (((EntityEditor)this).CustomProperty == null)
			{
				throw new InvalidOperationException();
			}
			byte[] buffer = Convert.FromBase64String(((EntityEditor)this).CustomProperty);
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
			((EntityEditor)this).CustomProperty = Convert.ToBase64String(memoryStream.GetBuffer());
		}
	}

	public EntityPicker()
	{
		char[] entitySeparators = new char[1];
		((EntityEditor)this).EntitySeparators = entitySeparators;
		((EntityEditorWithPicker)this).PickerDialogType = typeof(EntityPickerDialog);
		EntityPickerExtendedData = new EntityPickerExtendedData();
		((EntityEditorWithPicker)this).DialogImage = "/" + SPUtility.ContextLayoutsFolder + "/images/bizpicker.gif";
		((EntityEditor)this).Title = StringResourceManager.GetString((LocStringId)6246);
		((EntityEditorWithPicker)this).DialogTitle = StringResourceManager.GetString((LocStringId)6254);
		((EntityEditor)this).ShowEntityDisplayTextInTextBox = true;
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

	public override PickerEntity ValidateEntity(PickerEntity pickerEntityNeedingValidation)
	{
		if (!pickerEntityNeedingValidation.IsResolved)
		{
			if (!string.IsNullOrEmpty(pickerEntityNeedingValidation.Key) && pickerEntityNeedingValidation.Key.Equals(pickerEntityNeedingValidation.DisplayText))
			{
				try
				{
					string[] array = pickerEntityNeedingValidation.Key.Split(' ');
					if (array.Length == 2)
					{
						uint metadataObjectId = Convert.ToUInt32(array[1], CultureInfo.InvariantCulture);
						uint metadataObjectId2 = Convert.ToUInt32(array[0], CultureInfo.InvariantCulture);
						pickerEntityNeedingValidation.DisplayText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6278), new object[2]
						{
							BdcClientUtil.GetLocalizedName(Entity.GetById(metadataObjectId)),
							BdcClientUtil.GetLocalizedName(LobSystemInstance.GetById(metadataObjectId2))
						});
						pickerEntityNeedingValidation.IsResolved = true;
						return pickerEntityNeedingValidation;
					}
				}
				catch
				{
				}
			}
			currentEntityMatches = bdcAccessor.FindMatching(pickerEntityNeedingValidation.DisplayText);
			if (currentEntityMatches.Count > 1)
			{
				pickerEntityNeedingValidation.Description = StringResourceManager.GetString((LocStringId)6250);
			}
			else if (currentEntityMatches.Count == 0)
			{
				pickerEntityNeedingValidation.Description = StringResourceManager.GetString((LocStringId)6251);
			}
			else if (currentEntityMatches.Count == 1)
			{
				pickerEntityNeedingValidation.IsResolved = true;
				pickerEntityNeedingValidation.Key = currentEntityMatches[0].First.Id + " " + currentEntityMatches[0].Second.Id;
				pickerEntityNeedingValidation.DisplayText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6278), new object[2]
				{
					BdcClientUtil.GetLocalizedName(currentEntityMatches[0].Second),
					BdcClientUtil.GetLocalizedName(currentEntityMatches[0].First)
				});
			}
		}
		return pickerEntityNeedingValidation;
	}

	protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (currentEntityMatches.Count == 0 || string.IsNullOrEmpty(unresolvedText))
		{
			return null;
		}
		PickerEntity[] array = (PickerEntity[])(object)new PickerEntity[currentEntityMatches.Count];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			PickerEntity val = new PickerEntity();
			val.IsResolved = true;
			val.Key = currentEntityMatches[i].First.Id + " " + currentEntityMatches[i].Second.Id;
			val.DisplayText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6278), new object[2]
			{
				BdcClientUtil.GetLocalizedName(currentEntityMatches[i].Second),
				BdcClientUtil.GetLocalizedName(currentEntityMatches[i].First)
			});
			array[i] = val;
		}
		return array;
	}
}
