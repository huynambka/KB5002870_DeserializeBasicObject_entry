namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ApprovalScore
{
	private ApprovalScoreCriteria _asc;

	public bool PassesTypeCriteria
	{
		get
		{
			return (_asc & ApprovalScoreCriteria.PassesTypeCriteria) > (ApprovalScoreCriteria)0;
		}
		set
		{
			if (value)
			{
				_asc |= ApprovalScoreCriteria.PassesTypeCriteria;
			}
		}
	}

	public bool PassesProjectCriteria
	{
		get
		{
			return (_asc & ApprovalScoreCriteria.PassesProjectCriteria) > (ApprovalScoreCriteria)0;
		}
		set
		{
			if (value)
			{
				_asc |= ApprovalScoreCriteria.PassesProjectCriteria;
			}
		}
	}

	public bool PassesResourceCriteria
	{
		get
		{
			return (_asc & ApprovalScoreCriteria.PassesResourceCriteria) > (ApprovalScoreCriteria)0;
		}
		set
		{
			if (value)
			{
				_asc |= ApprovalScoreCriteria.PassesResourceCriteria;
			}
		}
	}

	public bool PassesDelegationCriteria
	{
		get
		{
			return (_asc & ApprovalScoreCriteria.PassesDelegationCriteria) > (ApprovalScoreCriteria)0;
		}
		set
		{
			if (value)
			{
				_asc |= ApprovalScoreCriteria.PassesDelegationCriteria;
			}
		}
	}

	public bool PassesAllCriteria => _asc == ApprovalScoreCriteria.PassesAllCriteria;

	public bool PassesAllDelegationCriteria => _asc == ApprovalScoreCriteria.PassesAllDelegationCriteria;

	public ApprovalScore()
	{
		_asc = (ApprovalScoreCriteria)0;
	}
}
