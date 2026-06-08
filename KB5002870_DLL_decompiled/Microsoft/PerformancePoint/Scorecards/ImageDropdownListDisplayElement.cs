using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ImageDropdownListDisplayElement : ICloneable
{
	private string _guid;

	private string _src;

	private string _text;

	private int _numberOfBands;

	public string Guid
	{
		get
		{
			return _guid;
		}
		set
		{
			_guid = value;
		}
	}

	public string Src
	{
		get
		{
			return _src;
		}
		set
		{
			_src = value;
		}
	}

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
		}
	}

	public int NumberOfBands
	{
		get
		{
			return _numberOfBands;
		}
		set
		{
			_numberOfBands = value;
		}
	}

	public object Clone()
	{
		ImageDropdownListDisplayElement imageDropdownListDisplayElement = new ImageDropdownListDisplayElement();
		imageDropdownListDisplayElement.CopyFrom(this);
		return imageDropdownListDisplayElement;
	}

	public void CopyFrom(ImageDropdownListDisplayElement item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		_guid = item.Guid;
		_src = item.Src;
		_text = item.Text;
	}
}
