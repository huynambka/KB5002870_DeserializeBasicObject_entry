using System.Diagnostics;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipDetectionStat
{
	private int _columnPairPrunedByExactContainment;

	private int _columnPairPrunedBySampleProbing;

	private int _columnPairPrunedBySignatureComparison;

	private int _totalFullJoinQueries;

	private Stopwatch _fullJoinQueryTimer;

	private int _totalProbeQueries;

	private Stopwatch _probeQueryTimer;

	private int _totalHeadQueries;

	private Stopwatch _headQueryTimer;

	private int _totalScanQueries;

	private Stopwatch _scanQueryTimer;

	private int _totalAdmittedColumnPairs;

	private int _columnPairsPrunedByLocalPruner;

	private int _totalConflictPrunedColumnPairs;

	private int _totalConflictPruneCalls;

	public int TotalConflictPruneCalls
	{
		get
		{
			return _totalConflictPruneCalls;
		}
		set
		{
			_totalConflictPruneCalls = value;
		}
	}

	public Stopwatch ScanQueryTimer => _scanQueryTimer;

	public int TotalScanQueries
	{
		get
		{
			return _totalScanQueries;
		}
		set
		{
			_totalScanQueries = value;
		}
	}

	public int TotalFullJoinQueries
	{
		get
		{
			return _totalFullJoinQueries;
		}
		set
		{
			_totalFullJoinQueries = value;
		}
	}

	public Stopwatch FullJoinQueryTimer => _fullJoinQueryTimer;

	public int TotalProbeQueries
	{
		get
		{
			return _totalProbeQueries;
		}
		set
		{
			_totalProbeQueries = value;
		}
	}

	public Stopwatch ProbeQueryTimer => _probeQueryTimer;

	public int TotalHeadQueries
	{
		get
		{
			return _totalHeadQueries;
		}
		set
		{
			_totalHeadQueries = value;
		}
	}

	public Stopwatch HeadQueryTimer => _headQueryTimer;

	public int ColumnPairPrunedBySampleProbing
	{
		get
		{
			return _columnPairPrunedBySampleProbing;
		}
		set
		{
			_columnPairPrunedBySampleProbing = value;
		}
	}

	public int ColumnPairPrunedBySignatureComparison
	{
		get
		{
			return _columnPairPrunedBySignatureComparison;
		}
		set
		{
			_columnPairPrunedBySignatureComparison = value;
		}
	}

	public int ColumnPairPrunedByExactContainment
	{
		get
		{
			return _columnPairPrunedByExactContainment;
		}
		set
		{
			_columnPairPrunedByExactContainment = value;
		}
	}

	public int TotalAdmittedColumnPairs
	{
		get
		{
			return _totalAdmittedColumnPairs;
		}
		set
		{
			_totalAdmittedColumnPairs = value;
		}
	}

	public int ColumnPairsPrunedByLocalPruner
	{
		get
		{
			return _columnPairsPrunedByLocalPruner;
		}
		set
		{
			_columnPairsPrunedByLocalPruner = value;
		}
	}

	public int TotalConflictPrunedColumnPairs
	{
		get
		{
			return _totalConflictPrunedColumnPairs;
		}
		set
		{
			_totalConflictPrunedColumnPairs = value;
		}
	}

	public RelationshipDetectionStat()
	{
		_headQueryTimer = new Stopwatch();
		_probeQueryTimer = new Stopwatch();
		_fullJoinQueryTimer = new Stopwatch();
		_scanQueryTimer = new Stopwatch();
	}
}
