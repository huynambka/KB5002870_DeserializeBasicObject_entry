using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtmlValidationContext
{
	internal class ValidationProperties
	{
		public const string AllowFonts = "Fonts";

		public const string AllowReusableContent = "ReusableContent";

		public const string AllowHeadings = "Headings";

		public const string AllowHyperlinks = "Hyperlinks";

		public const string AllowImages = "Images";

		public const string AllowLists = "Lists";

		public const string AllowTables = "Tables";

		public const string AllowTextMarkup = "TextMarkup";

		public const string AllowEmbedding = "Embedding";

		public const string IsRequired = "IsRequired";

		public const string RestrictUrlsToSiteCollection = "RestrictUrlsToSiteCollection";

		public const string GuidOfThisSiteCollection = "GuidOfThisSiteCollection";
	}

	private const string ConstServerNameJoinDelimiter = "/";

	private bool allowFonts = true;

	private bool allowReusableContent = true;

	private bool allowHeadings = true;

	private bool allowHyperlinks = true;

	private bool allowImages = true;

	private bool allowLists = true;

	private bool allowTables = true;

	private bool allowTextMarkup = true;

	private bool allowEmbedding = true;

	private bool isRequired;

	private bool restrictUrlsToSiteCollection;

	private bool dropTagsSilently;

	private Guid guidOfThisSiteCollection = Guid.Empty;

	private static readonly string[] AlwaysDisalowedTags;

	private static readonly string[] FontsTags;

	private static readonly string[] HeadingsTags;

	private static readonly string[] HyperlinksTags;

	private static readonly string[] ImagesTags;

	private static readonly string[] ListsTags;

	private static readonly string[] TablesTags;

	private static readonly string[] TextMarkupTags;

	private static readonly string[] TagsToDropBlock;

	public bool AllowFonts
	{
		get
		{
			return allowFonts;
		}
		set
		{
			allowFonts = value;
		}
	}

	public bool AllowReusableContent
	{
		get
		{
			return allowReusableContent;
		}
		set
		{
			allowReusableContent = value;
		}
	}

	public bool AllowHeadings
	{
		get
		{
			return allowHeadings;
		}
		set
		{
			allowHeadings = value;
		}
	}

	public bool AllowHyperlinks
	{
		get
		{
			return allowHyperlinks;
		}
		set
		{
			allowHyperlinks = value;
		}
	}

	public bool AllowImages
	{
		get
		{
			return allowImages;
		}
		set
		{
			allowImages = value;
		}
	}

	public bool AllowLists
	{
		get
		{
			return allowLists;
		}
		set
		{
			allowLists = value;
		}
	}

	public bool AllowTables
	{
		get
		{
			return allowTables;
		}
		set
		{
			allowTables = value;
		}
	}

	public bool AllowTextMarkup
	{
		get
		{
			return allowTextMarkup;
		}
		set
		{
			allowTextMarkup = value;
		}
	}

	public bool AllowEmbedding
	{
		get
		{
			return allowEmbedding;
		}
		set
		{
			allowEmbedding = value;
		}
	}

	internal bool IsRequired
	{
		get
		{
			return isRequired;
		}
		set
		{
			isRequired = value;
		}
	}

	public Guid GuidOfThisSiteCollection
	{
		get
		{
			return guidOfThisSiteCollection;
		}
		set
		{
			guidOfThisSiteCollection = value;
		}
	}

	public bool RestrictUrlsToSiteCollection
	{
		get
		{
			return restrictUrlsToSiteCollection;
		}
		set
		{
			restrictUrlsToSiteCollection = value;
		}
	}

	internal bool DropAllDissalowedTagsSilently
	{
		get
		{
			return dropTagsSilently;
		}
		set
		{
			dropTagsSilently = value;
		}
	}

	internal bool AllowIframes { get; set; }

	internal string[] DisallowedTagGroups
	{
		get
		{
			int num = 0;
			checked
			{
				if (!allowFonts)
				{
					num++;
				}
				if (!allowReusableContent)
				{
					num++;
				}
				if (!allowHeadings)
				{
					num++;
				}
				if (!allowHyperlinks)
				{
					num++;
				}
				if (!allowImages)
				{
					num++;
				}
				if (!allowLists)
				{
					num++;
				}
				if (!allowTables)
				{
					num++;
				}
				if (!allowTextMarkup)
				{
					num++;
				}
				if (restrictUrlsToSiteCollection)
				{
					num++;
				}
				string[] array = new string[num];
				int num2 = 0;
				if (!allowFonts)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowFontsMessage");
				}
				if (!allowReusableContent)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowReusableContentMessage");
				}
				if (!allowHeadings)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowHeadingsMessage");
				}
				if (!allowHyperlinks)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowHyperlinksMessage");
				}
				if (!allowImages)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowImagesMessage");
				}
				if (!allowLists)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowListsMessage");
				}
				if (!allowTables)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowTablesMessage");
				}
				if (!allowTextMarkup)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowTextMarkupMessage");
				}
				if (restrictUrlsToSiteCollection)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowExternalUrlsMessage");
				}
				return array;
			}
		}
	}

	public static string ValidSiteSettingMessage => Resources.GetString("FieldControlsValidationMustUseSharedResourcesViolationMessage");

	public string AllowedTagsSettingsMessage
	{
		get
		{
			string result = string.Empty;
			string[] disallowedTagGroups = DisallowedTagGroups;
			if (disallowedTagGroups.Length > 0)
			{
				result = CreateEnumerationString(Resources.GetString("FieldControlsValidationHtmlValidationErrorMessage"), disallowedTagGroups);
			}
			return result;
		}
	}

	internal string AllowedTagsImageSettingsMessage
	{
		get
		{
			int num = 0;
			checked
			{
				if (!allowHyperlinks)
				{
					num++;
				}
				if (restrictUrlsToSiteCollection)
				{
					num++;
				}
				string[] array = new string[num];
				int num2 = 0;
				if (!allowHyperlinks)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowHyperlinksMessage");
				}
				if (restrictUrlsToSiteCollection)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowExternalUrlsMessage");
				}
				string result = string.Empty;
				if (array.Length > 0)
				{
					result = CreateEnumerationString(Resources.GetString("FieldControlsValidationHtmlValidationErrorMessage"), array);
				}
				return result;
			}
		}
	}

	internal string AllowedTagsLinkSettingsMessage
	{
		get
		{
			int num = 0;
			checked
			{
				if (restrictUrlsToSiteCollection)
				{
					num++;
				}
				string[] array = new string[num];
				int num2 = 0;
				if (restrictUrlsToSiteCollection)
				{
					array[num2++] = Resources.GetString("FieldControlsValidationAllowExternalUrlsMessage");
				}
				string result = string.Empty;
				if (array.Length > 0)
				{
					result = CreateEnumerationString(Resources.GetString("FieldControlsValidationHtmlValidationErrorMessage"), array);
				}
				return result;
			}
		}
	}

	internal string SerializedValidationSettings
	{
		get
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			AddBooleanToDictionary(dictionary, "Fonts", AllowFonts);
			AddBooleanToDictionary(dictionary, "ReusableContent", AllowReusableContent);
			AddBooleanToDictionary(dictionary, "Headings", AllowHeadings);
			AddBooleanToDictionary(dictionary, "Hyperlinks", AllowHyperlinks);
			AddBooleanToDictionary(dictionary, "Images", AllowImages);
			AddBooleanToDictionary(dictionary, "Lists", AllowLists);
			AddBooleanToDictionary(dictionary, "Tables", AllowTables);
			AddBooleanToDictionary(dictionary, "TextMarkup", AllowTextMarkup);
			AddBooleanToDictionary(dictionary, "Embedding", AllowEmbedding);
			AddBooleanToDictionary(dictionary, "IsRequired", IsRequired);
			AddBooleanToDictionary(dictionary, "RestrictUrlsToSiteCollection", RestrictUrlsToSiteCollection);
			if (RestrictUrlsToSiteCollection)
			{
				dictionary["GuidOfThisSiteCollection".ToString()] = GuidOfThisSiteCollection.ToString();
			}
			return Serializer.SerializePackedAttributeHashTable(dictionary);
		}
		set
		{
			Dictionary<string, string> packedAttributesDictionary = new Dictionary<string, string>();
			Serializer.DeserializePackedAttributeString(value, ref packedAttributesDictionary);
			AllowFonts = ReadBooleanFromDictionary(packedAttributesDictionary, "Fonts", defaultValue: true);
			AllowReusableContent = ReadBooleanFromDictionary(packedAttributesDictionary, "ReusableContent", defaultValue: true);
			AllowHeadings = ReadBooleanFromDictionary(packedAttributesDictionary, "Headings", defaultValue: true);
			AllowHyperlinks = ReadBooleanFromDictionary(packedAttributesDictionary, "Hyperlinks", defaultValue: true);
			AllowImages = ReadBooleanFromDictionary(packedAttributesDictionary, "Images", defaultValue: true);
			AllowLists = ReadBooleanFromDictionary(packedAttributesDictionary, "Lists", defaultValue: true);
			AllowTables = ReadBooleanFromDictionary(packedAttributesDictionary, "Tables", defaultValue: true);
			AllowTextMarkup = ReadBooleanFromDictionary(packedAttributesDictionary, "TextMarkup", defaultValue: true);
			AllowEmbedding = ReadBooleanFromDictionary(packedAttributesDictionary, "Embedding", defaultValue: true);
			IsRequired = ReadBooleanFromDictionary(packedAttributesDictionary, "IsRequired", defaultValue: false);
			RestrictUrlsToSiteCollection = ReadBooleanFromDictionary(packedAttributesDictionary, "RestrictUrlsToSiteCollection", defaultValue: false);
			if (RestrictUrlsToSiteCollection)
			{
				string text = ReadStringFromDictionary(packedAttributesDictionary, "GuidOfThisSiteCollection", "");
				if (!string.IsNullOrEmpty(text))
				{
					GuidOfThisSiteCollection = new Guid(text);
				}
			}
		}
	}

	private string CreateEnumerationString(string beginning, string[] enumeration)
	{
		string text = beginning;
		checked
		{
			if (enumeration.Length == 1)
			{
				text = text + enumeration[0] + ".";
			}
			else
			{
				for (int i = 0; i < enumeration.Length; i++)
				{
					text += enumeration[i];
					text = ((i >= enumeration.Length - 2) ? ((i >= enumeration.Length - 1) ? (text + ".") : (text + " and ")) : (text + ", "));
				}
			}
			return text;
		}
	}

	static HtmlValidationContext()
	{
		TagsToDropBlock = new string[3] { "HEAD", "NOFRAMES", "TITLE" };
		AlwaysDisalowedTags = new string[12]
		{
			"INPUT", "FORM", "HTML", "NEXTID", "BASE", "BODY", "BUTTON", "OPTGROUP", "OPTION", "SELECT",
			"TEXTAREA", "LISTING"
		};
		FontsTags = new string[2] { "FONT", "BASEFONT" };
		HeadingsTags = new string[10] { "DIR", "H1", "H2", "H3", "H4", "H5", "H6", "MARQUEE", "ADDRESS", "CENTER" };
		HyperlinksTags = new string[3] { "A", "AREA", "MAP" };
		ImagesTags = new string[2] { "IMG", "BGSOUND" };
		ListsTags = new string[7] { "LI", "OL", "UL", "DD", "DL", "DT", "MENU" };
		TablesTags = new string[13]
		{
			"CAPTION", "COL", "COLGROUP", "TABLE", "TBODY", "TD", "TFOOT", "TH", "THEAD", "TR",
			"FIELDSET", "LEGEND", "HR"
		};
		TextMarkupTags = new string[31]
		{
			"B", "EM", "I", "STRONG", "S", "STRIKE", "TT", "ABBR", "ACRONYM", "CITE",
			"CODE", "DEL", "DFN", "INS", "SAMP", "BDO", "RT", "RUBY", "U", "BIG",
			"SMALL", "SUB", "SUP", "PRE", "PLAINTEXT", "XMP", "Q", "LISTING", "BLOCKQUOTE", "NOBR",
			"WBR"
		};
	}

	public HtmlValidationContext()
	{
	}

	internal HtmlValidationContext(string serializedValidationSettings)
	{
		SerializedValidationSettings = serializedValidationSettings;
	}

	private void AddBooleanToDictionary(Dictionary<string, string> dictionary, string property, bool value)
	{
		dictionary[property.ToString().ToUpperInvariant()] = value.ToString().ToLowerInvariant();
	}

	private bool ReadBooleanFromDictionary(Dictionary<string, string> dictionary, string property, bool defaultValue)
	{
		string key = property.ToString().ToUpperInvariant();
		if (dictionary.ContainsKey(key))
		{
			string text = false.ToString().ToLowerInvariant();
			return text != dictionary[key];
		}
		return defaultValue;
	}

	private string ReadStringFromDictionary(Dictionary<string, string> dictionary, string property, string defaultValue)
	{
		string key = property.ToString().ToUpperInvariant();
		if (dictionary.ContainsKey(key))
		{
			return dictionary[key];
		}
		return defaultValue;
	}

	public string ValidateHtml(string inputHtml)
	{
		bool tagsWereDropped = false;
		bool urlsWereDropped = false;
		return ValidateHtml(inputHtml, out tagsWereDropped, out urlsWereDropped);
	}

	public string ValidateHtml(string inputHtml, out bool tagsWereDropped, out bool urlsWereDropped)
	{
		Hashtable hashtable = new Hashtable();
		string[] alwaysDisalowedTags = AlwaysDisalowedTags;
		foreach (string key in alwaysDisalowedTags)
		{
			hashtable[key] = 514;
		}
		int num = 2;
		if (dropTagsSilently)
		{
			num |= 0x200;
		}
		if (!allowFonts)
		{
			string[] fontsTags = FontsTags;
			foreach (string key2 in fontsTags)
			{
				hashtable[key2] = num;
			}
		}
		if (!allowHeadings)
		{
			string[] headingsTags = HeadingsTags;
			foreach (string key3 in headingsTags)
			{
				hashtable[key3] = num;
			}
		}
		if (!allowHyperlinks)
		{
			string[] hyperlinksTags = HyperlinksTags;
			foreach (string key4 in hyperlinksTags)
			{
				hashtable[key4] = num;
			}
		}
		if (!allowImages)
		{
			string[] imagesTags = ImagesTags;
			foreach (string key5 in imagesTags)
			{
				hashtable[key5] = num;
			}
		}
		if (!allowLists)
		{
			string[] listsTags = ListsTags;
			foreach (string key6 in listsTags)
			{
				hashtable[key6] = num;
			}
		}
		if (!allowTables)
		{
			string[] tablesTags = TablesTags;
			foreach (string key7 in tablesTags)
			{
				hashtable[key7] = num;
			}
		}
		if (!allowTextMarkup)
		{
			string[] textMarkupTags = TextMarkupTags;
			foreach (string key8 in textMarkupTags)
			{
				hashtable[key8] = num;
			}
		}
		int num4 = 16777216;
		if (AllowIframes && allowEmbedding)
		{
			num4 |= 0x10;
		}
		int tagHandlingResultFlags;
		string result = SafeHtmlWrapper.MakeSafe(inputHtml, hashtable, out tagHandlingResultFlags, restrictUrlsToSiteCollection, GuidOfThisSiteCollection, out urlsWereDropped, num4);
		tagsWereDropped = (tagHandlingResultFlags & 2) != 0;
		return result;
	}

	internal void SetDefaultImageValueConstraints()
	{
		AllowFonts = false;
		AllowReusableContent = false;
		AllowHeadings = false;
		AllowLists = false;
		AllowTables = false;
		AllowTextMarkup = false;
		allowEmbedding = false;
		AllowImages = true;
	}

	public ImageFieldValue ValidateImageValue(ImageFieldValue imageValue, out bool tagsWereDropped, out bool urlsWereDropped)
	{
		tagsWereDropped = false;
		urlsWereDropped = false;
		if (imageValue == null || string.IsNullOrEmpty(imageValue.ToString()))
		{
			return new ImageFieldValue();
		}
		string text = ValidateHtml(imageValue.ToString(), out tagsWereDropped, out urlsWereDropped);
		ImageFieldValue imageFieldValue = new ImageFieldValue(text);
		if (!text.Contains(" href="))
		{
			imageFieldValue.Hyperlink = string.Empty;
		}
		if (!text.Contains(" src="))
		{
			imageFieldValue.ImageUrl = string.Empty;
		}
		return imageFieldValue;
	}

	internal void SetDefaultLinkValueConstraints()
	{
		AllowFonts = false;
		AllowReusableContent = false;
		AllowHeadings = false;
		AllowLists = false;
		AllowTables = false;
		AllowTextMarkup = false;
		allowEmbedding = false;
		AllowHyperlinks = true;
	}

	public LinkFieldValue ValidateLinkValue(LinkFieldValue linkValue, out bool tagsWereDropped, out bool urlsWereDropped)
	{
		tagsWereDropped = false;
		urlsWereDropped = false;
		if (linkValue == null || string.IsNullOrEmpty(linkValue.ToString()))
		{
			return new LinkFieldValue();
		}
		string text = ValidateHtml(linkValue.ToString(), out tagsWereDropped, out urlsWereDropped);
		LinkFieldValue linkFieldValue = new LinkFieldValue(text);
		if (!text.Contains(" href="))
		{
			linkFieldValue.NavigateUrl = string.Empty;
		}
		if (!text.Contains(" src="))
		{
			linkFieldValue.IconUrl = string.Empty;
		}
		return linkFieldValue;
	}
}
