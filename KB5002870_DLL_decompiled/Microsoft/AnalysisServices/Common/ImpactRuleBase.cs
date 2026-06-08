namespace Microsoft.AnalysisServices.Common;

public class ImpactRuleBase
{
	private string[] pathMatch;

	private string[] newPathMatch;

	public ImpactType ImpactType { get; protected set; }

	public string[] PathMatch => pathMatch;

	public string[] NewPathMatch => newPathMatch;

	public bool UseMatchStart { get; protected set; }

	protected ImpactRuleBase(ImpactType impactType, string[] pathMatch, string[] newPathMatch, bool useMatchStart)
	{
		ImpactType = impactType;
		this.pathMatch = pathMatch;
		this.newPathMatch = newPathMatch;
		UseMatchStart = useMatchStart;
	}
}
