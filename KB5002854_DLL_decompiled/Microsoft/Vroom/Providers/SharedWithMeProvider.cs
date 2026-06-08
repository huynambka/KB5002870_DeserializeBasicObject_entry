using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Providers.Substrate;

namespace Microsoft.Vroom.Providers;

internal class SharedWithMeProvider : ISharedWithMeProvider
{
	private readonly ISelma selma;

	private readonly ITracer tracer;

	private readonly ISubstrateProvider substrateProvider;

	public SharedWithMeProvider(ISelma selma, ISubstrateProvider substrateProvider, ITracer tracer)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		ObjectExtensions.ThrowIfArgumentNull((object)substrateProvider, "substrateProvider");
		this.selma = selma;
		this.tracer = tracer;
		this.substrateProvider = substrateProvider;
	}

	public ItemsFacet GetSharedWithMeItems()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		List<SubstrateItem> officeInsights = substrateProvider.GetOfficeInsights(new SubstrateRequestOptions());
		List<Item> list = new List<Item>();
		tracer.LogCustomProperty("SubstrateItemCount", "NullOrEmpty");
		try
		{
			if (officeInsights != null && officeInsights.Any())
			{
				tracer.LogCustomProperty("SubstrateItemCount", officeInsights.Count.ToString());
				list.AddRange(officeInsights.Select(delegate(SubstrateItem substrateItem)
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Expected O, but got Unknown
					Item val = new Item();
					val.Id = substrateItem.Id;
					val.Name = substrateItem.ResourceVisualization.Title;
					return val;
				}));
			}
		}
		catch (Exception ex)
		{
			tracer.Error(ex.ToString());
			throw;
		}
		finally
		{
			tracer.FinalizeLogs();
		}
		return new ItemsFacet((IEnumerable<Item>)list);
	}
}
