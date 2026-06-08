using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class PlanCompilationContext
{
	public IDictionary<string, QueryObjectParameter> ExpectedParameters { get; set; }

	public IMSysAso IMSysAso { get; set; }

	public MetaDataCache MetaDataCache { get; set; }

	public CultureInfo CollationLocale { get; set; }

	public PlanCompilationContext(IMSysAso msysAso, MetaDataCache metaDataCache, int estimatedParameterCount)
	{
		ExpectedParameters = new Dictionary<string, QueryObjectParameter>(estimatedParameterCount);
		IMSysAso = msysAso;
		MetaDataCache = metaDataCache;
		CollationLocale = msysAso.CollationLocale;
	}
}
