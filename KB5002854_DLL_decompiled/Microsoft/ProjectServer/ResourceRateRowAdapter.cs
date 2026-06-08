using System;
using System.Data;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ResourceRateRowAdapter : ICostRateData
{
	private ResourceDataSet.ResourceRatesRow _rateRow;

	public double CostPerUse
	{
		get
		{
			if (_rateRow != null && !_rateRow.IsRES_COST_PER_USENull())
			{
				return _rateRow.RES_COST_PER_USE / 100.0;
			}
			return 0.0;
		}
		set
		{
			_rateRow.RES_COST_PER_USE = value * 100.0;
			AddRowToDataSet();
		}
	}

	public DateTime EffectiveDate
	{
		get
		{
			if (_rateRow != null && !_rateRow.IsRES_RATE_EFFECTIVE_DATENull())
			{
				return _rateRow.RES_RATE_EFFECTIVE_DATE;
			}
			return ValidationConst.MinProjectDate;
		}
		private set
		{
			if (value == ValidationConst.MinProjectDate)
			{
				_rateRow.SetRES_RATE_EFFECTIVE_DATENull();
			}
			else
			{
				_rateRow.RES_RATE_EFFECTIVE_DATE = value;
			}
			AddRowToDataSet();
		}
	}

	public double OvertimeRate
	{
		get
		{
			if (_rateRow != null && !_rateRow.IsRES_OVT_RATENull())
			{
				return _rateRow.RES_OVT_RATE;
			}
			return 0.0;
		}
		set
		{
			_rateRow.RES_OVT_RATE = value;
			AddRowToDataSet();
		}
	}

	public Guid ResUid => _rateRow.RES_UID;

	public double StandardRate
	{
		get
		{
			if (_rateRow != null && !_rateRow.IsRES_STD_RATENull())
			{
				return _rateRow.RES_STD_RATE;
			}
			return 0.0;
		}
		set
		{
			_rateRow.RES_STD_RATE = value;
			AddRowToDataSet();
		}
	}

	public int TableIdx
	{
		get
		{
			if (_rateRow == null)
			{
				PJClientCallableException ex = new PJClientCallableException(PSErrorID.GeneralUnhandledException, "The row in the ResourceRateRowAdapter should not be null");
				ULS.SendExceptionTag(21008650u, ULSCat.msoulscat_PS_ProjectResource, ex);
				throw ex;
			}
			return _rateRow.RES_RATE_TABLE;
		}
	}

	internal ResourceRateRowAdapter(ResourceDataSet.ResourceRatesRow rateRow)
	{
		_rateRow = rateRow;
	}

	internal ResourceRateRowAdapter(ResourceDataSet dataset, Guid resourceId, int rateTableIndex, DateTime? effectiveDate)
	{
		if (dataset == null)
		{
			throw new ArgumentNullException("dataset");
		}
		_rateRow = dataset.ResourceRates.NewResourceRatesRow();
		_rateRow.RES_UID = resourceId;
		_rateRow.RES_RATE_TABLE = rateTableIndex;
		if (effectiveDate.HasValue)
		{
			if (!(effectiveDate >= ValidationConst.MinProjectDate))
			{
				throw new PJClientCallableException(PSErrorID.GeneralDateNotValid, "The provided rate start date is earlier than the minimum date supported.");
			}
			EffectiveDate = effectiveDate.Value;
		}
	}

	public void Delete()
	{
		if (_rateRow.IsRES_RATE_EFFECTIVE_DATENull())
		{
			AddRowToDataSet();
			_rateRow.AcceptChanges();
		}
		_rateRow.Delete();
	}

	private void AddRowToDataSet()
	{
		if (_rateRow.RowState == DataRowState.Detached && _rateRow.Table is ResourceDataSet.ResourceRatesDataTable resourceRatesDataTable)
		{
			resourceRatesDataTable.AddResourceRatesRow(_rateRow);
		}
	}
}
