using System;
using System.Globalization;
using Microsoft.Ceres.DataLossPrevention.Common;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class FASTClassificationRuleDbLoaderIdentifier : IClassificationRuleLoaderIdentifier
{
	public Guid RuleSetId { get; set; }

	public bool Disabled { get; set; }

	public DateTime UpdateTimeUtc { get; set; }

	public bool UseResourceLoader => false;

	internal string FileId { get; set; }

	public int Compare(IClassificationRuleLoaderIdentifier other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (!(other is FASTClassificationRuleDbLoaderIdentifier fASTClassificationRuleDbLoaderIdentifier))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "The other instance is not in type of {0}, hence cannot be compared.", new object[1] { typeof(FASTClassificationRuleDbLoaderIdentifier).FullName });
			throw new ArgumentException(message);
		}
		if (RuleSetId == other.RuleSetId && Disabled == other.Disabled && UseResourceLoader == other.UseResourceLoader && UpdateTimeUtc == other.UpdateTimeUtc && FileId.Equals(fASTClassificationRuleDbLoaderIdentifier.FileId, StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		TimeSpan timeSpan = UpdateTimeUtc.Subtract(other.UpdateTimeUtc);
		if (timeSpan < TimeSpan.Zero)
		{
			return -1;
		}
		return 1;
	}
}
