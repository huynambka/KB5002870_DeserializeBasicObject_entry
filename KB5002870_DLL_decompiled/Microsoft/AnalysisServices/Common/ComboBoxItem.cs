namespace Microsoft.AnalysisServices.Common;

public class ComboBoxItem<TValue, TTag>
{
	private TValue value;

	private TTag tag;

	public TTag Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	public TValue Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public ComboBoxItem(TValue value)
	{
		this.value = value;
	}

	public ComboBoxItem(TValue value, TTag tag)
	{
		this.value = value;
		this.tag = tag;
	}

	public override string ToString()
	{
		return value.ToString();
	}
}
public class ComboBoxItem<TValue> : ComboBoxItem<TValue, object>
{
	public ComboBoxItem(TValue value)
		: base(value)
	{
	}
}
