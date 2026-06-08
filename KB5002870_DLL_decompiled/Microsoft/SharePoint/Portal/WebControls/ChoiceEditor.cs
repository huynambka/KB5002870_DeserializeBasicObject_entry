using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is deprecated for Taxonomy Control")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[ValidationProperty("Values")]
public sealed class ChoiceEditor : EntityEditorWithPicker
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct ChoiceColumn
	{
		public const string Value = "Value";
	}

	private bool m_ShowAdd = true;

	private bool m_AllowAdd = true;

	private Property m_Property;

	private Dictionary<string, PickerEntity[]> m_dictMoreMatches = new Dictionary<string, PickerEntity[]>(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));

	private Dictionary<string, bool> m_dictExactMatch = new Dictionary<string, bool>(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));

	public override string CheckItemToolTip => string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6490), new object[1] { Property.DisplayName });

	public override string BrowseButtonToolTip => string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7330), new object[1] { Property.DisplayName });

	public Property Property
	{
		get
		{
			return m_Property;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)7271));
			}
			m_Property = value;
			((EntityEditor)this).MultiSelect = value.IsMultivalued;
			((EntityEditor)this).EntitySeparators = Property.GetInputSeparators(value.Separator);
			((EntityEditor)this).Title = m_Property.DisplayName;
			if (m_Property.ChoiceType == ChoiceTypes.Off || m_Property.ChoiceType == ChoiceTypes.None)
			{
				((EntityEditorWithPicker)this).ShowButtons = false;
			}
			if (m_Property.ChoiceType == ChoiceTypes.Open && ((Control)(object)this).FindControl("checkNames") is HyperLink hyperLink)
			{
				hyperLink.Style.Add("display", "none");
			}
			UpdateCustomProperty();
		}
	}

	public ReadOnlyCollection<object> Values => new ReadOnlyCollection<object>(GetResolvedEntityValues());

	public override string NoMatchesText => StringResourceManager.GetString((LocStringId)6488);

	public override string MoreItemsText => StringResourceManager.GetString((LocStringId)6489);

	public bool ShowAdd
	{
		get
		{
			return m_ShowAdd;
		}
		set
		{
			m_ShowAdd = value;
		}
	}

	public bool AllowAdd
	{
		get
		{
			return m_AllowAdd;
		}
		set
		{
			m_AllowAdd = value;
		}
	}

	public void SetValues(object[] values)
	{
		((EntityEditor)this).UpdateEntities(GetMultivalueEntities(values));
	}

	private ArrayList GetMultivalueEntities(object[] multiValue)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		int num = ((multiValue != null && multiValue.Length != 0) ? multiValue.Length : 0);
		List<PickerEntity> list = new List<PickerEntity>(num);
		for (int i = 0; i < num; i = checked(i + 1))
		{
			PickerEntity val = new PickerEntity();
			val.Key = (string)multiValue[i];
			val.IsResolved = true;
			list.Add(((EntityEditor)this).ValidateEntity(val));
		}
		return new ArrayList(list);
	}

	private string[] GetResolvedEntityValues()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		ArrayList resolvedEntities = ((EntityEditor)this).ResolvedEntities;
		List<string> list = new List<string>(resolvedEntities.Count);
		foreach (PickerEntity item in resolvedEntities)
		{
			PickerEntity val = item;
			list.Add(val.Key);
		}
		return list.ToArray();
	}

	private void UpdateCustomProperty()
	{
		((EntityEditor)this).CustomProperty = Property.Name;
	}

	private PickerEntity[] FindEntity(string key)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		List<PickerEntity> list = new List<PickerEntity>();
		string[] array = m_Property.ChoiceList.FindTerms(key, ChoiceListSearchOption.StartsWith);
		string[] array2 = array;
		foreach (string text in array2)
		{
			PickerEntity val = new PickerEntity();
			val.Key = text;
			val.DisplayText = text;
			val.IsResolved = true;
			list.Add(val);
		}
		return list.ToArray();
	}

	protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		if (m_dictMoreMatches.ContainsKey(unresolvedText))
		{
			return m_dictMoreMatches[unresolvedText];
		}
		return null;
	}

	public ChoiceEditor()
	{
		((EntityEditorWithPicker)this).PickerDialogType = typeof(ChoiceDialog);
		((EntityEditor)this).AllowTypeIn = true;
		((EntityEditor)this).ValidatorEnabled = true;
		((EntityEditor)this).Title = StringResourceManager.GetString((LocStringId)7067);
		((EntityEditorWithPicker)this).CheckButtonImageName = "/_layouts/images/checkvalues.gif";
		((EntityEditorWithPicker)this).BrowseButtonImageName = "/_layouts/images/choicebrowse.gif";
		((EntityEditorWithPicker)this).DialogTitle = StringResourceManager.GetString((LocStringId)6484);
	}

	public ChoiceEditor(Property property)
		: this()
	{
		Property = property;
	}

	public override PickerEntity ValidateEntity(PickerEntity entity)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (entity.IsResolved)
		{
			return entity;
		}
		if (m_Property.ChoiceType == ChoiceTypes.None || m_Property.ChoiceType == ChoiceTypes.Off)
		{
			try
			{
				UserProfileManager userProfileManager = new UserProfileManager();
				PropertyDataType propertyDataType = userProfileManager.PropertyDataTypes[m_Property.Type];
				if (propertyDataType.IsURL)
				{
					UserProfileGlobal.ValidatedUrl(entity.Key);
				}
				entity.DisplayText = entity.Key;
				entity.IsResolved = true;
			}
			catch (PropertyInvalidValueException)
			{
				entity.IsResolved = false;
				entity.Description = StringResourceManager.GetString((LocStringId)2011);
			}
			catch (PropertyInvalidFormatException)
			{
				entity.IsResolved = false;
				entity.Description = StringResourceManager.GetString((LocStringId)2011);
			}
		}
		else
		{
			PickerEntity[] array = FindEntity(entity.Key);
			if (array.Length == 1 && string.Compare(array[0].Key, entity.Key, StringComparison.OrdinalIgnoreCase) == 0)
			{
				entity = array[0];
			}
			else if (array.Length == 0)
			{
				entity.Description = StringResourceManager.GetString((LocStringId)6479);
				if (m_Property.ChoiceType == ChoiceTypes.Open && AllowAdd)
				{
					entity.DisplayText = entity.Key;
					entity.IsResolved = true;
				}
			}
			else
			{
				if (m_Property.ChoiceType == ChoiceTypes.Open)
				{
					PickerEntity[] array2 = array;
					foreach (PickerEntity val in array2)
					{
						if (string.Compare(val.Key, entity.Key, StringComparison.OrdinalIgnoreCase) == 0)
						{
							m_dictExactMatch.Add(entity.Key, value: true);
							break;
						}
					}
					if (!m_dictExactMatch.ContainsKey(entity.Key))
					{
						List<PickerEntity> list = new List<PickerEntity>(checked(array.Length + 1));
						PickerEntity val2 = new PickerEntity();
						val2.Key = entity.Key;
						val2.DisplayText = entity.DisplayText;
						val2.IsResolved = true;
						list.Add(val2);
						list.AddRange(array);
						array = list.ToArray();
					}
				}
				m_dictMoreMatches.Add(entity.Key, array);
				entity.Clear();
				if (((EntityEditor)this).PreferContentEditableDiv)
				{
					entity.Description = StringResourceManager.GetString((LocStringId)6482);
				}
				else if (((EntityEditor)this).IsIE55Plus())
				{
					entity.Description = StringResourceManager.GetString((LocStringId)6482);
				}
				else
				{
					entity.Description = StringResourceManager.GetString((LocStringId)6483);
				}
			}
		}
		return entity;
	}
}
