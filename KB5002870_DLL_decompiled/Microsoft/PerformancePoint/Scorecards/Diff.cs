using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Diff : ICloneable
{
	private string fieldChanged;

	private string oldValue;

	private string newValue;

	[XmlAttribute]
	public string FieldChanged
	{
		get
		{
			return fieldChanged;
		}
		set
		{
			fieldChanged = value;
		}
	}

	[XmlAttribute]
	public string OldValue
	{
		get
		{
			return oldValue;
		}
		set
		{
			oldValue = value;
		}
	}

	[XmlAttribute]
	public string NewValue
	{
		get
		{
			return newValue;
		}
		set
		{
			newValue = value;
		}
	}

	public Diff()
	{
	}

	public Diff(string fieldChanged, string oldValue, string newValue)
	{
		this.fieldChanged = fieldChanged;
		this.oldValue = oldValue;
		this.newValue = newValue;
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}
}
