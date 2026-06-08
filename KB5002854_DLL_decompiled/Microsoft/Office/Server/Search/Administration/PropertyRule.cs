using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PropertyRule
{
	public class MappedPropertyRules
	{
		private static string FileTypeProperty = "FileType";

		private static string WebTemplateProperty = "WebTemplate";

		private static string ContentClassProperty = "contentclass";

		private static string ContentTypeIdProperty = "ContentTypeId";

		private static string SecondaryFileExtensionProperty = "SecondaryFileExtension";

		private static string MicroBlogTypeProperty = "MicroBlogType";

		internal static readonly PropertyRule Email = new PropertyRule(FileTypeProperty, LocStringId.Type_Email, PropertyRuleOperator.IsEqual, new List<string> { "eml", "msg", "exch" });

		internal static readonly PropertyRule PictureLibrary = new PropertyRule(ContentClassProperty, LocStringId.Type_PictureLibrary, PropertyRuleOperator.IsEqual, new List<string> { "sts_list_picturelibrary" });

		internal static readonly PropertyRule PictureLibraryListItem = new PropertyRule(ContentClassProperty, LocStringId.Type_PictureLibraryListItem, PropertyRuleOperator.IsEqual, new List<string> { "sts_listitem_picturelibrary" });

		internal static readonly PropertyRule Excel = new PropertyRule(FileTypeProperty, LocStringId.Type_Excel, PropertyRuleOperator.IsEqual, new List<string> { "xls", "xlsx", "xlsm", "xlsb", "xltm", "xltx", "xlam" });

		internal static readonly PropertyRule Image = new PropertyRule(FileTypeProperty, LocStringId.Type_Image, PropertyRuleOperator.IsEqual, new List<string>
		{
			"bmp", "dib", "jpeg", "png", "gif", "rle", "wmf", "ico", "wpd", "odg",
			"tiff"
		});

		internal static readonly PropertyRule Blog = new PropertyRule(WebTemplateProperty, LocStringId.Type_Blog, PropertyRuleOperator.IsEqual, new List<string> { "blog" });

		internal static readonly PropertyRule OneNote = new PropertyRule(FileTypeProperty, LocStringId.Type_OneNote, PropertyRuleOperator.IsEqual, new List<string> { "one" });

		internal static readonly PropertyRule PowerPoint = new PropertyRule(FileTypeProperty, LocStringId.Type_PowerPoint, PropertyRuleOperator.IsEqual, new List<string> { "ppt", "pptx", "pptm" });

		internal static readonly PropertyRule Publisher = new PropertyRule(FileTypeProperty, LocStringId.Type_Publisher, PropertyRuleOperator.IsEqual, new List<string> { "pub" });

		internal static readonly PropertyRule Visio = new PropertyRule(FileTypeProperty, LocStringId.Type_Visio, PropertyRuleOperator.IsEqual, new List<string> { "vdw", "vdx", "vsd", "vss", "vst", "vsx", "vtx" });

		internal static readonly PropertyRule Access = new PropertyRule(FileTypeProperty, LocStringId.Type_Access, PropertyRuleOperator.IsEqual, new List<string> { "accdb", "accdc", "accde", "accdr", "accdt" });

		internal static readonly PropertyRule Word = new PropertyRule(FileTypeProperty, LocStringId.Type_Word, PropertyRuleOperator.IsEqual, new List<string> { "docx", "doc", "docm", "dot", "dotx" });

		internal static readonly PropertyRule PDF = new PropertyRule(FileTypeProperty, LocStringId.Type_PDF, PropertyRuleOperator.IsEqual, new List<string> { "pdf" });

		internal static readonly PropertyRule Text = new PropertyRule(FileTypeProperty, LocStringId.Type_Text, PropertyRuleOperator.IsEqual, new List<string> { "odt", "txt", "url", "csv" });

		internal static readonly PropertyRule MicroBlog = new PropertyRule(MicroBlogTypeProperty, LocStringId.Type_MicroBlog, PropertyRuleOperator.IsEqual, new List<string>
		{
			2.ToString(CultureInfo.InvariantCulture),
			4.ToString(CultureInfo.InvariantCulture)
		});

		internal static readonly PropertyRule Webpage = new PropertyRule(FileTypeProperty, LocStringId.Type_Webpage, PropertyRuleOperator.IsEqual, new List<string> { "html", "mhtml" });

		internal static readonly PropertyRule NoDocumentLibraryContents = new PropertyRule(ContentClassProperty, PropertyRuleOperator.NotEqual, new List<string> { "sts_listitem_documentlibrary" });

		internal static readonly PropertyRule ZIP = new PropertyRule(FileTypeProperty, LocStringId.Type_ZIP, PropertyRuleOperator.IsEqual, new List<string> { "zip" });

		internal static readonly PropertyRule XML = new PropertyRule(FileTypeProperty, LocStringId.Type_XML, PropertyRuleOperator.IsEqual, new List<string> { "xml", "infopathml" });

		internal static readonly PropertyRule DiscussionBoard = new PropertyRule(ContentClassProperty, LocStringId.Type_DiscussionBoard, PropertyRuleOperator.IsEqual, new List<string> { "sts_list_discussionboard", "sts_listitem_discussionboard" });

		internal static readonly PropertyRule DocumentLibrary = new PropertyRule(ContentClassProperty, LocStringId.Type_DocumentLibrary, PropertyRuleOperator.IsEqual, new List<string> { "sts_list_documentlibrary" });

		internal static readonly PropertyRule List = new PropertyRule(ContentClassProperty, LocStringId.Type_List, PropertyRuleOperator.IsEqual, new List<string>
		{
			"sts_list", "sts_list_432", "sts_list_genericlist", "sts_list_agenda", "sts_list_announcements", "sts_list_contacts", "sts_list_events", "sts_list_issuetracking", "sts_list_links", "urn:content-class:spspeople",
			"sts_list_gantttasks", "urn:content-classes:spssiteregistry", "sts_list_tasks"
		});

		internal static readonly PropertyRule Site = new PropertyRule(ContentClassProperty, LocStringId.Type_SharePointSite, PropertyRuleOperator.IsEqual, new List<string> { "sts_site", "sts_web" });

		internal static readonly PropertyRule Survey = new PropertyRule(ContentClassProperty, LocStringId.Type_Survey, PropertyRuleOperator.IsEqual, new List<string> { "sts_list_survey", "sts_listitem_survey" });

		internal static readonly PropertyRule Wiki = new PropertyRule(ContentTypeIdProperty, LocStringId.Type_Wiki, PropertyRuleOperator.StartsWith, new List<string> { "0x010108", "0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF39004C1F8B46085B4d22B1CDC3DE08CFFB9C" });

		internal static readonly PropertyRule SharePointVideo = new PropertyRule(ContentTypeIdProperty, LocStringId.Type_SharePointVideo, PropertyRuleOperator.StartsWith, new List<string> { "0x0120D520A808", "0x010100F3754F12A9B6490D9622A01FE9D8F012" });

		internal static readonly PropertyRule VideoFile = new PropertyRule(SecondaryFileExtensionProperty, LocStringId.Type_VideoFile, PropertyRuleOperator.IsEqual, SearchAdminUtils.FileExtensions.Video.ToList());

		internal static readonly PropertyRule ListItem = new PropertyRule(ContentClassProperty, LocStringId.Type_ListItem, PropertyRuleOperator.IsEqual, new List<string>
		{
			"sts_listitem_6510", "sts_listitem_contacts", "sts_listitem_events", "sts_listitem_issuetracking", "sts_listitem_links", "urn:content-classes:spslisting", "urn:content-class:spslisting:news", "urn:content-classes:spspersonlisting", "sts_listitem_gantttasks", "urn:content-class:spssearchquery",
			"urn:content-classes:spssitelisting", "sts_listitem_tasks", "urn:content-classes:spstextlisting", "sts_listitem_genericlist"
		});

		internal static readonly PropertyRule Community = new PropertyRule(WebTemplateProperty, LocStringId.Type_Community, PropertyRuleOperator.IsEqual, new List<string> { "COMMUNITY" });

		internal static readonly PropertyRule Discussion = new PropertyRule(ContentTypeIdProperty, LocStringId.Type_Discussion, PropertyRuleOperator.StartsWith, new List<string> { SearchAdminUtils.ContentTypeIds.Discussion });

		internal static readonly PropertyRule Reply = new PropertyRule(ContentTypeIdProperty, LocStringId.Type_Reply, PropertyRuleOperator.StartsWith, new List<string> { SearchAdminUtils.ContentTypeIds.Reply });

		private static Dictionary<LocStringId, PropertyRule> _Map;

		internal static Dictionary<LocStringId, PropertyRule> Map
		{
			get
			{
				if (_Map == null)
				{
					_Map = new Dictionary<LocStringId, PropertyRule>();
					AddMappedRule(_Map, Discussion);
					AddMappedRule(_Map, Email);
					AddMappedRule(_Map, Image);
					AddMappedRule(_Map, Access);
					AddMappedRule(_Map, Excel);
					AddMappedRule(_Map, OneNote);
					AddMappedRule(_Map, PowerPoint);
					AddMappedRule(_Map, Publisher);
					AddMappedRule(_Map, Visio);
					AddMappedRule(_Map, Word);
					AddMappedRule(_Map, PDF);
					AddMappedRule(_Map, Reply);
					AddMappedRule(_Map, Blog);
					AddMappedRule(_Map, MicroBlog);
					AddMappedRule(_Map, Community);
					AddMappedRule(_Map, DiscussionBoard);
					AddMappedRule(_Map, DocumentLibrary);
					AddMappedRule(_Map, List);
					AddMappedRule(_Map, ListItem);
					AddMappedRule(_Map, PictureLibrary);
					AddMappedRule(_Map, PictureLibraryListItem);
					AddMappedRule(_Map, Site);
					AddMappedRule(_Map, Survey);
					AddMappedRule(_Map, SharePointVideo);
					AddMappedRule(_Map, Wiki);
					AddMappedRule(_Map, Text);
					AddMappedRule(_Map, VideoFile);
					AddMappedRule(_Map, Webpage);
					AddMappedRule(_Map, XML);
					AddMappedRule(_Map, ZIP);
				}
				return _Map;
			}
		}

		private static void AddMappedRule(Dictionary<LocStringId, PropertyRule> dictionary, PropertyRule rule)
		{
			if (rule.RuleNameLSID.HasValue)
			{
				dictionary.Add(rule.RuleNameLSID.Value, rule);
			}
		}
	}

	private List<string> _PropertyValues;

	private PropertyRuleOperator _PropertyOperator;

	private string _PropertyName;

	private LocStringId? _RuleNameLSID;

	[DataMember]
	public List<string> PropertyValues
	{
		get
		{
			return _PropertyValues;
		}
		set
		{
			if (_PropertyValues == null)
			{
				_PropertyValues = new List<string>();
			}
			_PropertyValues = value;
		}
	}

	[DataMember]
	public PropertyRuleOperator PropertyOperator
	{
		get
		{
			return _PropertyOperator;
		}
		set
		{
			_PropertyOperator = value;
		}
	}

	[DataMember]
	public string PropertyName
	{
		get
		{
			return _PropertyName;
		}
		set
		{
			_PropertyName = value;
		}
	}

	[DataMember]
	internal LocStringId? RuleNameLSID
	{
		get
		{
			return _RuleNameLSID;
		}
		set
		{
			_RuleNameLSID = value;
		}
	}

	public PropertyRule()
	{
		_PropertyValues = new List<string>();
	}

	public PropertyRule(string propertyName, PropertyRuleOperator propertyOperator)
	{
		_PropertyValues = new List<string>();
		_PropertyOperator = propertyOperator;
		_PropertyName = propertyName;
	}

	public PropertyRule(string propertyName, PropertyRuleOperator propertyOperator, List<string> conditions)
	{
		_PropertyValues = conditions;
		_PropertyName = propertyName;
		_PropertyOperator = propertyOperator;
	}

	internal PropertyRule(string propertyName, LocStringId ruleNameLSID, PropertyRuleOperator propertyOperator, List<string> conditions)
	{
		_PropertyValues = conditions;
		_PropertyName = propertyName;
		_RuleNameLSID = ruleNameLSID;
		_PropertyOperator = propertyOperator;
	}

	public void AddValue(string value)
	{
		_PropertyValues.Add(value);
	}

	public bool AlwaysMatches()
	{
		return _PropertyValues.Count == 0;
	}

	public override string ToString()
	{
		string empty = string.Empty;
		bool flag = true;
		empty += "(";
		foreach (string propertyValue in _PropertyValues)
		{
			if (!flag)
			{
				empty = ((!PropertyOperator.JoinedByOr) ? (empty + " AND ") : (empty + " OR "));
			}
			else
			{
				flag = false;
			}
			empty += GetConditionString(propertyValue);
		}
		return empty + ")";
	}

	internal bool Validate()
	{
		if (string.IsNullOrEmpty(PropertyName))
		{
			return false;
		}
		foreach (string propertyValue in PropertyValues)
		{
			if (!ValidateCondition(propertyValue))
			{
				return false;
			}
		}
		return true;
	}

	private string GetConditionString(string value)
	{
		string empty = string.Empty;
		string text = PropertyName;
		if (PropertyOperator.IsQuoted)
		{
			text = "ToLower(" + PropertyName + ")";
		}
		if (!PropertyOperator.IsFunction)
		{
			return empty + text + PropertyOperator.Representation + GetValueString(value);
		}
		string text2 = empty;
		return text2 + PropertyOperator.Representation + "(" + text + "," + GetValueString(value) + ")";
	}

	private string GetValueString(string value)
	{
		string empty = string.Empty;
		if (PropertyOperator.IsQuoted)
		{
			return empty + "ToLower(\"" + value + "\")";
		}
		return empty + value;
	}

	private bool ValidateCondition(string value)
	{
		if (PropertyOperator.IsQuoted && value == null)
		{
			return false;
		}
		return true;
	}
}
