using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class RelationshipDetectionStatSnapshot
{
	private int _columnPairPrunedByExactContainment;

	private int _columnPairPrunedBySampleProbing;

	private int _columnPairPrunedBySignatureComparison;

	private int _totalFullJoinQueries;

	private TimeSpan _fullJoinQueryTime;

	private int _totalProbeQueries;

	private TimeSpan _probeQueryTime;

	private int _totalHeadQueries;

	private TimeSpan _headQueryTime;

	private int _totalScanQueries;

	private TimeSpan _scanQueryTime;

	private int _totalConflictPrunedColumnPairs;

	private int _totalConflictPruneCalls;

	public int TotalConflictPruneCalls => _totalConflictPruneCalls;

	public TimeSpan ScanQueryTime => _scanQueryTime;

	public int TotalScanQueries => _totalScanQueries;

	public int TotalFullJoinQueries => _totalFullJoinQueries;

	public TimeSpan FullJoinQueryTime => _fullJoinQueryTime;

	public int TotalProbeQueries => _totalProbeQueries;

	public TimeSpan ProbeQueryTime => _probeQueryTime;

	public int TotalHeadQueries => _totalHeadQueries;

	public TimeSpan HeadQueryTime => _headQueryTime;

	public int ColumnPairPrunedBySampleProbing => _columnPairPrunedBySampleProbing;

	public int ColumnPairPrunedBySignatureComparison => _columnPairPrunedBySignatureComparison;

	public int ColumnPairPrunedByExactContainment => _columnPairPrunedByExactContainment;

	public int TotalConflictPrunedColumnPairs => _totalConflictPrunedColumnPairs;

	public RelationshipDetectionStatSnapshot(RelationshipDetectionStat stat)
	{
		_columnPairPrunedByExactContainment = stat.ColumnPairPrunedByExactContainment;
		_columnPairPrunedBySampleProbing = stat.ColumnPairPrunedBySampleProbing;
		_columnPairPrunedBySignatureComparison = stat.ColumnPairPrunedBySignatureComparison;
		_totalFullJoinQueries = stat.TotalFullJoinQueries;
		_fullJoinQueryTime = stat.FullJoinQueryTimer.Elapsed;
		_totalProbeQueries = stat.TotalProbeQueries;
		_probeQueryTime = stat.ProbeQueryTimer.Elapsed;
		_totalHeadQueries = stat.TotalHeadQueries;
		_headQueryTime = stat.HeadQueryTimer.Elapsed;
		_totalScanQueries = stat.TotalScanQueries;
		_scanQueryTime = stat.ScanQueryTimer.Elapsed;
		_totalConflictPrunedColumnPairs = stat.TotalConflictPrunedColumnPairs;
		_totalConflictPruneCalls = stat.TotalConflictPruneCalls;
	}
}
