using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.CompliancePolicy.Classification;

public sealed class ClassificationRuleStoreImpl : InMemoryClassificationRuleStore
{
	public ClassificationRuleStoreImpl()
	{
		using Stream item = ClassificationUtils.GetBuiltInDlpSensitiveInformationCollectionStream();
		Initialize(new Dictionary<Guid, IEnumerable<Stream>> { 
		{
			ClassificationUtils.OobRulePackId,
			new List<Stream> { item }
		} });
	}
}
