using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceToken : ICloneable
{
	private int _firstPosition;

	private int _lastPosition;

	private bool _isValid;

	private string _textValue;

	[XmlIgnore]
	public virtual string DisplayName => ClientResources.GetString("TimeIntelligence_Token");

	public int FirstPosition
	{
		get
		{
			return _firstPosition;
		}
		set
		{
			_firstPosition = value;
		}
	}

	public int LastPosition
	{
		get
		{
			return _lastPosition;
		}
		set
		{
			_lastPosition = value;
		}
	}

	public bool IsValid
	{
		get
		{
			return _isValid;
		}
		set
		{
			_isValid = value;
		}
	}

	public string TextValue
	{
		get
		{
			return _textValue;
		}
		set
		{
			_textValue = value;
			_isValid = true;
		}
	}

	public TimeIntelligenceToken()
	{
		FirstPosition = int.MinValue;
		LastPosition = int.MinValue;
		IsValid = false;
		TextValue = string.Empty;
	}

	public TimeIntelligenceToken(int position, char charValue)
	{
		FirstPosition = position;
		LastPosition = position;
		IsValid = false;
		TextValue = charValue.ToString();
	}

	public TimeIntelligenceToken(int firstPosition, int lastPosition, string textValue)
	{
		FirstPosition = firstPosition;
		LastPosition = lastPosition;
		IsValid = true;
		TextValue = textValue;
	}

	public TimeIntelligenceToken(TimeIntelligenceToken template)
	{
		if (template == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Template"));
		}
		FirstPosition = template.FirstPosition;
		LastPosition = template.LastPosition;
		IsValid = template.IsValid;
		TextValue = template.TextValue;
	}

	public virtual object Clone()
	{
		return new TimeIntelligenceToken(this);
	}

	public override string ToString()
	{
		return TextValue;
	}

	public static bool IsA(TimeIntelligenceToken token, Type type)
	{
		if (type != null && token != null && (token.GetType().Equals(type) || token.GetType().IsSubclassOf(type)))
		{
			return true;
		}
		return false;
	}
}
