using System;
using System.Collections;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class NamedSet : ICloneable, IComparable<NamedSet>
{
	private string name;

	private string expression;

	private string displayFolder;

	private ArrayList dimensions = new ArrayList();

	[XmlAttribute]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[XmlAttribute]
	public string Expression
	{
		get
		{
			return expression;
		}
		set
		{
			expression = value;
		}
	}

	[XmlAttribute]
	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		set
		{
			displayFolder = value;
		}
	}

	[XmlArrayItem(typeof(string))]
	[XmlArray]
	public ArrayList Dimensions => dimensions;

	public string GetCaption()
	{
		string text = Name;
		text = text.TrimEnd(']');
		return text.TrimStart('[');
	}

	public virtual object Clone()
	{
		NamedSet namedSet = new NamedSet();
		namedSet.CopyFrom(this);
		return namedSet;
	}

	public override string ToString()
	{
		return name;
	}

	public virtual void CopyFrom(NamedSet clone)
	{
		if (clone == null)
		{
			throw new ArgumentNullException("clone");
		}
		name = clone.name;
		expression = clone.expression;
		displayFolder = clone.displayFolder;
		dimensions = (ArrayList)clone.dimensions.Clone();
	}

	public virtual void Validate()
	{
		if (Name == null || Name.Trim().Length == 0 || Name.Length > Constants.TextLength)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidNamedSet"), new object[2]
			{
				"Name",
				GetType()
			});
			throw new BpmException(msg, ErrorCode.InvalidNamedSet);
		}
		if (Expression != null && Expression.Length > Constants.LongTextLength)
		{
			string msg2 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidNamedSet"), new object[2]
			{
				"Expression",
				GetType()
			});
			throw new BpmException(msg2, ErrorCode.InvalidNamedSet);
		}
		if (DisplayFolder != null && DisplayFolder.Length > Constants.TextLength)
		{
			string msg3 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidNamedSet"), new object[2]
			{
				"DisplayFolder",
				GetType()
			});
			throw new BpmException(msg3, ErrorCode.InvalidNamedSet);
		}
	}

	public int CompareTo(NamedSet other)
	{
		if (other != null)
		{
			return string.Compare(name, other.Name, StringComparison.CurrentCulture);
		}
		return 1;
	}
}
