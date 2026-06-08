using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class ClientClassificationContext : ClassificationContext
{
	public override string SensitiveType { get; set; }

	public override IList<MatchEntry> Matches { get; set; }

	public override void WriteTo(TextWriter writer)
	{
		throw new NotSupportedException();
	}

	protected override string GetContextString(uint start, uint length)
	{
		throw new NotSupportedException();
	}
}
