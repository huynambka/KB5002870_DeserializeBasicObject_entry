using System;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public abstract class SchemaHandler : RequestExecutor
{
	public abstract bool SupportsCobalt { get; }

	public abstract RequestProcessor CobaltEndpoint { get; }

	public abstract bool HasPendingChanges { get; }

	public abstract ArrayGuid? CellSchemaId { get; }

	public abstract bool? CellSchemaIsGenericFda { get; }

	public virtual ExtendedCoherencyMode ExtendedCoherencyMode => ExtendedCoherencyMode.None;

	public bool Zombied { get; private set; }

	public event EventHandler<EventArgs> ChangeEvent;

	public abstract Bytes GetStream(ExtendedGuid streamId);

	public abstract void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics);

	public abstract void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics);

	public abstract void StartExtendedCoherencyMode(bool okIfNotSupported);

	public abstract void FinishExtendedCoherencyMode(bool okIfNotSupported);

	public abstract void Commit();

	public abstract void Abort();

	public void Zombie()
	{
		Zombied = true;
	}

	public virtual void OnChangeEvent()
	{
		this.ChangeEvent?.Invoke(this, EventArgs.Empty);
	}

	protected override void OnSetHowToHandleRequestExceptionHandler(HowToHandleRequestExceptionHandler howToHandleRequestExceptionHandler)
	{
		if (SupportsCobalt && !Equals(CobaltEndpoint))
		{
			CobaltEndpoint.SetHowToHandleRequestExceptionHandler(howToHandleRequestExceptionHandler);
		}
	}
}
