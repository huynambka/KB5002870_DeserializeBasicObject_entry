using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Results.ProviderResults;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application.Formatter;

[ServiceImplementation(typeof(ISubstreamProvider))]
[SingletonLifetime]
internal class SPSubstreamProvider : ISubstreamProvider
{
	private readonly ISelma selma;

	public SPSubstreamProvider(ISelma selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
	}

	public IEnumerable<ContentRangePair> GetSubstreams(Stream source, ICollection<RangeItemHeaderValue> ranges)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		List<ContentRangePair> list = new List<ContentRangePair>();
		RangeItemHeaderValue objB = ranges.LastOrDefault();
		foreach (RangeItemHeaderValue range in ranges)
		{
			long num = range.From ?? (source.Length - range.To.GetValueOrDefault());
			if (num < 0)
			{
				num = 0L;
			}
			long num2 = ((!range.From.HasValue) ? ((long?)null) : range.To) ?? (source.Length - 1);
			if (num2 >= source.Length)
			{
				num2 = source.Length - 1;
			}
			long length = num2 - num + 1;
			bool transferOwnership = object.ReferenceEquals(range, objB);
			list.Add(new ContentRangePair(selma.Get<ISPSubstream>((object)new
			{
				source = source,
				from = num,
				length = length,
				seekBaseEachTime = true,
				transferOwnership = transferOwnership
			}).AsStream(), new StreamRange(num, num2, (long?)source.Length)));
		}
		return list;
	}
}
