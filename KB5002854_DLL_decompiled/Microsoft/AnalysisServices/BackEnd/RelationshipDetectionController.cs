using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipDetectionController
{
	private ICandidateGenerationSimpleTests _generationTest;

	private ILocalPruner _localPruner;

	private List<ICandidateVerifier> _integerColumnVerifiers;

	private List<ICandidateVerifier> _stringColumnVerifiers;

	private ILocalRanker _integerColumnRanker;

	private ILocalRanker _stringColumnRanker;

	private IApproximateRelationshipPolicy _integerColumnApproxRelationshipPolicy;

	private IApproximateRelationshipPolicy _stringColumnApproxRelationshipPolicy;

	private IDataFactorPolicy _dataFactorPolicy;

	private ITokenizer _tokenizer;

	public ICandidateGenerationSimpleTests CandidateGenerationTest
	{
		get
		{
			return _generationTest;
		}
		set
		{
			_generationTest = value;
		}
	}

	public ILocalPruner LocalPruner
	{
		get
		{
			return _localPruner;
		}
		set
		{
			_localPruner = value;
		}
	}

	public ITokenizer Tokenizer
	{
		get
		{
			return _tokenizer;
		}
		set
		{
			_tokenizer = value;
		}
	}

	internal List<ICandidateVerifier> IntegerColumnVerifiers => _integerColumnVerifiers;

	internal List<ICandidateVerifier> StringColumnVerifiers
	{
		get
		{
			return _stringColumnVerifiers;
		}
		set
		{
			_stringColumnVerifiers = value;
		}
	}

	internal ILocalRanker IntegerColumnRanker
	{
		get
		{
			return _integerColumnRanker;
		}
		set
		{
			_integerColumnRanker = value;
		}
	}

	internal ILocalRanker StringColumnRanker
	{
		get
		{
			return _stringColumnRanker;
		}
		set
		{
			_stringColumnRanker = value;
		}
	}

	internal IApproximateRelationshipPolicy IntegerColumnApproxRelationshipPolicy
	{
		get
		{
			return _integerColumnApproxRelationshipPolicy;
		}
		set
		{
			_integerColumnApproxRelationshipPolicy = value;
		}
	}

	internal IApproximateRelationshipPolicy StringColumnApproxRelationshipPolicy
	{
		get
		{
			return _stringColumnApproxRelationshipPolicy;
		}
		set
		{
			_stringColumnApproxRelationshipPolicy = value;
		}
	}

	internal IDataFactorPolicy DataFactorPolicy
	{
		get
		{
			return _dataFactorPolicy;
		}
		set
		{
			_dataFactorPolicy = value;
		}
	}

	internal RelationshipDetectionController()
	{
		_integerColumnVerifiers = new List<ICandidateVerifier>();
		_stringColumnVerifiers = new List<ICandidateVerifier>();
	}

	public ILocalRanker GetLocalRanker(ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		if (toColumn.DataTypeClass == DataTypeClass.String)
		{
			return StringColumnRanker;
		}
		return IntegerColumnRanker;
	}

	public List<ICandidateVerifier> GetVerifiers(ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		if (toColumn.DataTypeClass == DataTypeClass.String)
		{
			return StringColumnVerifiers;
		}
		return IntegerColumnVerifiers;
	}

	public IApproximateRelationshipPolicy GetApproximateRelationshipPolicy(RelationshipCandidate candidate)
	{
		if (candidate == null)
		{
			throw new ArgumentNullException("candidate");
		}
		if (candidate.FromColumn.DataTypeClass == DataTypeClass.String)
		{
			return StringColumnApproxRelationshipPolicy;
		}
		return IntegerColumnApproxRelationshipPolicy;
	}
}
