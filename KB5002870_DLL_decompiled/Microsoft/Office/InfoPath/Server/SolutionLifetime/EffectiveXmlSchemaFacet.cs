using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class EffectiveXmlSchemaFacet
{
	private static readonly string[] ClientSideFacets = CreateClientSideFacets();

	internal abstract bool UsesFunctionalityNotSupportedClientSide { get; }

	internal abstract ClientSideFacet ClientSideFacet { get; }

	internal string ClientSideFacetAsString => ClientSideFacets[(int)ClientSideFacet];

	private static string[] CreateClientSideFacets()
	{
		return new string[10] { null, "LengthXsdFacet", "MinLengthXsdFacet", "MaxLengthXsdFacet", "PatternXsdFacet", "EnumerationXsdFacet", "MaxInclusiveXsdFacet", "MaxExclusiveXsdFacet", "MinExclusiveXsdFacet", "MinInclusiveXsdFacet" };
	}

	internal void RenderAsClientSnippet(ScriptWriter writer, bool isListDatatype)
	{
		if (ClientSideFacet != ClientSideFacet.None)
		{
			writer.WriteStartArray();
			writer.WriteVariableReference(ClientSideFacetAsString);
			writer.WriteStartArray();
			RenderConfigurationForClientSnippet(writer, isListDatatype);
			writer.WriteEndArray();
			writer.WriteEndArray();
		}
	}

	protected virtual void RenderConfigurationForClientSnippet(ScriptWriter writer, bool isListDatatype)
	{
		RenderConfigurationForClientSnippet(writer);
	}

	protected abstract void RenderConfigurationForClientSnippet(ScriptWriter writer);
}
