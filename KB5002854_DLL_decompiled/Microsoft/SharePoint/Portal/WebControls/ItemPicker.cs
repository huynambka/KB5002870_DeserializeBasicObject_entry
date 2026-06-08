using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPControlDesigner))]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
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

	private LobSystemInstance lobSystemInstance;

	private Entity bdcEntity;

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

	public uint SystemInstanceId => ExtendedData.SystemInstanceId;

	public uint EntityId => ExtendedData.EntityId;

	private LobSystemInstance SystemInstance
	{
		get
		{
			if (lobSystemInstance == null)
			{
				lobSystemInstance = LobSystemInstance.GetById(SystemInstanceId);
			}
			return lobSystemInstance;
		}
	}

	private Entity BdcEntity
	{
		get
		{
			if (bdcEntity == null)
			{
				bdcEntity = Entity.GetById(EntityId);
			}
			return bdcEntity;
		}
	}

	public uint PrimaryColumnId => ExtendedData.PrimaryColumnId;

	public ItemPickerExtendedData ExtendedData
	{
		get
		{
			if (extendedData == null)
			{
				if (((EntityEditor)this).CustomProperty == null)
				{
					throw new InvalidOperationException();
				}
				byte[] buffer = Convert.FromBase64String(((EntityEditor)this).CustomProperty);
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
			((EntityEditor)this).CustomProperty = Convert.ToBase64String(memoryStream.GetBuffer());
		}
	}

	public override string NoMatchesText => StringResourceManager.GetString((LocStringId)6245);

	public override string MoreItemsText => StringResourceManager.GetString((LocStringId)6274);

	public ItemPicker()
	{
		char[] entitySeparators = new char[1];
		((EntityEditor)this).EntitySeparators = entitySeparators;
		((EntityEditorWithPicker)this).PickerDialogType = typeof(ItemPickerDialog);
		((EntityEditorWithPicker)this).CheckButtonImageName = "/" + SPUtility.ContextLayoutsFolder + "/images/resolve.gif";
		((EntityEditorWithPicker)this).DialogImage = "/" + SPUtility.ContextLayoutsFolder + "/images/bizpicker.gif";
		((EntityEditorWithPicker)this).DialogTitle = StringResourceManager.GetString((LocStringId)6237);
		((EntityEditor)this).ShowEntityDisplayTextInTextBox = true;
	}

	public uint[] GetSecondaryColumnsIds()
	{
		return ExtendedData.SecondaryColumnsIds;
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		if (!((WebControl)(object)this).Enabled)
		{
			return;
		}
		bool enableBrowse = false;
		try
		{
			Entity byId = Entity.GetById(EntityId);
			foreach (MethodInstance value in byId.GetMethodInstances().Values)
			{
				if (value.MethodInstanceType == MethodInstanceType.Finder)
				{
					enableBrowse = true;
					break;
				}
			}
			string format = StringResourceManager.GetString((LocStringId)6238);
			string text = "";
			text = ((!byId.ContainsLocalizedDisplayName()) ? byId.GetDefaultDisplayName() : byId.GetLocalizedDisplayName());
			((EntityEditorWithPicker)this).DialogTitle = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
		}
		catch (MetadataException ex)
		{
			ULS.SendTraceTag(947417462u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(930115193u, ULSCat.msoulscat_SPS_BusinessData, ex2);
		}
		((EntityEditorWithPicker)this).EnableBrowse = enableBrowse;
	}

	public override PickerEntity ValidateEntity(PickerEntity pe)
	{
		bool isSpecificInstance = false;
		if (pe == null)
		{
			throw new ArgumentNullException("pe");
		}
		IEntityInstance entityInstance = null;
		if (!string.IsNullOrEmpty(pe.Key))
		{
			try
			{
				if (EntityInstanceIdEncoder.IsEncodedIdentifier(pe.Key))
				{
					object[] subIdentifierValues = EntityInstanceIdEncoder.DecodeEntityInstanceId(pe.Key);
					entityInstance = BdcEntity.FindSpecific(subIdentifierValues, SystemInstance);
					isSpecificInstance = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947206004u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
			}
		}
		if (entityInstance == null)
		{
			try
			{
				IdentifierCollection identifiers = BdcEntity.GetIdentifiers();
				Type identifierType = identifiers[0].IdentifierType;
				entityInstance = BdcEntity.FindSpecific(StringUtils.ChangeType(pe.DisplayText, identifierType, CultureInfo.CurrentCulture), SystemInstance);
				isSpecificInstance = true;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(925989427u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling FindSpecific: " + ex2.ToString());
			}
		}
		CurrentMatches = new List<IEntityInstance>();
		if (entityInstance == null)
		{
			FilterCollection finderFilters = BdcEntity.GetFinderFilters();
			foreach (FilterBase item in finderFilters)
			{
				if ((!(item is EqualsFilter) && !BdcClientUtil.FilterIsComparisonEqualsFilter(item)) || !item.FilterDescriptor.GetProperties().ContainsKey("UsedForDisambiguation"))
				{
					continue;
				}
				try
				{
					if (item is EqualsFilter)
					{
						EqualsFilter equalsFilter = (EqualsFilter)item;
						object value = equalsFilter.Value;
						equalsFilter.Value = StringUtils.ChangeType(pe.DisplayText, equalsFilter.GetFilterValueType(), CultureInfo.CurrentCulture);
						TryFindFiltered(finderFilters);
						equalsFilter.Value = value;
					}
					else
					{
						ComparisonFilter comparisonFilter = (ComparisonFilter)item;
						object value2 = comparisonFilter.Value;
						comparisonFilter.Value = StringUtils.ChangeType(pe.DisplayText, comparisonFilter.GetFilterValueType(), CultureInfo.CurrentCulture);
						TryFindFiltered(finderFilters);
						comparisonFilter.Value = value2;
					}
				}
				catch (FormatException)
				{
				}
			}
			if (1 == CurrentMatches.Count)
			{
				entityInstance = CurrentMatches[0];
			}
		}
		if (entityInstance == null)
		{
			FilterCollection finderFilters2 = BdcEntity.GetFinderFilters();
			foreach (FilterBase item2 in finderFilters2)
			{
				if (item2 is WildcardFilter && item2.FilterDescriptor.GetProperties().ContainsKey("UsedForDisambiguation"))
				{
					string text = "*";
					WildcardFilter wildcardFilter = (WildcardFilter)item2;
					string systemIndependentValue = wildcardFilter.SystemIndependentValue;
					wildcardFilter.SystemIndependentValue = text + pe.DisplayText + text;
					TryFindFiltered(finderFilters2);
					wildcardFilter.SystemIndependentValue = systemIndependentValue;
				}
			}
			if (1 == CurrentMatches.Count)
			{
				entityInstance = CurrentMatches[0];
			}
		}
		if (CurrentMatches.Count > 1)
		{
			pe.Description = StringResourceManager.GetString((LocStringId)6265);
		}
		if (CurrentMatches.Count == 0)
		{
			pe.Description = StringResourceManager.GetString((LocStringId)6245);
		}
		return EntityInstanceToPickerEntity(entityInstance, pe, isSpecificInstance);
	}

	private void TryFindFiltered(FilterCollection fc)
	{
		IEntityInstanceEnumerator entityInstanceEnumerator = null;
		try
		{
			try
			{
				entityInstanceEnumerator = BdcEntity.FindFiltered(fc, SystemInstance);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(925989428u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling FindFiltered: " + ex.ToString());
			}
			if (entityInstanceEnumerator != null)
			{
				while (entityInstanceEnumerator.MoveNext())
				{
					CurrentMatches.Add(entityInstanceEnumerator.Current);
				}
			}
		}
		finally
		{
			entityInstanceEnumerator?.Close();
		}
	}

	private PickerEntity EntityInstanceToPickerEntity(IEntityInstance iei, PickerEntity pe, bool isSpecificInstance)
	{
		pe.IsResolved = iei != null;
		if (iei != null)
		{
			IList<object> identifierValues = iei.GetIdentifierValues();
			object[] array = new object[identifierValues.Count];
			identifierValues.CopyTo(array, 0);
			pe.Key = EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
			if (!isSpecificInstance)
			{
				iei = BdcEntity.FindSpecific(array, SystemInstance);
			}
			Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor byId = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor.GetById(PrimaryColumnId);
			string name = byId.Name;
			string text = ((iei[name] != null) ? Convert.ToString(iei.GetFormatted(name), CultureInfo.CurrentCulture) : null);
			if (string.IsNullOrEmpty(text))
			{
				text = StringResourceManager.GetString((LocStringId)6244);
			}
			pe.DisplayText = text;
			bool hasComplexFormatting = byId.GetParentTypeDescriptor().GetProperties().ContainsKey("ComplexFormatting");
			SetEntityData(pe.EntityData, iei, PrimaryColumnId, hasComplexFormatting);
			uint[] secondaryColumnsIds = GetSecondaryColumnsIds();
			foreach (uint columnId in secondaryColumnsIds)
			{
				SetEntityData(pe.EntityData, iei, columnId, hasComplexFormatting);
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
		((EntityEditor)this).OnEntityDeserialized(entity);
	}

	protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (CurrentMatches == null || CurrentMatches.Count == 0)
		{
			return null;
		}
		PickerEntity[] array = (PickerEntity[])(object)new PickerEntity[CurrentMatches.Count];
		for (int i = 0; i < CurrentMatches.Count; i = checked(i + 1))
		{
			PickerEntity val = new PickerEntity();
			val.IsResolved = true;
			array[i] = EntityInstanceToPickerEntity(CurrentMatches[i], val, isSpecificInstance: false);
		}
		return array;
	}

	private void SetEntityData(Hashtable entityData, IEntityInstance iei, uint columnId, bool hasComplexFormatting)
	{
		Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor byId = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor.GetById(columnId);
		string text = columnId.ToString(CultureInfo.InvariantCulture);
		string name = byId.Name;
		object obj;
		if (hasComplexFormatting && byId.GetProperties().ContainsKey("FormatString"))
		{
			if (PreserveComplexTypes)
			{
				obj = iei[name];
				entityData["_" + text] = EntityInstanceIdEncoder.EncodeEntityInstanceId(new object[1] { obj });
			}
			else
			{
				obj = iei.GetFormatted(name);
			}
		}
		else
		{
			obj = iei[name];
		}
		entityData[text] = obj;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		((Control)(object)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}
}
