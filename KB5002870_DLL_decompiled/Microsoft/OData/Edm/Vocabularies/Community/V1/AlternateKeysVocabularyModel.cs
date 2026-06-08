using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.OData.Edm.Csdl;

namespace Microsoft.OData.Edm.Vocabularies.Community.V1;

public static class AlternateKeysVocabularyModel
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmModel Instance;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm AlternateKeysTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	internal static readonly IEdmComplexType AlternateKeyType;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	internal static readonly IEdmComplexType PropertyRefType;

	static AlternateKeysVocabularyModel()
	{
		Assembly assembly = typeof(AlternateKeysVocabularyModel).GetAssembly();
		using (Stream input = assembly.GetManifestResourceStream("AlternateKeysVocabularies.xml"))
		{
			SchemaReader.TryParse(new XmlReader[1] { XmlReader.Create(input) }, out Instance, out var _);
		}
		AlternateKeysTerm = Instance.FindDeclaredTerm("OData.Community.Keys.V1.AlternateKeys");
		AlternateKeyType = Instance.FindDeclaredType("OData.Community.Keys.V1.AlternateKey") as IEdmComplexType;
		PropertyRefType = Instance.FindDeclaredType("OData.Community.Keys.V1.PropertyRef") as IEdmComplexType;
	}
}
