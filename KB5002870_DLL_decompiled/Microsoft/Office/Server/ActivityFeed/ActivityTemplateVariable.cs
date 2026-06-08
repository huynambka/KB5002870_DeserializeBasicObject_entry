using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.ServiceModel.Syndication;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.ActivityFeed;

[DesignerCategory("code")]
[Serializable]
public class ActivityTemplateVariable
{
	internal const string AFTag_DateOnly = "DateOnly";

	internal const string AFTag_Href = "Href";

	internal const string AFTag_Link = "Link";

	internal const string AFTag_Link2 = "Link2";

	internal const string AFTag_List = "List";

	internal const string AFTag_Name = "Name";

	internal const string AFTag_Owner = "Owner";

	internal const string AFTag_PublishDate = "PublishDate";

	internal const string AFTag_Publisher = "Publisher";

	internal const string AFTag_Separator = "Separator";

	internal const string AFTag_Size = "Size";

	internal const string AFTag_Title = "Title";

	internal const string AFTag_URI = "Uri";

	internal const string AFTag_Value = "Value";

	internal static Dictionary<string, ActivityManager.TagSerializer> TagHandlers;

	internal static XmlSerializer XmlSerializer;

	public DateTime DateOnly
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool DateOnlySpecified
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Link Link
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Link Link2
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public List List
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Entity Owner
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public DateTime PublishDate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Entity Publisher
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Value
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal ActivityTemplateVariable()
	{
	}

	internal ActivityTemplateVariable(ActivityTemplateVariable inATV)
	{
	}

	public static string OwnerToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string PublisherToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string PublishDateToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string NameToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string ValueToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string LinkToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string Link2ToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string DateOnlyToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string ListToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string SizeToString(string tag, ActivityTemplateVariable atv, ContentType ct, CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void CreateElementExtensions(SyndicationItem si)
	{
	}
}
