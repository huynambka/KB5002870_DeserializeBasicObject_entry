using System;
using System.Collections.Generic;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "columnDefinition", RequiredRight = ResourceRight.None, ServerTypeId = "d68df88b-1ede-4d06-a6c9-477c9d65619c", ClientLibraryTargets = ClientLibraryTargets.RESTful, DeleteMethodClientName = "Delete", EntityKeyPropertyNames = "Id", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "Update")]
internal class ColumnDefinition
{
	private readonly ISPFieldWrapper m_spFieldWrapper;

	private readonly ISPFieldWrapperSource m_spFieldWrapperSource;

	private bool? m_enforceUniqueValues;

	private bool? m_hidden;

	private bool? m_indexed;

	private bool? m_readOnly;

	private bool? m_required;

	[ClientCallableProperty(Name = "boolean", RequiredRight = ResourceRight.None)]
	public BooleanColumnFacet Boolean { get; set; }

	[ClientCallableProperty(Name = "calculated", RequiredRight = ResourceRight.None)]
	public CalculatedColumnFacet Calculated { get; set; }

	[ClientCallableProperty(Name = "choice", RequiredRight = ResourceRight.None)]
	public ChoiceColumnFacet Choice { get; set; }

	[ClientCallableProperty(Name = "columnGroup", RequiredRight = ResourceRight.None)]
	public string ColumnGroup { get; set; }

	[ClientCallableProperty(Name = "currency", RequiredRight = ResourceRight.None)]
	public CurrencyColumnFacet Currency { get; set; }

	[ClientCallableProperty(Name = "customFormatter", RequiredRight = ResourceRight.None)]
	public string CustomFormatter { get; set; }

	[ClientCallableProperty(Name = "dateTime", RequiredRight = ResourceRight.None)]
	public DateTimeColumnFacet DateTime { get; set; }

	[ClientCallableProperty(Name = "defaultValue", RequiredRight = ResourceRight.None)]
	public DefaultColumnValueFacet DefaultValue { get; set; }

	[ClientCallableProperty(Name = "description", RequiredRight = ResourceRight.None)]
	public string Description { get; set; }

	[ClientCallableProperty(Name = "displayName", RequiredRight = ResourceRight.None)]
	public string DisplayName { get; set; }

	[ClientCallableProperty(Name = "enforceUniqueValues", RequiredRight = ResourceRight.None)]
	public bool EnforceUniqueValues
	{
		get
		{
			return m_enforceUniqueValues == true;
		}
		set
		{
			m_enforceUniqueValues = value;
		}
	}

