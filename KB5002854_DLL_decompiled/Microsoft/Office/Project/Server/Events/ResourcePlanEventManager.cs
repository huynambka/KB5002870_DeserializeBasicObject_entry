using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class ResourcePlanEventManager
{
	public enum ResourcePlanPostEventMethods
	{
		FireResourcePlanPublished
	}

	public class StorePostMethodsToFire
	{
		private List<ResourcePlanPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private ResourcePlanEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, ResourcePlanEventManager em)
		{
			_alPostEventMethods = new List<ResourcePlanPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(ResourcePlanPostEventMethods method, PostEventArgs args)
		{
			_alPostEventMethods.Add(method);
			_alArgs.Add(args);
		}

		public void FireAllStoredPostMethods()
		{
			for (int i = 0; i < _alPostEventMethods.Count; i++)
			{
				_em.FirePostMethodByEnum(_alPostEventMethods[i], _context, _alArgs[i]);
			}
		}

		public ResourcePlanPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public ResourcePlanEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public ResourcePlanPublishingEventArgs FireResourcePlanPublishing(IPlatformContext context, ResourcePlanPublishingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ResourcePlanResourcePlanPublishing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ResourcePlanResourcePlanPublishing, "ResourcePlanResourcePlanPublishing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ResourcePlanResourcePlanPublishing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireResourcePlanPublished(IPlatformContext context, ResourcePlanPublishedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ResourcePlanResourcePlanPublished");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ResourcePlanResourcePlanPublished, "ResourcePlanResourcePlanPublished");
		}
	}

	public void FirePostMethodByEnum(ResourcePlanPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		if (method == ResourcePlanPostEventMethods.FireResourcePlanPublished)
		{
			FireResourcePlanPublished(context, (ResourcePlanPublishedEventArgs)args);
			return;
		}
		throw new Exception("Invalid Post Event Method ");
	}
}
