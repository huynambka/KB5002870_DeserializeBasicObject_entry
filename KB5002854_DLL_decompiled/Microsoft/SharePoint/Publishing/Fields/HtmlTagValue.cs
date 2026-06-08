using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtmlTagValue
{
	internal class RegExConst
	{
		internal const string OutputFormatSimpleTag = "<{0}{1}>{2}";

		internal const string OutputFormatComplexTag = "<{0}{1}>{2}</{0}>";

		internal const string OutputAttributeNameValuePairFormat = " {0}=\"{1}\"";

		internal const string HtmlContentGroupName = "HtmlContent";

		internal const string AllAtribValuesGroupName = "AllAttributeValues";

		internal const string AttributeNameGroupName = "AttributeName";

		internal const string AttributeValueGroupName = "AttributeValue";

		internal const string RegExPatternSimpleTag = "(?in:<{0} (?'AllAttributeValues'[^>]*)>(?'HtmlContent'[\\S\\s]*))";

		internal const string RegExPatternComplexTag = "(?in:<{0} (?'AllAttributeValues'[^>]*)>(?'HtmlContent'[\\S\\s]*)</{0}>)";

		internal const string RegExPatternAtribValues = "(?in:(?'AttibuteNameValuePair'( )?(?'AttributeName'[^= ]*)(( )?=( )?)('(?'AttributeValue'[^']*)'|\"(?'AttributeValue'[^\"]*)\"|(?'AttributeValue'[^ ]+)?)))";

		internal const string RegExPatternStyleAtribValues = "(?in:(?'AttibuteNameValuePair'( )?(?'AttributeName'[^:= ]*)(( )?[:=]( )?)(?'AttributeValue'[^;]+)?)(( )?[;]*( )?))";

		internal static Regex regexAttribValue = new Regex("(?in:(?'AttibuteNameValuePair'( )?(?'AttributeName'[^= ]*)(( )?=( )?)('(?'AttributeValue'[^']*)'|\"(?'AttributeValue'[^\"]*)\"|(?'AttributeValue'[^ ]+)?)))", RegexOptions.Compiled);

		internal static Regex regexStyleAttribValue = new Regex("(?in:(?'AttibuteNameValuePair'( )?(?'AttributeName'[^:= ]*)(( )?[:=]( )?)(?'AttributeValue'[^;]+)?)(( )?[;]*( )?))", RegexOptions.Compiled);
	}

	internal const string ConstTextKey = "HtmlTagText";

	internal const string ConstUseDefaultIconKey = "UseDefaultIcon";

	internal const string ConstHSpaceKey = "HSpace";

	internal const string ConstVSpaceKey = "VSpace";

	internal const string ConstTargetNewWindow = "_blank";

	internal const string ConstMargin = "MARGIN";

	private static readonly string[] ConstImageKeyAttributes = new string[10]
	{
		HtmlTextWriterAttribute.Align.ToString(),
		HtmlTextWriterAttribute.Alt.ToString(),
		HtmlTextWriterAttribute.Border.ToString(),
		HtmlTextWriterAttribute.Height.ToString(),
		"HSpace",
		HtmlTextWriterAttribute.Src.ToString(),
		"VSpace",
		HtmlTextWriterAttribute.Width.ToString(),
		HtmlTextWriterAttribute.Style.ToString(),
		HtmlTextWriterAttribute.Class.ToString()
	};

	private static readonly string[] ConstImageKeyAttributesV4 = new string[7]
	{
		HtmlTextWriterAttribute.Align.ToString(),
		HtmlTextWriterAttribute.Alt.ToString(),
		HtmlTextWriterAttribute.Height.ToString(),
		HtmlTextWriterAttribute.Src.ToString(),
		HtmlTextWriterAttribute.Width.ToString(),
		HtmlTextWriterAttribute.Style.ToString(),
		HtmlTextWriterAttribute.Class.ToString()
	};

	private static readonly string[] ConstAnchorKeyAttributes = new string[3]
	{
		HtmlTextWriterAttribute.Href.ToString(),
		HtmlTextWriterAttribute.Target.ToString(),
		HtmlTextWriterAttribute.Title.ToString()
	};

	private static readonly Guid EncodeHtmlControlFieldKillSwitch = new Guid("D179BD8E-FEBD-4BF8-9813-A2B27CEA0899");

	private Dictionary<string, string> packedAttributesDictionary = new Dictionary<string, string>();

	private HtmlTextWriterTag tagName = HtmlTextWriterTag.Span;

	private string parsedAdditionalHtmlContent = string.Empty;

	private static Regex styleValueOnePx = new Regex("(\\d+)px", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex styleValueTwoPx = new Regex("^[\\s]*(\\d+)px[\\s]*(\\d+)px", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal string this[string propertyName]
	{
		get
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				return string.Empty;
			}
			string key = propertyName.ToUpperInvariant();
			if (packedAttributesDictionary.ContainsKey(key))
			{
				return packedAttributesDictionary[key];
			}
			return string.Empty;
		}
		set
		{
			if (!string.IsNullOrEmpty(propertyName))
			{
				packedAttributesDictionary[propertyName.ToUpperInvariant()] = value;
			}
		}
	}

	internal string this[HtmlTextWriterAttribute htmlAttribute]
	{
		get
		{
			return this[htmlAttribute.ToString()];
		}
		set
		{
			this[htmlAttribute.ToString()] = value;
		}
	}

	internal string PackedAttributeString
	{
		get
		{
			return Serializer.SerializePackedAttributeHashTable(packedAttributesDictionary);
		}
		set
		{
			Serializer.DeserializePackedAttributeString(value, ref packedAttributesDictionary);
		}
	}

	internal HtmlTextWriterTag TagName => tagName;

	private string TagNameString => tagName.ToString().ToLowerInvariant();

	internal bool IsComplexTag => tagName != HtmlTextWriterTag.Img;

	public HtmlTagValue()
	{
	}

	internal HtmlTagValue(HtmlTextWriterTag htmlTagName)
	{
		tagName = htmlTagName;
	}

	internal HtmlTagValue(string htmlString, HtmlTextWriterTag tagName)
		: this(tagName)
	{
		PopulateValuesFromPackedAttributeHtml(htmlString);
	}

	internal Dictionary<string, string>.Enumerator GetEnumerator()
	{
		return packedAttributesDictionary.GetEnumerator();
	}

	internal virtual HtmlControl getHtmlControl()
	{
		HtmlControl htmlControl = new HtmlGenericControl(tagName.ToString());
		string text = ((!SPKillSwitch.IsActivated(EncodeHtmlControlFieldKillSwitch, "8/8/2017", "EncodeFieldWithXSS") && this["HtmlTagText"] != null) ? SPEncode.HtmlEncode(this["HtmlTagText"]) : this["HtmlTagText"]);
		htmlControl.Controls.Add(new LiteralControl(text));
		string[] array = ConstAnchorKeyAttributes;
		if (HtmlTextWriterTag.Img == tagName)
		{
			array = ((SPContext.Current != null && SPContext.Current.Web.UIVersion < 4) ? ConstImageKeyAttributes : ConstImageKeyAttributesV4);
		}
		string text2 = HtmlTextWriterAttribute.Alt.ToString();
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			string value = this[text3.ToUpperInvariant()];
			bool flag = !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(value);
			bool flag2 = text2.Equals(text3, StringComparison.OrdinalIgnoreCase);
			if (flag || flag2)
			{
				htmlControl.Attributes[text3] = value;
			}
		}
		return htmlControl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return ToStringInternal(this["HtmlTagText"]);
	}

	internal string ToStringInternal(string innerText)
	{
		string format = "<{0}{1}>{2}";
		if (IsComplexTag)
		{
			format = "<{0}{1}>{2}</{0}>";
		}
		return string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			TagNameString,
			GenerateHtmlAttributesString(),
			innerText
		});
	}

	private string GenerateHtmlAttributesString()
	{
		if (packedAttributesDictionary.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = ConstAnchorKeyAttributes;
		if (HtmlTextWriterTag.Img == tagName)
		{
			array = ((SPContext.Current != null && SPContext.Current.Web.UIVersion < 4) ? ConstImageKeyAttributes : ConstImageKeyAttributesV4);
		}
		string text = HtmlTextWriterAttribute.Alt.ToString();
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string text3 = SPEncode.HtmlEncode(this[text2.ToUpperInvariant()]);
			bool flag = !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3);
			bool flag2 = text.Equals(text2, StringComparison.OrdinalIgnoreCase);
			if (flag || flag2)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0}=\"{1}\"", new object[2]
				{
					text2.ToLowerInvariant(),
					text3
				});
			}
		}
		return stringBuilder.ToString();
	}

	internal void PopulateValuesFromPackedAttributeHtml(string packedHtmlString)
	{
		HtmlTagValue htmlTagValue;
		HtmlTagValue htmlTagValue2;
		if (IsComplexTag)
		{
			htmlTagValue = this;
			htmlTagValue2 = new HtmlTagValue(HtmlTextWriterTag.Img);
		}
		else
		{
			htmlTagValue = new HtmlTagValue(HtmlTextWriterTag.A);
			htmlTagValue2 = this;
		}
		if (PopulateTagValueFromPackedAttributeHtml(packedHtmlString, htmlTagValue))
		{
			if (PopulateTagValueFromPackedAttributeHtml(htmlTagValue.parsedAdditionalHtmlContent, htmlTagValue2))
			{
				this["HtmlTagText"] = htmlTagValue2.parsedAdditionalHtmlContent;
			}
			else
			{
				this["HtmlTagText"] = htmlTagValue.parsedAdditionalHtmlContent;
			}
		}
		else if (PopulateTagValueFromPackedAttributeHtml(packedHtmlString, htmlTagValue2))
		{
			this["HtmlTagText"] = htmlTagValue2.parsedAdditionalHtmlContent;
		}
		htmlTagValue[HtmlTextWriterAttribute.Src] = htmlTagValue2[HtmlTextWriterAttribute.Src];
		htmlTagValue2[HtmlTextWriterAttribute.Href] = htmlTagValue[HtmlTextWriterAttribute.Href];
		htmlTagValue2[HtmlTextWriterAttribute.Target] = htmlTagValue[HtmlTextWriterAttribute.Target];
	}

	private static bool PopulateTagValueFromPackedAttributeHtml(string packedHtmlString, HtmlTagValue valueToPopulate)
	{
		if (valueToPopulate == null || string.IsNullOrEmpty(packedHtmlString))
		{
			return false;
		}
		string format = "(?in:<{0} (?'AllAttributeValues'[^>]*)>(?'HtmlContent'[\\S\\s]*))";
		if (valueToPopulate.IsComplexTag)
		{
			format = "(?in:<{0} (?'AllAttributeValues'[^>]*)>(?'HtmlContent'[\\S\\s]*)</{0}>)";
		}
		format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { valueToPopulate.TagNameString });
		Match match = Regex.Match(packedHtmlString, format);
		if (match.Success)
		{
			PopulateTagValueAttributesFromHtmlAttributesString(match.Groups["AllAttributeValues"].Value, valueToPopulate);
			valueToPopulate.parsedAdditionalHtmlContent = match.Groups["HtmlContent"].Value;
		}
		return match.Success;
	}

	private static bool PopulateTagValueAttributesFromHtmlAttributesString(string htmlAttributesString, HtmlTagValue valueToPopulate)
	{
		if (valueToPopulate == null || string.IsNullOrEmpty(htmlAttributesString))
		{
			return false;
		}
		if (valueToPopulate.packedAttributesDictionary == null)
		{
			valueToPopulate.packedAttributesDictionary = new Dictionary<string, string>();
		}
		MatchCollection matchCollection = RegExConst.regexAttribValue.Matches(htmlAttributesString);
		foreach (Match item in matchCollection)
		{
			string value = item.Groups["AttributeName"].Value;
			string text = SPHttpUtility.HtmlDecode(item.Groups["AttributeValue"].Value);
			if (HtmlTextWriterAttribute.Style.ToString().Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				MatchCollection matchCollection2 = RegExConst.regexStyleAttribValue.Matches(text);
				foreach (Match item2 in matchCollection2)
				{
					string value2 = item2.Groups["AttributeName"].Value;
					string value3 = item2.Groups["AttributeValue"].Value;
					if (value2.ToUpperInvariant() == "MARGIN".ToUpperInvariant())
					{
						Match match3 = styleValueTwoPx.Match(value3);
						if (match3.Success)
						{
							valueToPopulate.packedAttributesDictionary["VSpace".ToUpperInvariant()] = match3.Groups[1].Value;
							valueToPopulate.packedAttributesDictionary["HSpace".ToUpperInvariant()] = match3.Groups[2].Value;
							continue;
						}
						Match match4 = styleValueOnePx.Match(value3);
						if (match4.Success)
						{
							valueToPopulate.packedAttributesDictionary["VSpace".ToUpperInvariant()] = match4.Groups[1].Value;
							valueToPopulate.packedAttributesDictionary["HSpace".ToUpperInvariant()] = match4.Groups[1].Value;
						}
					}
					else if (value2.ToUpperInvariant() == HtmlTextWriterAttribute.Border.ToString().ToUpperInvariant())
					{
						Match match5 = styleValueOnePx.Match(value3);
						if (match5.Success)
						{
							valueToPopulate.packedAttributesDictionary[value2.ToUpperInvariant()] = match5.Groups[1].Value;
						}
					}
				}
			}
			else if (!string.IsNullOrEmpty(value) && !HtmlTextWriterAttribute.Class.ToString().Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				valueToPopulate.packedAttributesDictionary[value.ToUpperInvariant()] = text;
			}
		}
		return matchCollection.Count > 0;
	}
}
