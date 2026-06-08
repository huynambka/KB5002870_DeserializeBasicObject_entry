using System.CodeDom.Compiler;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DataOnly_IExpFeatureClient_Implementation_ : IExpFeatureClient, IExpFeatureToggle, IExpFeature, IVariantObjectInstance, IVariantObjectInstanceProvider
{
	internal string _Name_MaterializedValue_;

	internal bool _Enabled_MaterializedValue_;

	internal string _ActiveFlight_MaterializedValue_;

	VariantContextSnapshot IVariantObjectInstance.Context => null;

	public string Name => _Name_MaterializedValue_;

	public bool Enabled => _Enabled_MaterializedValue_;

	public string ActiveFlight => _ActiveFlight_MaterializedValue_;

	IVariantObjectInstance IVariantObjectInstanceProvider.GetVariantObjectInstance(VariantContextSnapshot context)
	{
		return (IVariantObjectInstance)(object)this;
	}
}
