using System;

namespace Microsoft.AnalysisServices.Tabular;

internal sealed class DependencyResult
{
	private object dependent;

	private DependencyType type;

	private string description;

	public object Dependent => dependent;

	public DependencyType Type => type;

	public string Description => description;

	internal DependencyResult(object dependent, DependencyType type, string description)
	{
		if (dependent == null)
		{
			throw new ArgumentNullException("dependent");
		}
		if (description == null)
		{
			throw new ArgumentNullException("description");
		}
		this.dependent = dependent;
		this.type = type;
		this.description = description;
	}
}
