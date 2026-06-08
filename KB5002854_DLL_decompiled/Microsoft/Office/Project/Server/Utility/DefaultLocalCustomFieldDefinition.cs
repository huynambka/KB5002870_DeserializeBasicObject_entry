using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility;

internal class DefaultLocalCustomFieldDefinition : ICustomFieldDefinitionDataProvider
{
	private ConversionType _convType;

	private Guid _mdPropUid;

	public bool IsMultiValue => false;

	public bool IsGraphicalIndicator => false;

	public bool ShowGraphicalIndicatorToolTip => true;

	public bool IsLeafOnly => false;

	public bool IsRequired => false;

	public ConversionType? ConvType => _convType;

	public Guid Uid
	{
		get
		{
			Guid? localCFMdPropUidFromSeconaryUid = CustomFields.GetLocalCFMdPropUidFromSeconaryUid(_mdPropUid);
			if (!localCFMdPropUidFromSeconaryUid.HasValue)
			{
				return _mdPropUid;
			}
			return localCFMdPropUidFromSeconaryUid.Value;
		}
	}

	public int PropId => CustomFields.ConvertMdPropUidToMdPropId(_mdPropUid);

	public Guid? SecondaryUid
	{
		get
		{
			if (CustomFields.GetLocalCFMdPropUidFromSeconaryUid(_mdPropUid).HasValue)
			{
				return _mdPropUid;
			}
			return null;
		}
	}

	public int? SecondaryPropId
	{
		get
		{
			Guid? secondaryUid = SecondaryUid;
			if (secondaryUid.HasValue)
			{
				return CustomFields.ConvertMdPropUidToMdPropId(secondaryUid.Value);
			}
			return null;
		}
	}

	public Guid? LookupTableUid => null;

	public string Formula => null;

	public CustomField.SummaryRollup SummaryRollup => CustomField.SummaryRollup.None;

	public bool IsEnterprise => false;

	public bool IsAggregate => false;

	public string Name
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public object DefaultValue => null;

	public bool HasDefaultValue => false;

	public CustomFieldEntityType EntityType { get; private set; }

	public DefaultLocalCustomFieldDefinition(Guid mdPropUid)
	{
		if (!CustomFields.IsLocalCustomField(mdPropUid))
		{
			throw new ArgumentException("mdPropUid");
		}
		_mdPropUid = mdPropUid;
		_convType = CustomFields.GetConversionTypeForLocalCustomField(mdPropUid).Value;
		EntityType = CustomFields.GetLocalCustomFieldType(mdPropUid);
	}
}
