using System;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E7D8C5B4-02B6-42B7-9699-3689CD3F394F", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(WorkflowDesignerFieldObjectFactory), ObjectUrlPathPropertyName = "UrlPath")]
public class WorkflowDesignerField : PJClientCallable
{
	private Lazy<Uri> _urlPath;

	private Lazy<LookupEntryCollection> _entries;

	private Lazy<char> _separator;

	private SPFieldType _type;

	internal Microsoft.Office.Project.Server.Library.CustomField.Type FieldType { get; set; }

	internal CustomFieldDataSet.CustomFieldsRow FieldRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId
	{
		get
		{
			if (!(base.ClientId == Guid.Empty))
			{
				return base.ClientId.ToString(null, CultureInfo.InvariantCulture);
			}
			return PropertyName;
		}
	}

	[ClientCallableProperty]
	public string Id => ObjectId;

	internal Guid MdPropUid
	{
		get
		{
			if (FieldRow != null)
			{
				return FieldRow.MD_PROP_UID;
			}
			return Guid.Empty;
		}
	}

	internal string PropertyName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string DisplayName { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsReadOnly { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public SPFieldType SPFieldType
	{
		get
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			if (base.ClientId != Guid.Empty)
			{
				switch (FieldType)
				{
				case Microsoft.Office.Project.Server.Library.CustomField.Type.COST:
					_type = (SPFieldType)10;
					break;
				case Microsoft.Office.Project.Server.Library.CustomField.Type.DATE:
				case Microsoft.Office.Project.Server.Library.CustomField.Type.FINISHDATE:
					_type = (SPFieldType)4;
					break;
				case Microsoft.Office.Project.Server.Library.CustomField.Type.DURATION:
					_type = (SPFieldType)1;
					break;
				case Microsoft.Office.Project.Server.Library.CustomField.Type.FLAG:
					_type = (SPFieldType)8;
					break;
				case Microsoft.Office.Project.Server.Library.CustomField.Type.NUMBER:
					_type = (SPFieldType)9;
					break;
				case Microsoft.Office.Project.Server.Library.CustomField.Type.TEXT:
					_type = (SPFieldType)2;
					break;
				}
			}
			return _type;
		}
		internal set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_type = value;
		}
	}

	[ClientCallableProperty]
	public bool IsLookupField
	{
		get
		{
			if (FieldRow != null)
			{
				return !FieldRow.IsMD_LOOKUP_TABLE_UIDNull();
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public LookupEntryCollection LookupEntries => _entries.Value;

	public WorkflowDesignerField()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/WorkflowDesigner/Fields", ObjectId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_entries = new Lazy<LookupEntryCollection>(delegate
		{
			if (!IsLookupField)
			{
				return (LookupEntryCollection)null;
			}
			LookupTable byGuid = LookupTableCollection.Instance.GetByGuid(FieldRow.MD_LOOKUP_TABLE_UID);
			bool leafRows = !FieldRow.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && FieldRow.MD_PROP_IS_LEAF_NODE_ONLY;
			return byGuid.Entries.CreateFilteredCollection(null, leafRows);
		});
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_separator = new Lazy<char>(() => CallPSITag(1667333u, caller, (PSI psi) => psi.AdminWebService.ReadServerListSeparator()));
	}

	internal object ConvertValueToWorkflowType(object value)
	{
		if (base.ClientId != Guid.Empty)
		{
			switch (FieldType)
			{
			case Microsoft.Office.Project.Server.Library.CustomField.Type.COST:
			case Microsoft.Office.Project.Server.Library.CustomField.Type.NUMBER:
				value = (double)(decimal)value;
				break;
			case Microsoft.Office.Project.Server.Library.CustomField.Type.DURATION:
				value = (int)value / 10;
				break;
			case Microsoft.Office.Project.Server.Library.CustomField.Type.TEXT:
				if (!FieldRow.IsMD_LOOKUP_TABLE_UIDNull() && value is object[] source)
				{
					value = string.Join(_separator.Value.ToString(), source.ToArray());
				}
				break;
			}
		}
		return value;
	}

	internal object ConvertWorkflowTypeToValue(object value)
	{
		if (base.ClientId != Guid.Empty && (!(value is Guid) || !IsLookupField))
		{
			switch (FieldType)
			{
			case Microsoft.Office.Project.Server.Library.CustomField.Type.COST:
			case Microsoft.Office.Project.Server.Library.CustomField.Type.NUMBER:
				value = (decimal)(double)value;
				break;
			case Microsoft.Office.Project.Server.Library.CustomField.Type.DURATION:
				value = (int)value * 10;
				break;
			}
		}
		return value;
	}
}
