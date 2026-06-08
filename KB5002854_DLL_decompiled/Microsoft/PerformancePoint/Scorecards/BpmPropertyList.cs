using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyList : BpmProperty, ICloneable
{
	private int selectedIndex;

	private BpmPropertyListItemCollection list = new BpmPropertyListItemCollection();

	[XmlAttribute]
	public virtual int SelectedIndex
	{
		get
		{
			return selectedIndex;
		}
		set
		{
			selectedIndex = value;
		}
	}

	[XmlArray]
	public virtual BpmPropertyListItemCollection ListItems => list;

	public override string ToString()
	{
		return list[selectedIndex].Name;
	}

	public override object Clone()
	{
		BpmPropertyList bpmPropertyList = (BpmPropertyList)MemberwiseClone();
		bpmPropertyList.list = (BpmPropertyListItemCollection)list.Clone();
		return bpmPropertyList;
	}

	public override void CopyFrom(BpmProperty value)
	{
		InternalCopyFrom(value);
		if (value is BpmPropertyList)
		{
			SelectedIndex = ((BpmPropertyList)value).SelectedIndex;
			ListItems.Clear();
			BpmPropertyListItemCollection collection = (BpmPropertyListItemCollection)((BpmPropertyList)value).ListItems.Clone();
			ListItems.AddRange(collection);
		}
	}

	protected override Diff DiffProperty(BpmProperty oldProperty)
	{
		if (oldProperty is BpmPropertyList && SelectedIndex == ((BpmPropertyList)oldProperty).SelectedIndex)
		{
			return Helper.GetDiff(DisplayName, ToString(), ((BpmPropertyList)oldProperty).ToString());
		}
		return new Diff(DisplayName, oldProperty.ToString(), ToString());
	}

	public override void Validate()
	{
		base.Validate();
		if (SelectedIndex < 0)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidBpmPropertyList"), new object[2]
			{
				"SelectedIndex",
				GetType()
			});
			throw new BpmException(msg, ErrorCode.InvalidBpmPropertyList);
		}
		if (SelectedIndex > ListItems.Count)
		{
			string msg2 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidItemsInBpmPropertyList"), new object[1] { GetType() });
			throw new BpmException(msg2, ErrorCode.InvalidBpmPropertyList);
		}
		ListItems.Validate();
	}
}
