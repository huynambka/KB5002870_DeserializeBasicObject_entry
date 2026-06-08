using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(BpmPropertyBool))]
[KnownType(typeof(BpmPropertyDate))]
[KnownType(typeof(BpmPropertyDecimal))]
[KnownType(typeof(BpmPropertyHyperlink))]
[KnownType(typeof(BpmPropertyHyperlink2))]
[KnownType(typeof(BpmPropertyLinkBase))]
[KnownType(typeof(BpmPropertyList))]
[KnownType(typeof(BpmPropertyLongText))]
[KnownType(typeof(BpmPropertyText))]
[KnownType(typeof(BpmPropertyUser))]
[Serializable]
[XmlInclude(typeof(BpmPropertyBool))]
[XmlInclude(typeof(BpmPropertyDate))]
[XmlInclude(typeof(BpmPropertyDecimal))]
[XmlInclude(typeof(BpmPropertyHyperlink))]
[XmlInclude(typeof(BpmPropertyHyperlink2))]
[XmlInclude(typeof(BpmPropertyLinkBase))]
[XmlInclude(typeof(BpmPropertyList))]
[XmlInclude(typeof(BpmPropertyLongText))]
[XmlInclude(typeof(BpmPropertyText))]
[XmlInclude(typeof(BpmPropertyUser))]
public abstract class BpmProperty : ICloneable, IComparable, IDiffable
{
	private string uniqueName;

	private string displayName;

	private string description;

	private bool required;

	private bool visible;

	private static readonly string InternalPropertyString = Constants.InternalProperty.ToString("N") + "_";

