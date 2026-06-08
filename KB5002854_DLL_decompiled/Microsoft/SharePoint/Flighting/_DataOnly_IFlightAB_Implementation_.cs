using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DataOnly_IFlightAB_Implementation_ : IFlightAB, IFlight, IVariantObjectInstance, IVariantObjectInstanceProvider
{
	internal string _Name_MaterializedValue_;

	internal string _NumberLine_MaterializedValue_;

	internal bool _Enabled_MaterializedValue_;

	internal string _Rotate_MaterializedValue_;

	internal IList<string> _RotateOn_MaterializedValue_;

	internal bool _IsCrossWorkload_MaterializedValue_;

	internal DateTime _StartTimeUtc_MaterializedValue_ = default(DateTime);

	internal DateTime _EndTimeUtc_MaterializedValue_ = default(DateTime);

	internal string _RotationSeed_MaterializedValue_;

	VariantContextSnapshot IVariantObjectInstance.Context => null;

	public string Name => _Name_MaterializedValue_;

	public string NumberLine => _NumberLine_MaterializedValue_;

	public bool Enabled => _Enabled_MaterializedValue_;

	public string Rotate => _Rotate_MaterializedValue_;

	public IList<string> RotateOn => _RotateOn_MaterializedValue_;

	public bool IsCrossWorkload => _IsCrossWorkload_MaterializedValue_;

	public DateTime StartTimeUtc => _StartTimeUtc_MaterializedValue_;

	public DateTime EndTimeUtc => _EndTimeUtc_MaterializedValue_;

	public string RotationSeed => _RotationSeed_MaterializedValue_;

	IVariantObjectInstance IVariantObjectInstanceProvider.GetVariantObjectInstance(VariantContextSnapshot context)
	{
		return (IVariantObjectInstance)(object)this;
	}
}
