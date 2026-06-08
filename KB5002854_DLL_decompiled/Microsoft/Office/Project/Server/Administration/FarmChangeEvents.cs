using System;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal class FarmChangeEvents
{
	public delegate void ConfigurationChangeReceiver(Guid objectId, SPPersistedObjectChangeEvent changeEvent);

	protected delegate RegisteredFarmChangeEvent RegisteredFarmChangeFactory(string name, SPConfigurationChangeEventHandler handler);

	private sealed class ULSVerboseTracing : IDisposable
	{
		public ULSVerboseTracing()
		{
			ULS.TraceLevelOverrideStart(ULSTraceLevel.Verbose);
		}

		public void Dispose()
		{
			ULS.TraceLevelOverrideStop();
		}
	}

	protected abstract class RegisteredFarmChangeEvent : IRegisteredFarmChangeEvent
	{
		private static long _nextInstanceId;

		private readonly long _instanceId;

		private readonly string _name;

		private readonly string _changeDescription;

		protected readonly SPConfigurationChangeEventHandler _handler;

		protected RegisteredFarmChangeEvent(string name, string changeDescription, SPConfigurationChangeEventHandler handler)
		{
			_instanceId = Interlocked.Increment(ref _nextInstanceId);
			_name = name;
			_changeDescription = changeDescription;
			_handler = handler;
		}

		public void Register()
		{
			ULS.SendTraceTag(2144398u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Farm Change Receiver {0}: Registering receiver '{1}' for {2} events in the fame", _instanceId, _name, _changeDescription);
			RegisterChangeHandler();
		}

		public void Unregister()
		{
			ULS.SendTraceTag(2144399u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Farm Change Receiver {0}: Unregistering receiver '{1}' for {2} events in the fame", _instanceId, _name, _changeDescription);
			UnregisterChangeHandler();
		}

		protected abstract void RegisterChangeHandler();

		protected abstract void UnregisterChangeHandler();
	}

	private class RegisterObjectChangedEvent : RegisteredFarmChangeEvent
	{
		public static RegisteredFarmChangeEvent GetInstance(string name, SPConfigurationChangeEventHandler handler)
		{
			return new RegisterObjectChangedEvent(name, handler);
		}

		public RegisterObjectChangedEvent(string name, SPConfigurationChangeEventHandler handler)
			: base(name, "Object Changed", handler)
		{
		}

		protected override void RegisterChangeHandler()
		{
			SPFarm.ObjectChanged += _handler;
		}

		protected override void UnregisterChangeHandler()
		{
			SPFarm.ObjectChanged -= _handler;
		}
	}

	private class RegisterObjectCreatedEvent : RegisteredFarmChangeEvent
	{
		public static RegisteredFarmChangeEvent GetInstance(string name, SPConfigurationChangeEventHandler handler)
		{
			return new RegisterObjectCreatedEvent(name, handler);
		}

		public RegisterObjectCreatedEvent(string name, SPConfigurationChangeEventHandler handler)
			: base(name, "Object Created", handler)
		{
		}

		protected override void RegisterChangeHandler()
		{
			SPFarm.ObjectCreated += _handler;
		}

		protected override void UnregisterChangeHandler()
		{
			SPFarm.ObjectCreated -= _handler;
		}
	}

	private class RegisterObjectDeletedEvent : RegisteredFarmChangeEvent
	{
		public static RegisteredFarmChangeEvent GetInstance(string name, SPConfigurationChangeEventHandler handler)
		{
			return new RegisterObjectDeletedEvent(name, handler);
		}

		public RegisterObjectDeletedEvent(string name, SPConfigurationChangeEventHandler handler)
			: base(name, "Object Deleted", handler)
		{
		}

		protected override void RegisterChangeHandler()
		{
			SPFarm.ObjectDeleted += _handler;
		}

		protected override void UnregisterChangeHandler()
		{
			SPFarm.ObjectDeleted -= _handler;
		}
	}

	private static FarmChangeEvents _theInstance = new FarmChangeEvents();

	public static IRegisteredFarmChangeEvent RegisterForObjectChanged(string name, ConfigurationChangeReceiver receiver)
	{
		return _theInstance.RegisterReceiver(name, receiver, RegisterObjectChangedEvent.GetInstance);
	}

	public static IRegisteredFarmChangeEvent RegisterForObjectCreated(string name, ConfigurationChangeReceiver receiver)
	{
		return _theInstance.RegisterReceiver(name, receiver, RegisterObjectCreatedEvent.GetInstance);
	}

	public static IRegisteredFarmChangeEvent RegisterForObjectDeleted(string name, ConfigurationChangeReceiver receiver)
	{
		return _theInstance.RegisterReceiver(name, receiver, RegisterObjectDeletedEvent.GetInstance);
	}

	protected FarmChangeEvents()
	{
	}

	protected IRegisteredFarmChangeEvent RegisterReceiver(string name, ConfigurationChangeReceiver receiver, RegisteredFarmChangeFactory factory)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("Parameter cannot be null or whitespace", "name");
		}
		if (receiver == null)
		{
			throw new ArgumentNullException("receiver");
		}
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		SPConfigurationChangeEventHandler handler = CreateReceiverDelegate(name, receiver);
		RegisteredFarmChangeEvent registeredFarmChangeEvent = factory(name, handler);
		registeredFarmChangeEvent.Register();
		return registeredFarmChangeEvent;
	}

	private SPConfigurationChangeEventHandler CreateReceiverDelegate(string name, ConfigurationChangeReceiver receiver)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		return (SPConfigurationChangeEventHandler)delegate(object sender, SPConfigurationChangeEventArgs args)
		{
			ProcessFarmChange(args, name, receiver);
		};
	}

	private void ProcessFarmChange(SPConfigurationChangeEventArgs args, string name, ConfigurationChangeReceiver receiver)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests(name);
		try
		{
			ProcessFarmChange(args.ObjectId, args.ChangeEvent, name, receiver, isFirstAttempt: true);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ProcessFarmChange(Guid objectId, SPPersistedObjectChangeEvent changeEvent, string name, ConfigurationChangeReceiver receiver, bool isFirstAttempt)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			receiver(objectId, changeEvent);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2144395u, ULSCat.msoulscat_PS_Administration, ex);
			if (isFirstAttempt)
			{
				using (ElevateLogging())
				{
					ULS.SendTraceTag(2144396u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "{0} [{1}, {2}] First attempt to process farm configuation change failed. Retrying farm configuration change.", name, objectId, changeEvent);
					ProcessFarmChange(objectId, changeEvent, name, receiver, isFirstAttempt: false);
					return;
				}
			}
			ULS.SendTraceTag(2144397u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "{0} [{1}, {2}] Retrying farm configuration change also failed.", name, objectId, changeEvent);
			throw;
		}
	}

	protected virtual IDisposable ElevateLogging()
	{
		return new ULSVerboseTracing();
	}
}
