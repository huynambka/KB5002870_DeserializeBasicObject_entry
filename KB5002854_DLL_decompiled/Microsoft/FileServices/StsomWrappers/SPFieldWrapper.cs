using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldWrapper : ISPFieldWrapper
{
	private readonly SPField m_field;

	public string CustomFormatter
	{
		get
		{
			return m_field.CustomFormatter;
		}
		set
		{
			m_field.CustomFormatter = value;
		}
	}

	public string DefaultFormula => m_field.DefaultFormula;

	public string DefaultValue => m_field.DefaultValue;

	public string Description
	{
		get
		{
			return m_field.Description;
		}
		set
		{
			m_field.Description = value;
		}
	}

	public bool EnforceUniqueValues
	{
		get
		{
			return m_field.EnforceUniqueValues;
		}
		set
		{
			m_field.EnforceUniqueValues = value;
		}
	}

	public string Group
	{
		get
		{
			return m_field.Group;
		}
		set
		{
			m_field.Group = value;
		}
	}

	public bool Hidden
	{
		get
		{
			return m_field.Hidden;
		}
		set
		{
			m_field.Hidden = value;
		}
	}

	public Guid Id => m_field.Id;

	public bool Indexed
	{
		get
		{
			return m_field.Indexed;
		}
		set
		{
			m_field.Indexed = value;
		}
	}

	public string InternalName => m_field.InternalName;

	public bool IsLookupStorageMetricsList => m_field.IsLookupStorageMetricsList;

	public bool IsLookupToDocsToStreams => m_field.IsLookupToDocsToStreams;

	public bool ReadOnly
	{
		get
		{
			return m_field.ReadOnlyField;
		}
		set
		{
			m_field.ReadOnlyField = value;
		}
	}

	public bool Reorderable => m_field.Reorderable;

	public bool Required
	{
		get
		{
			return m_field.Required;
		}
		set
		{
			m_field.Required = value;
		}
	}

	public bool ShowInDisplayForm => m_field.ShowInDisplayForm ?? true;

	public string Title
	{
		get
		{
			return m_field.Title;
		}
		set
		{
			m_field.Title = value;
		}
	}

	public SPFieldType Type => m_field.Type;

	public string ValidationFormula => m_field.ValidationFormula;

	internal SPField WrappedField => m_field;

	public SPFieldWrapper(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		m_field = field;
	}

	public static ISPFieldWrapper GetField(SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected I4, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		SPFieldType type = field.Type;
		return (type - 2) switch
		{
			6 => new SPFieldBooleanWrapper((SPFieldBoolean)field), 
			15 => new SPFieldCalculatedWrapper((SPFieldCalculated)field), 
			4 => new SPFieldChoiceWrapper((SPFieldChoice)field), 
			8 => new SPFieldCurrencyWrapper((SPFieldCurrency)field), 
			2 => new SPFieldDateTimeWrapper((SPFieldDateTime)field), 
			5 => new SPFieldLookupWrapper((SPFieldLookup)field), 
			13 => new SPFieldMultiChoiceWrapper((SPFieldMultiChoice)field), 
			1 => new SPFieldMultiLineTextWrapper((SPFieldMultiLineText)field), 
			7 => new SPFieldNumberWrapper((SPFieldNumber)field), 
			0 => new SPFieldTextWrapper((SPFieldText)field), 
			18 => new SPFieldUserWrapper((SPFieldUser)field), 
			_ => new SPFieldWrapper(field), 
		};
	}

	public static IEnumerable<ISPFieldWrapper> GetFields(SPFieldCollection fieldCollection)
	{
		foreach (SPField item in (SPBaseCollection)fieldCollection)
		{
			SPField field = item;
			yield return GetField(field);
		}
	}

	public void Delete()
	{
		m_field.Delete();
	}

	public object GetFieldValue(string value)
	{
		return m_field.GetFieldValue(value);
	}

	public void Update()
	{
		m_field.Update();
	}
}
