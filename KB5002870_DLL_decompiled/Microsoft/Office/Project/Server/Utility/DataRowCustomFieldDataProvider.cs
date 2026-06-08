using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Utility;

internal class DataRowCustomFieldDataProvider : ICustomFieldDefinitionDataProvider
{
	private CustomFieldDataSet.CustomFieldsRow _cfRow;

	public bool IsMultiValue => _cfRow.MD_PROP_MAX_VALUES > 1;

	public bool IsGraphicalIndicator
	{
		get
		{
			if (_cfRow.IsMD_PROP_GRAPHICAL_INDICATORNull() && _cfRow.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull())
			{
				return !_cfRow.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull();
			}
			return true;
		}
	}

	public bool ShowGraphicalIndicatorToolTip => _cfRow.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP;

	public ConversionType? ConvType => (ConversionType)Enum.ToObject(typeof(ConversionType), _cfRow.MD_PROP_TYPE_ENUM);

	public Guid Uid => _cfRow.MD_PROP_UID;

	public Guid? LookupTableUid
	{
		get
		{
			if (!_cfRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				return _cfRow.MD_LOOKUP_TABLE_UID;
			}
			return null;
		}
	}

	public bool IsLeafOnly
	{
		get
		{
			if (!_cfRow.IsMD_PROP_IS_LEAF_NODE_ONLYNull())
			{
				return _cfRow.MD_PROP_IS_LEAF_NODE_ONLY;
			}
			return false;
		}
	}

	public bool IsRequired
	{
		get
		{
			if (!_cfRow.IsMD_PROP_IS_REQUIREDNull())
			{
				return _cfRow.MD_PROP_IS_REQUIRED;
			}
			return false;
		}
	}

	public CustomField.SummaryRollup SummaryRollup => (CustomField.SummaryRollup)_cfRow.MD_AGGREGATION_TYPE_ENUM;

	public string Formula
	{
		get
		{
			if (_cfRow.IsMD_PROP_FORMULANull())
			{
				return null;
			}
			return _cfRow.MD_PROP_FORMULA;
		}
	}

	public Guid? SecondaryUid
	{
		get
		{
			if (_cfRow.IsMD_PROP_UID_SECONDARYNull())
			{
				return null;
			}
			return _cfRow.MD_PROP_UID_SECONDARY;
		}
	}

	public bool IsEnterprise { get; protected set; }

	public bool IsAggregate => false;

	public string Name => _cfRow.MD_PROP_NAME;

	public object DefaultValue => _cfRow.IsMD_PROP_DEFAULT_VALUENull() ? new Guid?(_cfRow.MD_PROP_DEFAULT_VALUE) : ((Guid?)null);

	public bool HasDefaultValue => _cfRow.IsMD_PROP_DEFAULT_VALUENull();

	public CustomFieldEntityType EntityType
	{
		get
		{
			Guid? value = _cfRow.GetValue<Guid?>("MD_ENT_TYPE_UID");
			if (!value.HasValue)
			{
				return CustomFieldEntityType.None;
			}
			return CustomFields.GetCustomFieldTypeFromTableUid(value.Value);
		}
	}

	public int PropId => _cfRow.MD_PROP_ID;

	public int? SecondaryPropId
	{
		get
		{
			if (_cfRow.IsMD_PROP_ID_SECONDARYNull())
			{
				return null;
			}
			return _cfRow.MD_PROP_ID_SECONDARY;
		}
	}

	public DataRowCustomFieldDataProvider(CustomFieldDataSet.CustomFieldsRow row, bool isEnterprise)
	{
		_cfRow = row;
		IsEnterprise = isEnterprise;
	}
}
