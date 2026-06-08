using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "56747951-DF44-4bed-BF36-2B3BDDF587F9", Name = "CustomPropertyMatchInformation", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
internal class CustomPropertyMatchInformationCsom
{
	private string customPropertyName;

	private string customPropertyValue;

	private StringMatchOption? stringMatchOption;

	private int? resultCollectionSize;

	private bool? trimUnavailable;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string CustomPropertyName
	{
		get
		{
			return customPropertyName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException(value);
			}
			customPropertyName = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string CustomPropertyValue
	{
		get
		{
			return customPropertyValue;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException(value);
			}
			customPropertyValue = value;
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
	public CustomPropertyMatchInformationCsom()
	{
	}
}
