using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QuerySuggestionRange", ServerTypeId = "{6B42D4EE-3341-42EB-84B8-9DAE18493482}", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class QuerySuggestionRange
{
	private int _start;

	private int _length;

	[ClientCallable]
	[DataMember]
	public int Start
	{
		get
		{
			return _start;
		}
		set
		{
			_start = value;
		}
	}

	[ClientCallable]
	[DataMember]
	public int Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = value;
		}
	}

	internal QuerySuggestionRange(int start, int length)
	{
		_start = start;
		_length = length;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "QuerySuggestionRange(Start={0}, Length={1})", new object[2] { Start, Length });
	}
}
