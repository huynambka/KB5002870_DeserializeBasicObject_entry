using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.OData.Edm.Csdl;

namespace Microsoft.OData.Edm.Vocabularies.V1;

internal class CapabilitiesVocabularyModel
{
	public static readonly IEdmModel Instance;

	public static readonly IEdmTerm ChangeTrackingTerm;

	static CapabilitiesVocabularyModel()
	{
		Assembly assembly = typeof(CapabilitiesVocabularyModel).GetAssembly();
		using (Stream input = assembly.GetManifestResourceStream("CapabilitiesVocabularies.xml"))
		{
			CsdlReader.TryParse(XmlReader.Create(input), out Instance, out var _);
		}
		ChangeTrackingTerm = Instance.FindDeclaredTerm("Org.OData.Capabilities.V1.ChangeTracking");
	}
}
