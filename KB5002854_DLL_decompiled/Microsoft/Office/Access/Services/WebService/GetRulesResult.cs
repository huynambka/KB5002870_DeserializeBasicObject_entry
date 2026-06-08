using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Access.SharedClient.Logic;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetRulesResult : ServiceResult
{
	[DataMember]
	public List<Rule> Rules { get; private set; }

	public GetRulesResult()
		: this(null)
	{
	}

	internal GetRulesResult(IEnumerable<Rule> rules)
	{
		Rules = new List<Rule>(rules);
	}
}
