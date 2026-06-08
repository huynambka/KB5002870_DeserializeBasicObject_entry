using System.CodeDom.Compiler;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DynamicStorageSelection_IExpFeatureClient_Implementation_ : IExpFeatureClient, IExpFeatureToggle, IExpFeature, IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeatureClient_DataAccessor_>, IVariantObjectInstance
{
	private _DynamicStorageSelection_IExpFeatureClient_DataAccessor_ dataAccessor;

	private VariantContextSnapshot context;

	VariantContextSnapshot IVariantObjectInstance.Context => context;

	_DynamicStorageSelection_IExpFeatureClient_DataAccessor_ IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeatureClient_DataAccessor_>.DataAccessor => dataAccessor;

	public string Name => dataAccessor._Name_MaterializedValue_;

	public bool Enabled
	{
		get
		{
			if (dataAccessor._Enabled_ValueProvider_ != null)
			{
				return dataAccessor._Enabled_ValueProvider_.GetValue(context);
			}
			return dataAccessor._Enabled_MaterializedValue_;
		}
	}

	public string ActiveFlight
	{
		get
		{
			if (dataAccessor._ActiveFlight_ValueProvider_ != null)
			{
				return dataAccessor._ActiveFlight_ValueProvider_.GetValue(context);
			}
			return dataAccessor._ActiveFlight_MaterializedValue_;
		}
	}

	void IDataAccessorBackedObject<_DynamicStorageSelection_IExpFeatureClient_DataAccessor_>.Initialize(_DynamicStorageSelection_IExpFeatureClient_DataAccessor_ dataAccessor, VariantContextSnapshot context)
	{
		this.dataAccessor = dataAccessor;
		this.context = context;
	}
}
