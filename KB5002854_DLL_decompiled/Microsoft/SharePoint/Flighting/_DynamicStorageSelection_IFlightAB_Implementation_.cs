using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
internal sealed class _DynamicStorageSelection_IFlightAB_Implementation_ : IFlightAB, IFlight, IDataAccessorBackedObject<_DynamicStorageSelection_IFlightAB_DataAccessor_>, IVariantObjectInstance
{
	private _DynamicStorageSelection_IFlightAB_DataAccessor_ dataAccessor;

	private VariantContextSnapshot context;

	VariantContextSnapshot IVariantObjectInstance.Context => context;

	_DynamicStorageSelection_IFlightAB_DataAccessor_ IDataAccessorBackedObject<_DynamicStorageSelection_IFlightAB_DataAccessor_>.DataAccessor => dataAccessor;

	public string Name => dataAccessor._Name_MaterializedValue_;

	public string NumberLine
	{
		get
		{
			if (dataAccessor._NumberLine_ValueProvider_ != null)
			{
				return dataAccessor._NumberLine_ValueProvider_.GetValue(context);
			}
			return dataAccessor._NumberLine_MaterializedValue_;
		}
	}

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

	public string Rotate
	{
		get
		{
			if (dataAccessor._Rotate_ValueProvider_ != null)
			{
				return dataAccessor._Rotate_ValueProvider_.GetValue(context);
			}
			return dataAccessor._Rotate_MaterializedValue_;
		}
	}

	public IList<string> RotateOn
	{
		get
		{
			if (dataAccessor._RotateOn_ValueProvider_ != null)
			{
				return dataAccessor._RotateOn_ValueProvider_.GetValue(context);
			}
			return dataAccessor._RotateOn_MaterializedValue_;
		}
	}

	public bool IsCrossWorkload
	{
		get
		{
			if (dataAccessor._IsCrossWorkload_ValueProvider_ != null)
			{
				return dataAccessor._IsCrossWorkload_ValueProvider_.GetValue(context);
			}
			return dataAccessor._IsCrossWorkload_MaterializedValue_;
		}
	}

	public DateTime StartTimeUtc
	{
		get
		{
			if (dataAccessor._StartTimeUtc_ValueProvider_ != null)
			{
				return dataAccessor._StartTimeUtc_ValueProvider_.GetValue(context);
			}
			return dataAccessor._StartTimeUtc_MaterializedValue_;
		}
	}

	public DateTime EndTimeUtc
	{
		get
		{
			if (dataAccessor._EndTimeUtc_ValueProvider_ != null)
			{
				return dataAccessor._EndTimeUtc_ValueProvider_.GetValue(context);
			}
			return dataAccessor._EndTimeUtc_MaterializedValue_;
		}
	}

	public string RotationSeed
	{
		get
		{
			if (dataAccessor._RotationSeed_ValueProvider_ != null)
			{
				return dataAccessor._RotationSeed_ValueProvider_.GetValue(context);
			}
			return dataAccessor._RotationSeed_MaterializedValue_;
		}
	}

	void IDataAccessorBackedObject<_DynamicStorageSelection_IFlightAB_DataAccessor_>.Initialize(_DynamicStorageSelection_IFlightAB_DataAccessor_ dataAccessor, VariantContextSnapshot context)
	{
		this.dataAccessor = dataAccessor;
		this.context = context;
	}
}
