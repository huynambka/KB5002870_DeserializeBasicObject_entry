using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "61A1D689-2744-4ea3-A88B-C95BEE9803AA", Name = "LabelMatchInformation", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
internal class LabelMatchInformationCsom
{
	private string termLabel;

	private StringMatchOption? stringMatchOption;

	private int? resultCollectionSize;

	private int? lcid;

	private bool? trimUnavailable;

	private bool? defaultLabelOnly;

	private bool? excludeKeyword;

	private bool? trimDeprecated;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string TermLabel
	{
		get
		{
			return termLabel;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException(value);
			}
			termLabel = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public StringMatchOption StringMatchOption
	{
		get
		{
			if (stringMatchOption.HasValue)
			{
				return stringMatchOption.Value;
			}
			return StringMatchOption.ExactMatch;
		}
		set
		{
			stringMatchOption = value;
		}
	}

	internal StringMatchOption? StringMatchOptionInternal => stringMatchOption;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int ResultCollectionSize
	{
		get
		{
			if (resultCollectionSize.HasValue)
			{
				return resultCollectionSize.Value;
			}
			return -1;
		}
		set
		{
			resultCollectionSize = value;
		}
	}

	internal int? ResultCollectionSizeInternal => resultCollectionSize;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int Lcid
	{
		get
		{
			if (lcid.HasValue)
			{
				return lcid.Value;
			}
			return -1;
		}
		set
		{
			lcid = value;
		}
	}

	internal int? LcidInternal => lcid;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool TrimUnavailable
	{
		get
		{
			if (trimUnavailable.HasValue)
			{
				return trimUnavailable.Value;
			}
			return false;
		}
		set
		{
			trimUnavailable = value;
		}
	}

	internal bool? TrimUnavailableInternal => trimUnavailable;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool DefaultLabelOnly
	{
		get
		{
			if (defaultLabelOnly.HasValue)
			{
				return defaultLabelOnly.Value;
			}
			return false;
		}
		set
		{
			defaultLabelOnly = value;
		}
	}

	internal bool? DefaultLabelOnlyInternal => defaultLabelOnly;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool ExcludeKeyword
	{
		get
		{
			if (excludeKeyword.HasValue)
			{
				return excludeKeyword.Value;
			}
			return false;
		}
		set
		{
			excludeKeyword = value;
		}
	}

	internal bool? ExcludeKeywordInternal => excludeKeyword;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool TrimDeprecated
	{
		get
		{
			if (trimDeprecated.HasValue)
			{
				return trimDeprecated.Value;
			}
			return false;
		}
		set
		{
			trimDeprecated = value;
		}
	}

	internal bool? TrimDeprecatedInternal => trimDeprecated;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public LabelMatchInformationCsom()
	{
	}
}
