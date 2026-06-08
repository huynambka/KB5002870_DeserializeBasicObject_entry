using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DocumentInfo
{
	public const ushort V15M1DogfoodLabel = 2714;

	private string url;

	private string title;

	private string subject;

	private string creator;

	private string keywords;

	private string description;

	private string category;

	private string manager;

	private string company;

	private Version appVersion;

	private DateTime timePrinted;

	private DateTime timeCreated;

	private DateTime timeSaved;

	private bool isMetric;

	private ushort buildLabel;

	private UnsupportedFeatures unsupportedFeatures;

	private bool existDataBindingConflicts;

	private string languageID;

	private ExtensionFunctions extensionFunctions;

	private bool hasExtensionCellDefs;

	public string Url
	{
		get
		{
			return url;
		}
		set
		{
			url = value;
		}
	}

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public string Subject
	{
		get
		{
			return subject;
		}
		set
		{
			subject = value;
		}
	}

	public string Creator
	{
		get
		{
			return creator;
		}
		set
		{
			creator = value;
		}
	}

	public string Keywords
	{
		get
		{
			return keywords;
		}
		set
		{
			keywords = value;
		}
	}

	public string Description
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

	public string Category
	{
		get
		{
			return category;
		}
		set
		{
			category = value;
		}
	}

	public string Manager
	{
		get
		{
			return manager;
		}
		set
		{
			manager = value;
		}
	}

	public string Company
	{
		get
		{
			return company;
		}
		set
		{
			company = value;
		}
	}

	public Version AppVersion
	{
		get
		{
			return appVersion;
		}
		set
		{
			appVersion = value;
		}
	}

	public DateTime TimePrinted
	{
		get
		{
			return timePrinted;
		}
		set
		{
			timePrinted = value;
		}
	}

	public DateTime TimeCreated
	{
		get
		{
			return timeCreated;
		}
		set
		{
			timeCreated = value;
		}
	}

	public DateTime TimeSaved
	{
		get
		{
			return timeSaved;
		}
		set
		{
			timeSaved = value;
		}
	}

	public bool IsMetric
	{
		get
		{
			return isMetric;
		}
		set
		{
			isMetric = value;
		}
	}

	public ushort BuildLabel
	{
		get
		{
			return buildLabel;
		}
		set
		{
			buildLabel = value;
		}
	}

	public string LanguageID
	{
		get
		{
			return languageID;
		}
		set
		{
			languageID = value;
		}
	}

	public UnsupportedFeatures UnsupportedFeatures => unsupportedFeatures;

	public bool ExistDataBindingConflicts
	{
		get
		{
			return existDataBindingConflicts;
		}
		set
		{
			existDataBindingConflicts = value;
		}
	}

	internal ExtensionFunctions ExtensionFunctions
	{
		get
		{
			return extensionFunctions;
		}
		set
		{
			extensionFunctions = value;
		}
	}

	internal bool HasExtensionCellDefs
	{
		get
		{
			return hasExtensionCellDefs;
		}
		set
		{
			hasExtensionCellDefs = value;
		}
	}

	internal DocumentInfo()
	{
		buildLabel = 2714;
	}

	public void AddUnsupportFeature(UnsupportedFeatures unsupportFeature)
	{
		unsupportedFeatures |= unsupportFeature;
	}

	internal bool IsExtensionFunction(string name)
	{
		if (extensionFunctions == null)
		{
			return false;
		}
		return extensionFunctions.IsExtensionFunction(name);
	}
}
