using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyLinkBase : BpmProperty, ICloneable
{
	private string hyperlink;

	private static readonly string[] validProtocols = new string[2]
	{
		Uri.UriSchemeHttp,
		Uri.UriSchemeHttps
	};

	private static readonly string[] allowedNonStandardUris = new string[1] { Constants.AboutBlankUri };

	[XmlAttribute]
	public virtual string Hyperlink
	{
		get
		{
			return hyperlink;
		}
		set
		{
			hyperlink = value;
		}
	}

	public override string ToString()
	{
		if (hyperlink != null)
		{
			return hyperlink.ToString();
		}
		return null;
	}

	public override object Clone()
	{
		return MemberwiseClone();
	}

	public override void CopyFrom(BpmProperty value)
	{
		InternalCopyFrom(value);
		if (value is BpmPropertyHyperlink)
		{
			Hyperlink = ((BpmPropertyHyperlink)value).Hyperlink;
		}
	}

	protected override Diff DiffProperty(BpmProperty oldProperty)
	{
		if (oldProperty is BpmPropertyLinkBase)
		{
			return Helper.GetDiff(DisplayName, Hyperlink, ((BpmPropertyLinkBase)oldProperty).Hyperlink);
		}
		return new Diff(DisplayName, oldProperty.ToString(), ToString());
	}

	public override void Validate()
	{
		base.Validate();
		if (Hyperlink != null && (Hyperlink.Trim().Length == 0 || Hyperlink.Length > Constants.TextLength || !ValidateHyperlink(Hyperlink)))
		{
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidBpmPropertyHyperlink"), new object[2]
			{
				"Hyperlink",
				GetType()
			});
			throw new BpmException(msg, ErrorCode.InvalidBpmPropertyHyperlink);
		}
	}

	public static bool ValidateHyperlink(string originalHyperlink)
	{
		if (originalHyperlink != null)
		{
			string text = originalHyperlink.Trim();
			if (!string.IsNullOrEmpty(text) && text.Length <= Constants.UriLength)
			{
				string[] array = allowedNonStandardUris;
				foreach (string strA in array)
				{
					if (string.Compare(strA, text, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return true;
					}
				}
				if (Uri.TryCreate(text, UriKind.Absolute, out var result))
				{
					string scheme = result.Scheme;
					string[] array2 = validProtocols;
					foreach (string text2 in array2)
					{
						if (text2.Equals(scheme))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public override string GetFieldsString()
	{
		if (Hyperlink != null)
		{
			return ToString() + ";" + base.GetFieldsString();
		}
		return "";
	}
}
