using System.Security.Permissions;
using System.Text;
using System.Threading;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class TaxonomyNavigationCacheStatistics
{
	private long currentCachedBytes;

	private int currentCachedObjects;

	private int currentCachedSites;

	private int currentCachedWebSettings;

	private int currentCachedTermSets;

	private long totalWebSettingsLoads;

	private long totalTermSetLoads;

	private long totalWebSettingsRequests;

	private long totalTermSetRequests;

	public long CurrentCachedBytes => Interlocked.CompareExchange(ref currentCachedBytes, 0L, 0L);

	public int CurrentCachedObjects => Interlocked.CompareExchange(ref currentCachedObjects, 0, 0);

	public int CurrentCachedSites => Interlocked.CompareExchange(ref currentCachedSites, 0, 0);

	public int CurrentCachedWebSettings => Interlocked.CompareExchange(ref currentCachedWebSettings, 0, 0);

	public int CurrentCachedTermSets => Interlocked.CompareExchange(ref currentCachedTermSets, 0, 0);

	public long TotalWebSettingsLoads => Interlocked.CompareExchange(ref totalWebSettingsLoads, 0L, 0L);

	public long TotalTermSetLoads => Interlocked.CompareExchange(ref totalTermSetLoads, 0L, 0L);

	public long TotalWebSettingsRequests => Interlocked.CompareExchange(ref totalWebSettingsRequests, 0L, 0L);

	public long TotalTermSetRequests => Interlocked.CompareExchange(ref totalTermSetRequests, 0L, 0L);

	internal void AdjustCurrentCachedBytes(int amountToAdd)
	{
		Interlocked.Add(ref currentCachedBytes, amountToAdd);
	}

	internal void ResetCurrentCachedBytes(long newValue)
	{
		Interlocked.Exchange(ref currentCachedBytes, newValue);
	}

	internal void AdjustCurrentCachedObjects(int amountToAdd)
	{
		Interlocked.Add(ref currentCachedObjects, amountToAdd);
	}

	internal void AdjustCurrentCachedSites(int amountToAdd)
	{
		Interlocked.Add(ref currentCachedSites, amountToAdd);
	}

	internal void AdjustCurrentCachedWebSettings(int amountToAdd)
	{
		Interlocked.Add(ref currentCachedWebSettings, amountToAdd);
	}

	internal void AdjustCurrentCachedTermSets(int amountToAdd)
	{
		Interlocked.Add(ref currentCachedTermSets, amountToAdd);
	}

	internal void AdjustTotalWebSettingsLoads(int amountToAdd)
	{
		Interlocked.Add(ref totalWebSettingsLoads, amountToAdd);
	}

	internal void AdjustTotalTermSetLoads(int amountToAdd)
	{
		Interlocked.Add(ref totalTermSetLoads, amountToAdd);
	}

	internal void AdjustTotalWebSettingsRequests(int amountToAdd)
	{
		Interlocked.Add(ref totalWebSettingsRequests, amountToAdd);
	}

	internal void AdjustTotalTermSetRequests(int amountToAdd)
	{
		Interlocked.Add(ref totalTermSetRequests, amountToAdd);
	}

	public void ResetTotals()
	{
		Interlocked.Exchange(ref totalWebSettingsRequests, 0L);
		Interlocked.Exchange(ref totalWebSettingsLoads, 0L);
		Interlocked.Exchange(ref totalTermSetRequests, 0L);
		Interlocked.Exchange(ref totalTermSetLoads, 0L);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"CurrentCachedBytes:       {CurrentCachedBytes,16:#,0}");
		stringBuilder.AppendLine($"CurrentCachedObjects:     {CurrentCachedObjects,16:#,0}");
		stringBuilder.AppendLine($"CurrentCachedSites:       {CurrentCachedSites,16:#,0}");
		stringBuilder.AppendLine($"CurrentCachedWebSettings: {CurrentCachedWebSettings,16:#,0}");
		stringBuilder.AppendLine($"CurrentCachedTermSets:    {CurrentCachedTermSets,16:#,0}");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine($"TotalWebSettingsRequests: {TotalWebSettingsRequests,16:#,0}");
		stringBuilder.AppendLine($"TotalWebSettingsLoads:    {TotalWebSettingsLoads,16:#,0}");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine($"TotalTermSetRequests:     {TotalTermSetRequests,16:#,0}");
		stringBuilder.AppendLine($"TotalTermSetLoads:        {TotalTermSetLoads,16:#,0}");
		return stringBuilder.ToString();
	}
}
