using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DynamicStorageSelection_IFlight_DataAccessor_ : VariantObjectDataAccessorBase<IFlight, _DynamicStorageSelection_IFlight_Implementation_, _DynamicStorageSelection_IFlight_DataAccessor_>
{
	internal string _Name_MaterializedValue_;

	internal string _NumberLine_MaterializedValue_;

	internal ValueProvider<string> _NumberLine_ValueProvider_;

	internal bool _Enabled_MaterializedValue_;

	internal ValueProvider<bool> _Enabled_ValueProvider_;

	internal string _Rotate_MaterializedValue_;

	internal ValueProvider<string> _Rotate_ValueProvider_;

	internal IList<string> _RotateOn_MaterializedValue_;

	internal ValueProvider<IList<string>> _RotateOn_ValueProvider_;

	internal bool _IsCrossWorkload_MaterializedValue_;

	internal ValueProvider<bool> _IsCrossWorkload_ValueProvider_;

	internal DateTime _StartTimeUtc_MaterializedValue_ = default(DateTime);

	internal ValueProvider<DateTime> _StartTimeUtc_ValueProvider_;
}
