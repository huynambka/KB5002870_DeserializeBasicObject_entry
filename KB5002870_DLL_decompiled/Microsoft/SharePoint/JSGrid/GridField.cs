using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[DebuggerDisplay("FieldKey = {FieldKey}, PropType = {PropertyTypeId}")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class GridField : IJsonSerializable
{
	private ValueComparer _customComparer;

	private ValueComparer _effectiveComparer;

	public string FieldKey { get; set; }

	public bool SerializeDataValue { get; set; }

	public bool SerializeLocalizedValue { get; set; }

	public ValueLocalizer Localizer { get; set; }

	public string PropertyTypeId { get; set; }

	public object DefaultCellStyleId { get; set; }

	public EditMode EditMode { get; set; }

	public bool MultiValue { get; set; }

	public TextDirection TextDirection { get; set; }

	public bool DateOnly { get; set; }

	public IDictionary<object, object> HierarchyTable { get; set; }

	public ValueComparer CustomComparer
	{
		get
		{
			return _customComparer;
		}
		set
		{
			_customComparer = value;
			_effectiveComparer = value ?? new ValueComparer(GridSerializer.DefaultCompare);
		}
	}

	public GridField()
	{
		EditMode = EditMode.Defer;
		TextDirection = TextDirection.Default;
		_effectiveComparer = GridSerializer.DefaultCompare;
	}

	public void AssociateWithLookupTypeInfo(LookupTypeInfo lookupTypeInfo)
	{
		if (lookupTypeInfo == null)
		{
			throw new ArgumentNullException("lookupTypeInfo");
		}
		PropertyTypeId = lookupTypeInfo.Id;
		CustomComparer = lookupTypeInfo.ValueComparer;
		Localizer = lookupTypeInfo.ValueLocalizer;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public int Compare(object left, object right, bool strict)
	{
		return _effectiveComparer(left, right, strict);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public string ToJson(Serializer s)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("fieldKey", FieldKey);
		dictionary.Add("hasDataValue", SerializeDataValue);
		dictionary.Add("hasLocalizedValue", SerializeLocalizedValue && Localizer != null);
		dictionary.Add("textDirection", TextDirection);
		dictionary.Add("propertyTypeId", PropertyTypeId);
		dictionary.Add("defaultCellStyleId", DefaultCellStyleId);
		dictionary.Add("editMode", EditMode);
		dictionary.Add("multiValue", MultiValue);
		dictionary.Add("dateOnly", DateOnly);
		Dictionary<string, object> o = dictionary;
		return ((s != null) ? s : Serializer.Shared).SerializeToJson(o);
	}
}
