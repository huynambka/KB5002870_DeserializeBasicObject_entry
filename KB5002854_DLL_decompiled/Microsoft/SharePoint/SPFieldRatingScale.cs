using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldRatingScale", ServerTypeId = "{66D84FDD-BDB2-4e21-BED0-67F3EAB33DE4}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldRatingScale : SPFieldMultiChoice
{
	[ClientCallable]
	public int GridStartNumber
	{
		get
		{
			return Convert.ToInt32(GetFieldAttributeValue("GridStartNum"));
		}
		set
		{
			SetFieldAttributeValue("GridStartNum", value.ToString());
		}
	}

	[ClientCallable]
	public int GridEndNumber
	{
		get
		{
			return Convert.ToInt32(GetFieldAttributeValue("GridEndNum"));
		}
		set
		{
			SetFieldAttributeValue("GridEndNum", value.ToString());
		}
	}

	[ClientCallable]
	public int RangeCount
	{
		get
		{
			if (!string.IsNullOrEmpty(GridNAOptionText))
			{
				return GridEndNumber - GridStartNumber + 2;
			}
			return GridEndNumber - GridStartNumber + 1;
		}
	}

	[ClientCallable]
	public string GridTextRangeLow
	{
		get
		{
			return GetFieldAttributeValue("GridTxtRng1");
		}
		set
		{
			SetFieldAttributeValue("GridTxtRng1", value);
		}
	}

	[ClientCallable]
	public string GridTextRangeAverage
	{
		get
		{
			return GetFieldAttributeValue("GridTxtRng2");
		}
		set
		{
			SetFieldAttributeValue("GridTxtRng2", value);
		}
	}

	[ClientCallable]
	public string GridTextRangeHigh
	{
		get
		{
			return GetFieldAttributeValue("GridTxtRng3");
		}
		set
		{
			SetFieldAttributeValue("GridTxtRng3", value);
		}
	}

	[ClientCallable]
	public string GridNAOptionText
	{
		get
		{
			return GetFieldAttributeValue("GridNATxt");
		}
		set
		{
			SetFieldAttributeValue("GridNATxt", value);
		}
	}

	public override bool Sortable => false;

	public override bool Filterable => false;

	public override Type FieldValueType => typeof(SPFieldRatingScaleValue);

	public override object PreviewValueTyped
	{
		get
		{
			if (base.Choices.Count > 0)
			{
				SPFieldRatingScaleValue sPFieldRatingScaleValue = new SPFieldRatingScaleValue();
				sPFieldRatingScaleValue.Add(base.Choices[0], GridStartNumber);
				return sPFieldRatingScaleValue;
			}
			return null;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new RatingScaleField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	internal SPFieldRatingScale(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new SPFieldRatingScaleValue(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return value.ToString();
	}
}
