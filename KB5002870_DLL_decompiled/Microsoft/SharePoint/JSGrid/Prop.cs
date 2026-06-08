using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("{HasLocalizedValue ? \"Localized = \" + LocalizedValue : \"\",nq}{HasLocalizedValue && HasDataValue ? \", \" : \"\",nq}{HasDataValue ? \"Data = \" + DataValue : \"\",nq}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Prop : IJsonSerializable
{
	private object _dataValue;

	private string _localizedValue;

	public object DataValue
	{
		get
		{
			if (!HasDataValue)
			{
				return null;
			}
			return _dataValue;
		}
		set
		{
			_dataValue = value;
			HasDataValue = true;
		}
	}

	public string LocalizedValue
	{
		get
		{
			if (!HasLocalizedValue)
			{
				return null;
			}
			return _localizedValue;
		}
		set
		{
			_localizedValue = value;
			HasLocalizedValue = true;
		}
	}

	public bool HasDataValue { get; set; }

	public bool HasLocalizedValue { get; set; }

	public Prop()
	{
	}

	public Prop(bool hasDataValue, bool hasLocalizedValue, object dataValue, string localizedValue)
	{
		HasDataValue = hasDataValue;
		HasLocalizedValue = hasLocalizedValue;
		_dataValue = dataValue;
		_localizedValue = localizedValue;
	}

	public string ToJson(Serializer s)
	{
		return JsonUtility.SerializeToJsonFromProperties(s, this);
	}
}
