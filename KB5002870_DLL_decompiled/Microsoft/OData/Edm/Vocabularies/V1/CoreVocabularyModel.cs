using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.OData.Edm.Csdl;

namespace Microsoft.OData.Edm.Vocabularies.V1;

public static class CoreVocabularyModel
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmModel Instance;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm ConcurrencyTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm DescriptionTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm LongDescriptionTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm IsLanguageDependentTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm RequiresTypeTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm ResourcePathTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm DereferenceableIDsTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm ConventionalIDsTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm ImmutableTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm ComputedTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm IsURLTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm AcceptableMediaTypesTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm MediaTypeTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm IsMediaTypeTerm;

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Resolver is immutable")]
	public static readonly IEdmTerm PermissionsTerm;

	internal static bool IsInitializing;

	static CoreVocabularyModel()
	{
		IsInitializing = true;
		Assembly assembly = typeof(CoreVocabularyModel).GetAssembly();
		using (Stream input = assembly.GetManifestResourceStream("CoreVocabularies.xml"))
		{
			SchemaReader.TryParse(new XmlReader[1] { XmlReader.Create(input) }, out Instance, out var _);
			IsInitializing = false;
		}
		AcceptableMediaTypesTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.AcceptableMediaTypes");
		ComputedTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.Computed");
		ConcurrencyTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.OptimisticConcurrency");
		ConventionalIDsTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.ConventionalIDs");
		DereferenceableIDsTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.DereferenceableIDs");
		DescriptionTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.Description");
		ImmutableTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.Immutable");
		IsLanguageDependentTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.IsLanguageDependent");
		IsMediaTypeTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.IsMediaType");
		IsURLTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.IsURL");
		LongDescriptionTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.LongDescription");
		MediaTypeTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.MediaType");
		RequiresTypeTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.RequiresType");
		ResourcePathTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.ResourcePath");
		PermissionsTerm = Instance.FindDeclaredTerm("Org.OData.Core.V1.Permissions");
	}
}
