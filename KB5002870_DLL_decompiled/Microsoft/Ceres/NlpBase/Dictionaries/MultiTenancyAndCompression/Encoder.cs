using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;

public abstract class Encoder
{
	public virtual void RewriteRecord(IUpdateableRecord inputRecord)
	{
	}

	public virtual IDictionary<string, string> GetCompilationProperties()
	{
		return null;
	}

	public virtual byte[] GetCompilationResource()
	{
		return null;
	}
}
