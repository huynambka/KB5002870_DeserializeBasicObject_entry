using System;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class VariationContext : IDisposable
{
	[ThreadStatic]
	private static SPSite rootSite;

	[ThreadStatic]
	private static SPWeb rootWeb;

	[ThreadStatic]
	private static SPWeb variationRootWeb;

	[ThreadStatic]
	private static TimerJobUtility timerJobUtility;

	private bool disposed;

	private SPSite originalRootSite;

	private SPWeb originalRootWeb;

	private SPWeb originalVariationRootWeb;

	private TimerJobUtility originalTimerJobUtility;

	internal static SPSite RootSite
	{
		get
		{
			return rootSite;
		}
		private set
		{
			rootSite = value;
		}
	}

	internal static SPWeb RootWeb
	{
		get
		{
			return rootWeb;
		}
		private set
		{
			rootWeb = value;
		}
	}

	internal static SPWeb VariationRootWeb
	{
		get
		{
			return variationRootWeb;
		}
		private set
		{
			variationRootWeb = value;
		}
	}

	internal static TimerJobUtility TimerJobUtility
	{
		get
		{
			return timerJobUtility;
		}
		private set
		{
			timerJobUtility = value;
		}
	}

	internal VariationContext(SPSite rootSite, SPWeb rootWeb, SPWeb variationRootWeb, TimerJobUtility timerJobUtility)
	{
		originalRootSite = RootSite;
		originalRootWeb = RootWeb;
		originalVariationRootWeb = VariationRootWeb;
		originalTimerJobUtility = TimerJobUtility;
		RootSite = rootSite;
		RootWeb = rootWeb;
		VariationRootWeb = variationRootWeb;
		TimerJobUtility = timerJobUtility;
	}

	internal VariationContext(TimerJobUtility timerJobUtility)
		: this(RootSite, RootWeb, VariationRootWeb, timerJobUtility)
	{
	}

	internal VariationContext(SPSite rootSite, SPWeb rootWeb, SPWeb variationRootWeb)
		: this(rootSite, rootWeb, variationRootWeb, TimerJobUtility)
	{
	}

	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			RootSite = originalRootSite;
			RootWeb = originalRootWeb;
			VariationRootWeb = originalVariationRootWeb;
			TimerJobUtility = originalTimerJobUtility;
		}
	}
}
