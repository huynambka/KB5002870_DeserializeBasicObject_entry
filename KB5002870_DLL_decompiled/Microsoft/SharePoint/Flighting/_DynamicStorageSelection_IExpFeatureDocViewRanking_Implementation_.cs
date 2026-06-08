using System.CodeDom.Compiler;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DynamicStorageSelection_IExpFeatureDocViewRanking_Implementation_ : IExpFeatureDocViewRanking, IExpFeature, IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_>, IVariantObjectInstance
{
	private _DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_ dataAccessor;

	private VariantContextSnapshot context;

	VariantContextSnapshot IVariantObjectInstance.Context => context;

	_DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_ IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_>.DataAccessor => dataAccessor;

	public string Name => dataAccessor._Name_MaterializedValue_;

	public string RankingModelId
	{
		get
		{
			if (dataAccessor._RankingModelId_ValueProvider_ != null)
			{
				return dataAccessor._RankingModelId_ValueProvider_.GetValue(context);
			}
			return dataAccessor._RankingModelId_MaterializedValue_;
		}
	}

	void IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_>.Initialize(_DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_ dataAccessor, VariantContextSnapshot context)
	{
		this.dataAccessor = dataAccessor;
		this.context = context;
	}
}
