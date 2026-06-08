using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class PerformanceInfoWrapper
{
	private long maxDiagramSize;

	private int maxDiagramCacheAge;

	private int minDiagramCacheAge;

	private int maxRecalcDuration;

	private long maxCacheSize;

	public long MaxDiagramSize => maxDiagramSize;

	public int MinDiagramCacheAge => minDiagramCacheAge;

	public int MaxDiagramCacheAge => maxDiagramCacheAge;

	public int MaxRecalcDuration => maxRecalcDuration;

	public long MaxCacheSize => maxCacheSize;

	public PerformanceInfoWrapper(long diagramSize, int cacheAgeMin, int cacheAgeMax, int recalcDuration, long maxCacheSize)
	{
		maxDiagramCacheAge = cacheAgeMax;
		minDiagramCacheAge = cacheAgeMin;
		maxDiagramSize = diagramSize / 1048576;
		maxRecalcDuration = recalcDuration;
		this.maxCacheSize = maxCacheSize;
	}
}
