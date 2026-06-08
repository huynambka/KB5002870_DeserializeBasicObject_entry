namespace Microsoft.AnalysisServices.Tabular;

internal class Defaults
{
	public const RelationshipEndCardinality RelationshipFromCardinality = RelationshipEndCardinality.Many;

	public const RelationshipEndCardinality RelationshipToCardinality = RelationshipEndCardinality.One;

	public const string ExternalRoleMemberIdentityProvider = "default";

	public const RefreshType RefreshTypeInJsonApi = RefreshType.Full;
}
