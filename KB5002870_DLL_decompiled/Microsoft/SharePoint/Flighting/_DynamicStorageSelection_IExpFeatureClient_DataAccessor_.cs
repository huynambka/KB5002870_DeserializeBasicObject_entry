using System.CodeDom.Compiler;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DynamicStorageSelection_IExpFeatureClient_DataAccessor_ : VariantObjectDataAccessorBase<IExpFeatureClient, _DynamicStorageSelection_IExpFeatureClient_Implementation_, _DynamicStorageSelection_IExpFeatureClient_DataAccessor_>
{
	internal string _Name_MaterializedValue_;

	internal bool _Enabled_MaterializedValue_;

	internal ValueProvider<bool> _Enabled_ValueProvider_;

	internal string _ActiveFlight_MaterializedValue_;

	internal ValueProvider<string> _ActiveFlight_ValueProvider_;
}
