using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "02AE9608-FBBC-43BC-8576-DC07DCF4C8D5", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(CustomFieldDefinitionObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/CustomFields('{fieldid}')")]
public class CustomField : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/CustomFields('{fieldid}')";

	private const string _idPrefix = "Custom_";

	private Lazy<Uri> _urlPath;

	private Lazy<Entity> _entityType;

	private Lazy<LookupEntryCollection> _entries;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(18)
	{
		{ "MD_PROP_MAX_VALUES", "LookupAllowMultiSelect" },
		{ "MD_PROP_DEFAULT_VALUE", "LookupDefaultValue" },
		{ "MD_PROP_NAME", "Name" },
		{ "MD_AGGREGATION_TYPE_ENUM", "RollupType" },
		{ "MD_PROP_TYPE_ENUM", "FieldType" },
		{ "MD_PROP_FORMULA", "Formula" },
		{ "MD_PROP_GRAPHICAL_INDICATOR", "GraphicalIndicatorNonSummary" },
		{ "MD_PROP_SUMM_GRAPHICAL_INDICATOR", "GraphicalIndicatorSummary" },
		{ "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR", "GraphicalIndicatorProjectSummary" },
		{ "MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP", "ShowToolTip" },
		{ "MD_PROP_DESCRIPTION", "Description" },
		{ "MD_PROP_IS_REQUIRED", "IsRequired" },
		{ "MD_PROP_IS_WORKFLOW_CONTROLLED", "IsWorkflowControlled" },
		{ "MD_PROP_IS_EDITABLE_IN_VISIBILITY", "IsEditableInVisibility" },
		{ "MD_PROP_IS_MULTILINE_TEXT", "IsMultilineText" },
		{ "MD_PROP_ROLLDOWN_TO_ASSN", "RollsDownToAssignments" },
		{ "APP_ENTITY_UID", "AppAlternateId" },
		{ "MD_PROP_DEPARTMENT_UID", "DepartmentId" }
	});

	internal CustomFieldDataSet.CustomFieldsRow FieldRow { get; set; }

	[ClientCallableProperty]
	public virtual string InternalName => FormatId(base.ClientId);

	internal Uri UrlPath => _urlPath.Value;

	internal virtual string ObjectId => base.ClientId.ToString(null, CultureInfo.InvariantCulture);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid EntityTypeId => default(Guid);

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid LookupTableId => default(Guid);

	internal Filter.PropertyTypeEnum PropertyType
	{
		get
		{
			if (LookupTable != null)
			{
				return Filter.PropertyTypeEnum.CodeValue;
			}
			switch (FieldType)
			{
			case Microsoft.Office.Project.Server.Library.CustomField.Type.COST:
			case Microsoft.Office.Project.Server.Library.CustomField.Type.NUMBER:
				return Filter.PropertyTypeEnum.NumValue;
			case Microsoft.Office.Project.Server.Library.CustomField.Type.DATE:
			case Microsoft.Office.Project.Server.Library.CustomField.Type.FINISHDATE:
				return Filter.PropertyTypeEnum.DateValue;
			case Microsoft.Office.Project.Server.Library.CustomField.Type.FLAG:
				return Filter.PropertyTypeEnum.FlagValue;
			case Microsoft.Office.Project.Server.Library.CustomField.Type.DURATION:
				return Filter.PropertyTypeEnum.DurValue;
			default:
				return Filter.PropertyTypeEnum.TextValue;
			}
		}
	}

	internal Filter.MatchType MatchType
	{
		get
		{
			if (LookupTable != null && LookupAllowMultiSelect)
			{
				return Filter.MatchType.MultiValueAny;
			}
			return Filter.MatchType.SingleValue;
		}
	}

	[ClientCallableProperty]
	public Entity EntityType => _entityType.Value;

	[ClientCallableProperty]
	public virtual LookupTable LookupTable
	{
		get
		{
			if (!FieldRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				return LookupTableCollection.Instance.GetByGuid(FieldRow.MD_LOOKUP_TABLE_UID);
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				FieldRow.SetMD_LOOKUP_TABLE_UIDNull();
			}
			else
			{
				FieldRow.MD_LOOKUP_TABLE_UID = value.Id;
			}
		}
	}

	[ClientCallableProperty]
	public LookupEntryCollection LookupEntries => _entries.Value;

	private bool SupportMultiValue
	{
		get
		{
			if (!FieldRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				return FieldType == Microsoft.Office.Project.Server.Library.CustomField.Type.TEXT;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool LookupAllowMultiSelect
	{
		get
		{
			if (SupportMultiValue && !FieldRow.IsMD_PROP_MAX_VALUESNull())
			{
				return FieldRow.MD_PROP_MAX_VALUES > 1;
			}
			return false;
		}
	}

	private bool SupportDefaultValue => !FieldRow.IsMD_LOOKUP_TABLE_UIDNull();

	[ClientCallableProperty]
	public Guid LookupDefaultValue
	{
		get
		{
			if (SupportDefaultValue && !FieldRow.IsMD_PROP_DEFAULT_VALUENull())
			{
				return FieldRow.MD_PROP_DEFAULT_VALUE;
			}
			return default(Guid);
		}
		set
		{
			if (SupportDefaultValue)
			{
				if (value == default(Guid))
				{
					FieldRow.SetMD_PROP_DEFAULT_VALUENull();
				}
				else
				{
					FieldRow.MD_PROP_DEFAULT_VALUE = value;
				}
			}
		}
	}

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return FieldRow.MD_PROP_NAME;
		}
		set
		{
			FieldRow.MD_PROP_NAME = value;
		}
	}

	[ClientCallableProperty]
	public CustomFieldRollupType RollupType
	{
		get
		{
			if (!FieldRow.IsMD_AGGREGATION_TYPE_ENUMNull())
			{
				return EnumConverter.ToEnumValue<CustomFieldRollupType>(FieldRow.MD_AGGREGATION_TYPE_ENUM);
			}
			return CustomFieldRollupType.NotSpecified;
		}
		set
		{
			if (value == CustomFieldRollupType.NotSpecified)
			{
				FieldRow.SetMD_AGGREGATION_TYPE_ENUMNull();
			}
			else
			{
				FieldRow.MD_AGGREGATION_TYPE_ENUM = (byte)EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.CustomField.Type FieldType => (Microsoft.Office.Project.Server.Library.CustomField.Type)FieldRow.MD_PROP_TYPE_ENUM;

	[ClientCallableProperty]
	public string Formula
	{
		get
		{
			if (!FieldRow.IsMD_PROP_FORMULANull())
			{
				return FieldRow.MD_PROP_FORMULA;
			}
			return null;
		}
		set
		{
			FieldRow.MD_PROP_FORMULA = value;
		}
	}

	[ClientCallableProperty]
	public string GraphicalIndicatorNonSummary
	{
		get
		{
			if (!FieldRow.IsMD_PROP_GRAPHICAL_INDICATORNull())
			{
				return FieldRow.MD_PROP_GRAPHICAL_INDICATOR;
			}
			return null;
		}
		set
		{
			FieldRow.MD_PROP_GRAPHICAL_INDICATOR = value;
		}
	}

	[ClientCallableProperty]
	public string GraphicalIndicatorSummary
	{
		get
		{
			if (!FieldRow.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull())
			{
				return FieldRow.MD_PROP_SUMM_GRAPHICAL_INDICATOR;
			}
			return null;
		}
		set
		{
			FieldRow.MD_PROP_SUMM_GRAPHICAL_INDICATOR = value;
		}
	}

	[ClientCallableProperty]
	public string GraphicalIndicatorProjectSummary
	{
		get
		{
			if (!FieldRow.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
			{
				return FieldRow.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR;
			}
			return null;
		}
		set
		{
			FieldRow.MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = value;
		}
	}

	[ClientCallableProperty]
	public bool ShowToolTip
	{
		get
		{
			if (!FieldRow.IsMD_PROP_GRAPHICAL_INDICATOR_TOOLTIPNull())
			{
				return FieldRow.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP;
			}
			return false;
		}
		set
		{
			FieldRow.MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP = value;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (!FieldRow.IsMD_PROP_DESCRIPTIONNull())
			{
				return FieldRow.MD_PROP_DESCRIPTION;
			}
			return null;
		}
		set
		{
			FieldRow.MD_PROP_DESCRIPTION = value;
		}
	}

	[ClientCallableProperty]
	public bool IsRequired
	{
		get
		{
			if (!FieldRow.IsMD_PROP_IS_REQUIREDNull())
			{
				return FieldRow.MD_PROP_IS_REQUIRED;
			}
			return false;
		}
		set
		{
			FieldRow.MD_PROP_IS_REQUIRED = value;
		}
	}

	[ClientCallableProperty]
	public bool IsWorkflowControlled
	{
		get
		{
			if (!FieldRow.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull())
			{
				return FieldRow.MD_PROP_IS_WORKFLOW_CONTROLLED;
			}
			return false;
		}
		set
		{
			FieldRow.MD_PROP_IS_WORKFLOW_CONTROLLED = value;
		}
	}

	[ClientCallableProperty]
	public bool IsEditableInVisibility
	{
		get
		{
			if (!FieldRow.IsMD_PROP_IS_EDITABLE_IN_VISIBILITYNull())
			{
				return FieldRow.MD_PROP_IS_EDITABLE_IN_VISIBILITY;
			}
			return false;
		}
		set
		{
			FieldRow.MD_PROP_IS_EDITABLE_IN_VISIBILITY = value;
		}
	}

	[ClientCallableProperty]
	public bool IsMultilineText
	{
		get
		{
			if (!FieldRow.IsMD_PROP_IS_MULTILINE_TEXTNull())
			{
				return FieldRow.MD_PROP_IS_MULTILINE_TEXT;
			}
			return false;
		}
		set
		{
			FieldRow.MD_PROP_IS_MULTILINE_TEXT = value;
		}
	}

	[ClientCallableProperty]
	public bool RollsDownToAssignments
	{
		get
		{
			if (!FieldRow.IsMD_PROP_ROLLDOWN_TO_ASSNNull())
			{
				return FieldRow.MD_PROP_ROLLDOWN_TO_ASSN;
			}
			return false;
		}
		set
		{
			FieldRow.MD_PROP_ROLLDOWN_TO_ASSN = value;
		}
	}

	[ClientCallableProperty]
	public Guid AppAlternateId
	{
		get
		{
			if (!FieldRow.IsAPP_ENTITY_UIDNull())
			{
				return FieldRow.APP_ENTITY_UID;
			}
			return Id;
		}
	}

	[ClientCallableProperty]
	public Guid DepartmentId
	{
		get
		{
			if (!FieldRow.IsMD_PROP_DEPARTMENT_UIDNull())
			{
				return FieldRow.MD_PROP_DEPARTMENT_UID;
			}
			return default(Guid);
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal CustomField()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/CustomFields", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_entityType = new Lazy<Entity>(() => EntityCollection.Entities.OfType<Entity>().FirstOrDefault((Entity e) => e.Uid == FieldRow.MD_ENT_TYPE_UID));
		_entries = new Lazy<LookupEntryCollection>(delegate
		{
			LookupEntryCollection result = null;
			LookupTable lookupTable = LookupTable;
			if (lookupTable != null)
			{
				bool leafRows = !FieldRow.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && FieldRow.MD_PROP_IS_LEAF_NODE_ONLY;
				result = lookupTable.Entries.CreateFilteredCollection(null, leafRows);
			}
			return result;
		});
	}

	internal static string FormatId(Guid id)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1:N}", new object[2] { "Custom_", id });
	}

	internal static bool TryParseName(string name, out Guid id)
	{
		id = Guid.Empty;
		if (!string.IsNullOrEmpty(name) && name.StartsWith("Custom_"))
		{
			return Guid.TryParse(name.Substring("Custom_".Length), out id);
		}
		return false;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify custom fields.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public void Update()
	{
		CustomFieldCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify custom fields.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (CustomFieldCollection.Instance.Remove(this))
		{
			Update();
		}
	}
}