	[XmlAttribute]
	public virtual string UniqueName
	{
		get
		{
			return uniqueName;
		}
		set
		{
			if (uniqueName == null)
			{
				if (HasInvalidCharacters(value))
				{
					throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidCharacters"), new object[1] { value }), ErrorCode.InvalidCharacters);
				}
				if (value == null || value.Trim().Length == 0 || value.Length > Constants.TextLength)
				{
					throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2]
					{
						"UniqueName",
						(value.Length < 100) ? value : (value.Substring(0, 100) + ClientResources.GetString("Ellipsis"))
					}), ErrorCode.InvalidTextLength);
				}
				uniqueName = value;
			}
		}
	}

	[XmlAttribute]
	public virtual string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			displayName = value;
		}
	}

	[XmlAttribute]
	public virtual string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[XmlAttribute]
	public virtual bool Required
	{
		get
		{
			return required;
		}
		set
		{
			required = value;
		}
	}

	[XmlAttribute]
	public virtual bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			visible = value;
		}
	}

	public virtual int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 0;
		}
		if (obj is BpmProperty)
		{
			return string.Compare(ToString(), ((BpmProperty)obj).ToString(), StringComparison.Ordinal);
		}
		throw new ArgumentException(ClientResources.GetString("ObjType_BpmProperty"), "obj");
	}

	public override bool Equals(object obj)
	{
		if (!(obj is BpmProperty))
		{
			return false;
		}
		return CompareTo(obj) == 0;
	}

	public static bool operator ==(BpmProperty r1, BpmProperty r2)
	{
		if (object.ReferenceEquals(r1, r2))
		{
			return true;
		}
		if ((object)r1 == null && (object)r2 != null)
		{
			return false;
		}
		if ((object)r2 == null && (object)r1 != null)
		{
			return false;
		}
		return r1.Equals(r2);
	}

	public static bool operator !=(BpmProperty r1, BpmProperty r2)
	{
		if (object.ReferenceEquals(r1, r2))
		{
			return false;
		}
		if ((object)r1 == null && (object)r2 != null)
		{
			return true;
		}
		if ((object)r2 == null && (object)r1 != null)
		{
			return true;
		}
		return !(r1 == r2);
	}

	public static bool operator <(BpmProperty r1, BpmProperty r2)
	{
		if (object.ReferenceEquals(r1, r2))
		{
			return false;
		}
		if ((object)r1 == null && (object)r2 != null)
		{
			return true;
		}
		if ((object)r2 == null && (object)r1 != null)
		{
			return false;
		}
		return r1.CompareTo(r2) < 0;
	}

	public static bool operator >(BpmProperty r1, BpmProperty r2)
	{
		if (object.ReferenceEquals(r1, r2))
		{
			return false;
		}
		if ((object)r1 == null && (object)r2 != null)
		{
			return false;
		}
		if ((object)r2 == null && (object)r1 != null)
		{
			return true;
		}
		return r1.CompareTo(r2) > 0;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}

	public static string CreateInternalPropertyUniqueName(string prop)
	{
		if (prop == null)
		{
			throw new ArgumentNullException("prop");
		}
		return InternalPropertyString + prop;
	}

	public static string CreateEffectiveDatePropertyUniqueName(string prop)
	{
		if (prop == null)
		{
			throw new ArgumentNullException("prop");
		}
		return Constants.EffectiveDateProperty.ToString("N") + "_" + prop;
	}

	public static bool IsInternalProperty(string uniqueName)
	{
		if (uniqueName != null && uniqueName.IndexOf(Constants.InternalProperty.ToString("N"), StringComparison.Ordinal) == 0)
		{
			return true;
		}
		return false;
	}

	public bool IsInternalProperty()
	{
		return IsInternalProperty(UniqueName);
	}

	public abstract void CopyFrom(BpmProperty value);

	protected abstract Diff DiffProperty(BpmProperty oldProperty);

	public virtual DiffCollection Diff(object oldValue)
	{
		DiffCollection diffCollection = new DiffCollection();
		Diff diff = null;
		string text = "";
		string text2 = "";
		BpmProperty bpmProperty = oldValue as BpmProperty;
		if (bpmProperty != null)
		{
			diff = DiffProperty(bpmProperty);
			if (diff != null)
			{
				text = text + diff.OldValue + ";";
				text2 = text2 + diff.NewValue + ";";
			}
			if (DisplayName != bpmProperty.DisplayName)
			{
				Diff diff2 = new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("BpmPropertyDisplayNameChanged"), new object[1] { DisplayName }), bpmProperty.DisplayName.ToString(), DisplayName.ToString());
				string text3 = text;
				text = text3 + ClientResources.GetString("BpmProperty_Name") + "=" + diff2.OldValue + ";";
				string text4 = text2;
				text2 = text4 + ClientResources.GetString("BpmProperty_Name") + "=" + diff2.NewValue + ";";
			}
			if (Description != bpmProperty.Description)
			{
				Diff diff3 = new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("BpmPropertyDescriptionChanged"), new object[1] { DisplayName }), bpmProperty.Description.ToString(), Description.ToString());
				string text5 = text;
				text = text5 + ClientResources.GetString("BpmProperty_Description") + "=" + diff3.OldValue + ";";
				string text6 = text2;
				text2 = text6 + ClientResources.GetString("BpmProperty_Description") + "=" + diff3.NewValue + ";";
			}
			if (Required != bpmProperty.Required)
			{
				Diff diff4 = new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("BpmPropertyRequiredChanged"), new object[1] { DisplayName }), bpmProperty.Required.ToString(), Required.ToString());
				string text7 = text;
				text = text7 + ClientResources.GetString("BpmProperty_Required") + "=" + diff4.OldValue + ";";
				string text8 = text2;
				text2 = text8 + ClientResources.GetString("BpmProperty_Required") + "=" + diff4.NewValue + ";";
			}
		}
		if (text.Length != 0 && text2.Length != 0)
		{
			Diff value = new Diff(DisplayName, text, text2);
			diffCollection.Add(value);
		}
		return diffCollection;
	}

	protected void InternalCopyFrom(BpmProperty value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		DisplayName = value.DisplayName;
		UniqueName = value.UniqueName;
		Description = value.Description;
		Required = value.Required;
		Visible = value.Visible;
	}

	private bool HasInvalidCharacters(string value)
	{
		for (int i = 0; i < value.Length; i++)
		{
			switch (value[i])
			{
			case '"':
			case '#':
			case '%':
			case '&':
			case '\'':
			case '*':
			case '.':
			case '/':
			case ':':
			case '<':
			case '>':
			case '?':
			case '[':
			case '\\':
			case ']':
			case '{':
			case '|':
			case '}':
			case '~':
				return true;
			}
		}
		return false;
	}

	public virtual void Validate()
	{
		if (UniqueName == null || UniqueName.Trim().Length == 0 || UniqueName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2]
			{
				"UniqueName",
				GetType()
			}), ErrorCode.InvalidTextLength);
		}
		if (HasInvalidCharacters(UniqueName))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidCharacters"), new object[1] { "UniqueName" }), ErrorCode.InvalidCharacters);
		}
		if (DisplayName != null && DisplayName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2] { "DisplayName", UniqueName }), ErrorCode.InvalidTextLength);
		}
		if (Description != null && Description.Length > Constants.LongTextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2] { "Description", UniqueName }), ErrorCode.InvalidTextLength);
		}
	}

	public virtual string GetFieldsString()
	{
		string text = "";
		if (DisplayName != null)
		{
			string text2 = text;
			text = text2 + ClientResources.GetString("BpmProperty_Name") + "=" + DisplayName + ";";
		}
		if (Description != null)
		{
			string text3 = text;
			text = text3 + ClientResources.GetString("BpmProperty_Description") + "=" + Description + ";";
		}
		return text;
	}

	public static string GetStringValue(BpmProperty property)
	{
		string result = null;
		_ = CultureInfo.CurrentCulture;
		if (property is BpmPropertyBool)
		{
			result = ((BpmPropertyBool)property).ToString();
		}
		else if (property is BpmPropertyDecimal)
		{
			result = ((BpmPropertyDecimal)property).Decimal.ToString(CultureInfo.CurrentCulture);
		}
		else if (property is BpmPropertyDate)
		{
			result = ((BpmPropertyDate)property).Date.ToString(CultureInfo.CurrentCulture);
		}
		else if (property is BpmPropertyText)
		{
			result = ((BpmPropertyText)property).Text;
		}
		else if (property is BpmPropertyLongText)
		{
			result = ((BpmPropertyLongText)property).Text;
		}
		else if (property is BpmPropertyUser)
		{
			result = ((BpmPropertyUser)property).Login;
		}
		else if (property is BpmPropertyHyperlink2)
		{
			result = ((BpmPropertyHyperlink2)property).Hyperlink;
		}
		return result;
	}
}
