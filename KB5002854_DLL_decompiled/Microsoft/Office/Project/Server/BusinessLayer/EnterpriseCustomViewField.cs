using System;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
public class EnterpriseCustomViewField : ViewField, ICustomFieldDefinitionDataProvider
{
	public bool IsFormula { get; set; }

	public bool IsGraphicalIndicator { get; set; }

	public bool ShowGraphicalIndicatorToolTip { get; set; }

	public bool IsLeafOnly { get; set; }

	public bool IsRequired { get; set; }

	public CustomField.SummaryRollup SummaryRollup { get; set; }

	public string Formula { get; set; }

	public Guid? SecondaryUid { get; set; }

	public string Name { get; set; }

	public object DefaultValue { get; set; }

	public CustomFieldEntityType EntityType { get; set; }

	public int PropId { get; set; }

	public int? SecondaryPropId { get; set; }

	public bool IsSecondaryField { get; set; }

	public bool IsEnterprise => true;

	public bool IsAggregate => false;

	public bool HasDefaultValue => DefaultValue != null;

	public EnterpriseCustomViewField()
	{
	}

	public EnterpriseCustomViewField(ViewFieldsDataSet.ViewFieldsRow viewRow)
	{
		base.SQLName = viewRow.GetValue<string>("WFIELD_NAME_SQL");
		base.TableUid = viewRow.GetValue<Guid?>("WTABLE_UID");
		base.Uid = viewRow.WFIELD_UID;
		base.FieldType = ViewConstants.FieldType.EnterpriseCustomField;
		IsFormula = viewRow.GetValue<bool>("WFIELD_IS_FORMULA");
		IsGraphicalIndicator = viewRow.GetValue<bool>("WFIELD_IS_GRAPHICAL_INDICATOR");
		ShowGraphicalIndicatorToolTip = viewRow.GetValue<bool>("WFIELD_SHOW_GRAPHICAL_INDICATOR_TOOLTIPS");
		base.IsMultiValue = viewRow.GetValue<bool>("WFIELD_IS_MULTI_VALUE");
		base.LookupTableUid = viewRow.GetValue<Guid?>("WFIELD_LOOKUP_TABLE_UID");
		EntityType = CustomFields.GetCustomFieldTypeFromTableUid(viewRow.WTABLE_UID);
		base.SQLName = base.Uid.ToString(string.Empty, CultureInfo.InvariantCulture);
		Name = viewRow.WFIELD_NAME_SQL;
		IsLeafOnly = viewRow.GetValue<bool>("MD_PROP_IS_LEAF_NODE_ONLY");
		IsRequired = viewRow.GetValue<bool>("MD_PROP_IS_REQUIRED");
		SummaryRollup = (CustomField.SummaryRollup)viewRow.GetValue<int>("MD_AGGREGATION_TYPE_ENUM");
		Formula = viewRow.GetValue<string>("MD_PROP_FORMULA");
		SecondaryUid = viewRow.GetValue<Guid?>("MD_PROP_UID_SECONDARY");
		DefaultValue = viewRow.GetValue<Guid?>("MD_PROP_DEFAULT_VALUE");
		base.IsMultilineText = viewRow.GetValue<bool>("WFIELD_IS_MULTILINE_TEXT");
		PropId = viewRow.GetValue<int>("MD_PROP_ID");
		SecondaryPropId = viewRow.GetValue<int?>("MD_PROP_ID_SECONDARY");
		base.ConvString = viewRow.WFIELD_NAME_SQL;
		IsSecondaryField = false;
		try
		{
			base.ConvType = (ConversionType)Enum.ToObject(typeof(ConversionType), viewRow.WFIELD_TEXTCONV_TYPE);
		}
		catch (ArgumentException)
		{
		}
	}

	public EnterpriseCustomViewField CreateSecondaryRow()
	{
		if (!SecondaryUid.HasValue)
		{
			return null;
		}
		EnterpriseCustomViewField enterpriseCustomViewField = new EnterpriseCustomViewField();
		enterpriseCustomViewField.Uid = SecondaryUid.Value;
		enterpriseCustomViewField.SecondaryUid = null;
		enterpriseCustomViewField.TableUid = ViewConstants.ViewAssignmentTableUid;
		enterpriseCustomViewField.IsSecondaryField = true;
		enterpriseCustomViewField.ConvString = base.ConvString;
		enterpriseCustomViewField.ConvType = base.ConvType;
		enterpriseCustomViewField.FieldType = base.FieldType;
		enterpriseCustomViewField.DefaultValue = DefaultValue;
		enterpriseCustomViewField.EntityType = EntityType;
		enterpriseCustomViewField.Formula = Formula;
		enterpriseCustomViewField.IsFormula = IsFormula;
		enterpriseCustomViewField.IsGraphicalIndicator = IsGraphicalIndicator;
		enterpriseCustomViewField.IsLeafOnly = IsLeafOnly;
		enterpriseCustomViewField.IsMultilineText = base.IsMultilineText;
		enterpriseCustomViewField.IsMultiValue = base.IsMultiValue;
		enterpriseCustomViewField.IsRequired = IsRequired;
		enterpriseCustomViewField.Name = Name;
		enterpriseCustomViewField.PropId = PropId;
		enterpriseCustomViewField.ShowGraphicalIndicatorToolTip = ShowGraphicalIndicatorToolTip;
		enterpriseCustomViewField.SQLName = SecondaryUid.Value.ToString(string.Empty, CultureInfo.InvariantCulture);
		enterpriseCustomViewField.SummaryRollup = SummaryRollup;
		enterpriseCustomViewField.LookupTableUid = base.LookupTableUid;
		enterpriseCustomViewField.SecondaryPropId = SecondaryPropId;
		return enterpriseCustomViewField;
	}

	public override void PopulateDataRow(DataRow dr)
	{
		base.PopulateDataRow(dr);
		ViewField.TryAssignValue(dr, "WFIELD_IS_FORMULA", IsFormula);
		ViewField.TryAssignValue(dr, "WFIELD_IS_GRAPHICAL_INDICATOR", IsGraphicalIndicator);
		ViewField.TryAssignValue(dr, "WFIELD_IS_MULTI_VALUE", base.IsMultiValue);
		ViewField.TryAssignValue(dr, "WFIELD_TEXTCONV_TYPE", base.ConvType);
		ViewField.TryAssignValue(dr, "WFIELD_IS_CUSTOM_FIELD", 1);
		ViewField.TryAssignValue(dr, "WFIELD_LOOKUP_TABLE_UID", base.LookupTableUid);
		ViewField.TryAssignValue(dr, "WFIELD_IS_MULTILINE_TEXT", base.IsMultilineText);
	}

	[SpecialName]
	bool ICustomFieldDefinitionDataProvider.get_IsMultiValue()
	{
		return base.IsMultiValue;
	}

	[SpecialName]
	ConversionType? ICustomFieldDefinitionDataProvider.get_ConvType()
	{
		return base.ConvType;
	}

	[SpecialName]
	Guid? ICustomFieldDefinitionDataProvider.get_LookupTableUid()
	{
		return base.LookupTableUid;
	}
}