	[ClientCallableProperty(Name = "hidden", RequiredRight = ResourceRight.None)]
	public bool Hidden
	{
		get
		{
			return m_hidden == true;
		}
		set
		{
			m_hidden = value;
		}
	}

	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None)]
	public string Id { get; set; }

	[ClientCallableProperty(Name = "indexed", RequiredRight = ResourceRight.None)]
	public bool Indexed
	{
		get
		{
			return m_indexed == true;
		}
		set
		{
			m_indexed = value;
		}
	}

	[ClientCallableProperty(Name = "lookup", RequiredRight = ResourceRight.None)]
	public LookupColumnFacet Lookup { get; set; }

	[ClientCallableProperty(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name { get; set; }

	[ClientCallableInstanceAnnotation("name", "conflictBehavior", "When used on a PUT or POST call that sets metadata and content, specifies what to do if an existing file with the same name already exists. Possible values are 'fail' (default) or 'replace'.", "oneDrive.columnDefinition")]
	public string NameConflictBehavior { get; set; }

	[ClientCallableProperty(Name = "number", RequiredRight = ResourceRight.None)]
	public NumberColumnFacet Number { get; set; }

	[ClientCallableProperty(Name = "personOrGroup", RequiredRight = ResourceRight.None)]
	public PersonOrGroupColumnFacet PersonOrGroup { get; set; }

	[ClientCallableProperty(Name = "readOnly", RequiredRight = ResourceRight.None)]
	public bool ReadOnly
	{
		get
		{
			return m_readOnly == true;
		}
		set
		{
			m_readOnly = value;
		}
	}

	[ClientCallableProperty(Name = "required", RequiredRight = ResourceRight.None)]
	public bool Required
	{
		get
		{
			return m_required == true;
		}
		set
		{
			m_required = value;
		}
	}

	[ClientCallableProperty(Name = "text", RequiredRight = ResourceRight.None)]
	public TextColumnFacet Text { get; set; }

	public Uri UrlPath { get; private set; }

	internal SPFieldType? Type
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			SPFieldType? result = null;
			foreach (BaseColumnFacet allColumnFacet in AllColumnFacets)
			{
				if (allColumnFacet != null)
				{
					num++;
					result = allColumnFacet.Type;
				}
			}
			if (num > 1)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Unable to determine column type - ambiguous data was provided");
			}
			return result;
		}
	}

	private IEnumerable<BaseColumnFacet> AllColumnFacets
	{
		get
		{
			yield return Boolean;
			yield return Calculated;
			yield return Choice;
			yield return DateTime;
			yield return Lookup;
			yield return Number;
			yield return PersonOrGroup;
			yield return Text;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ColumnDefinition()
	{
	}

	public ColumnDefinition(Dictionary<string, IClientValue> values)
		: this(new DictionaryAdapter<string, IClientValue, object>(values))
	{
	}

	public ColumnDefinition(IDictionary<string, object> values)
	{
		Boolean = FileServiceHelper.GetValueOrNull<BooleanColumnFacet>(values, "boolean");
		Calculated = FileServiceHelper.GetValueOrNull<CalculatedColumnFacet>(values, "calculated");
		Choice = FileServiceHelper.GetValueOrNull<ChoiceColumnFacet>(values, "choice");
		ColumnGroup = FileServiceHelper.GetValueOrNull<string>(values, "columnGroup");
		Currency = FileServiceHelper.GetValueOrNull<CurrencyColumnFacet>(values, "currency");
		CustomFormatter = FileServiceHelper.GetValueOrNull<string>(values, "customFormatter");
		DateTime = FileServiceHelper.GetValueOrNull<DateTimeColumnFacet>(values, "dateTime");
		DefaultValue = FileServiceHelper.GetValueOrNull<DefaultColumnValueFacet>(values, "defaultValue");
		Description = FileServiceHelper.GetValueOrNull<string>(values, "description");
		DisplayName = FileServiceHelper.GetValueOrNull<string>(values, "displayName");
		m_enforceUniqueValues = FileServiceHelper.GetValueOrNullable<bool>(values, "enforceUniqueValues");
		m_hidden = FileServiceHelper.GetValueOrNullable<bool>(values, "hidden");
		Id = FileServiceHelper.GetValueOrNull<string>(values, "id");
		m_indexed = FileServiceHelper.GetValueOrNullable<bool>(values, "indexed");
		Lookup = FileServiceHelper.GetValueOrNull<LookupColumnFacet>(values, "lookup");
		Name = FileServiceHelper.GetValueOrNull<string>(values, "name");
		Number = FileServiceHelper.GetValueOrNull<NumberColumnFacet>(values, "number");
		PersonOrGroup = FileServiceHelper.GetValueOrNull<PersonOrGroupColumnFacet>(values, "personOrGroup");
		m_readOnly = FileServiceHelper.GetValueOrNullable<bool>(values, "readOnly");
		m_required = FileServiceHelper.GetValueOrNullable<bool>(values, "required");
		Text = FileServiceHelper.GetValueOrNull<TextColumnFacet>(values, "text");
	}

	public ColumnDefinition(Uri parentUrlPath, ISPFieldWrapper spFieldWrapper, ISPFieldWrapperSource spFieldWrapperSource)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected I4, but got Unknown
		if (spFieldWrapper == null)
		{
			throw new ArgumentNullException("spFieldWrapper");
		}
		if (spFieldWrapperSource == null)
		{
			throw new ArgumentNullException("spFieldWrapperSource");
		}
		m_spFieldWrapper = spFieldWrapper;
		m_spFieldWrapperSource = spFieldWrapperSource;
		if (spFieldWrapper.DefaultFormula != null || spFieldWrapper.DefaultValue != null)
		{
			DefaultValue = new DefaultColumnValueFacet
			{
				Formula = spFieldWrapper.DefaultFormula,
				Value = spFieldWrapper.DefaultValue
			};
		}
		ColumnGroup = spFieldWrapper.Group;
		CustomFormatter = spFieldWrapper.CustomFormatter;
		Description = spFieldWrapper.Description;
		DisplayName = spFieldWrapper.Title;
		EnforceUniqueValues = spFieldWrapper.EnforceUniqueValues;
		Hidden = spFieldWrapper.Hidden;
		Id = spFieldWrapper.Id.ToString();
		Indexed = spFieldWrapper.Indexed;
		Name = spFieldWrapper.InternalName;
		ReadOnly = spFieldWrapper.ReadOnly;
		Required = spFieldWrapper.Required;
		SPFieldType type = spFieldWrapper.Type;
		switch (type - 2)
		{
		case 6:
			Boolean = new BooleanColumnFacet((ISPFieldBooleanWrapper)spFieldWrapper);
			break;
		case 15:
			Calculated = new CalculatedColumnFacet((ISPFieldCalculatedWrapper)spFieldWrapper);
			break;
		case 4:
			Choice = new ChoiceColumnFacet((ISPFieldChoiceWrapper)spFieldWrapper);
			break;
		case 8:
			Currency = new CurrencyColumnFacet((ISPFieldCurrencyWrapper)spFieldWrapper);
			break;
		case 2:
			DateTime = new DateTimeColumnFacet((ISPFieldDateTimeWrapper)spFieldWrapper);
			break;
		case 5:
			Lookup = new LookupColumnFacet((ISPFieldLookupWrapper)spFieldWrapper);
			break;
		case 13:
			Choice = new ChoiceColumnFacet((ISPFieldMultiChoiceWrapper)spFieldWrapper);
			break;
		case 1:
			Text = new TextColumnFacet((ISPFieldMultiLineTextWrapper)spFieldWrapper);
			break;
		case 7:
			Number = new NumberColumnFacet((ISPFieldNumberWrapper)spFieldWrapper);
			break;
		case 0:
			Text = new TextColumnFacet((ISPFieldTextWrapper)spFieldWrapper);
			break;
		case 18:
			PersonOrGroup = new PersonOrGroupColumnFacet((ISPFieldUserWrapper)spFieldWrapper);
			break;
		}
		if (parentUrlPath != null)
		{
			UrlPath = new Uri(SPUrlUtility.CombineUrl(new string[3] { parentUrlPath.OriginalString, "columns", Id }), UriKind.Relative);
		}
	}

	public void ApplyTo(ISPFieldWrapper field)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Type.HasValue && Type.GetValueOrDefault() != field.Type)
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Provided data is not compatible with target field type");
		}
		if (ColumnGroup != null)
		{
			field.Group = ColumnGroup;
		}
		if (CustomFormatter != null)
		{
			field.CustomFormatter = CustomFormatter;
		}
		if (Description != null)
		{
			field.Description = Description;
		}
		if (DisplayName != null)
		{
			field.Title = DisplayName;
		}
		if (m_enforceUniqueValues.HasValue)
		{
			field.EnforceUniqueValues = m_enforceUniqueValues == true;
		}
		if (m_hidden.HasValue)
		{
			field.Hidden = m_hidden == true;
		}
		if (m_indexed.HasValue)
		{
			field.Indexed = m_indexed == true;
		}
		if (m_readOnly.HasValue)
		{
			field.ReadOnly = m_readOnly == true;
		}
		if (m_required.HasValue)
		{
			field.Required = m_required == true;
		}
		foreach (BaseColumnFacet allColumnFacet in AllColumnFacets)
		{
			allColumnFacet?.ApplyTo(field);
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public void Delete()
	{
		AssertWrappers();
		m_spFieldWrapper.Delete();
		m_spFieldWrapperSource.Update();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ColumnDefinition Update(ColumnDefinition columnDefinition)
	{
		AssertWrappers();
		columnDefinition.ApplyTo(m_spFieldWrapper);
		m_spFieldWrapper.Update();
		m_spFieldWrapperSource.Update();
		ColumnDefinition columnDefinition2 = new ColumnDefinition(null, m_spFieldWrapper, m_spFieldWrapperSource);
		columnDefinition2.UrlPath = UrlPath;
		return columnDefinition2;
	}

	private void AssertWrappers()
	{
		if (m_spFieldWrapper == null || m_spFieldWrapperSource == null)
		{
			throw new InvalidOperationException("ColumnDefinition does not have the required state to perform this operation");
		}
	}
}
