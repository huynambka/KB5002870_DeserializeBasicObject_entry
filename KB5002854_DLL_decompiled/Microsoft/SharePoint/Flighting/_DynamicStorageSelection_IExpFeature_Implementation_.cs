using System.CodeDom.Compiler;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DynamicStorageSelection_IExpFeature_Implementation_ : IExpFeature, IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeature_DataAccessor_>, IVariantObjectInstance
{
	private _DynamicStorageSelection_IExpFeature_DataAccessor_ dataAccessor;

	private VariantContextSnapshot context;

	VariantContextSnapshot IVariantObjectInstance.Context => context;

	_DynamicStorageSelection_IExpFeature_DataAccessor_ IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeature_DataAccessor_>.DataAccessor => dataAccessor;

	public string Name => dataAccessor._Name_MaterializedValue_;

	void IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeature_DataAccessor_>.Initialize(_DynamicStorageSelection_IExpFeature_DataAccessor_ dataAccessor, VariantContextSnapshot context)
	{
		this.dataAccessor = dataAccessor;
		this.context = context;
	}
}
