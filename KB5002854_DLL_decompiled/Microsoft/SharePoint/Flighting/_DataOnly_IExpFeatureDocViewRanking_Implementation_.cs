using System.CodeDom.Compiler;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DataOnly_IExpFeatureDocViewRanking_Implementation_ : IExpFeatureDocViewRanking, IExpFeature, IVariantObjectInstance, IVariantObjectInstanceProvider
{
	internal string _Name_MaterializedValue_;

	internal string _RankingModelId_MaterializedValue_;

	VariantContextSnapshot IVariantObjectInstance.Context => null;

	public string Name => _Name_MaterializedValue_;

	public string RankingModelId => _RankingModelId_MaterializedValue_;

	IVariantObjectInstance IVariantObjectInstanceProvider.GetVariantObjectInstance(VariantContextSnapshot context)
	{
		return (IVariantObjectInstance)(object)this;
	}
}
