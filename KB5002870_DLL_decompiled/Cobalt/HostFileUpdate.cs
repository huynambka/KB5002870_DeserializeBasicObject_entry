namespace Cobalt;

public abstract class HostFileUpdate
{
	protected LockUpdate LockUpdateIfCreated;

	protected EditorsTableUpdate EditorsTableUpdateIfCreated;

	protected PartitionUpdate PartitionUpdateIfCreated;

	protected FilePropertiesUpdate FilePropertiesUpdateIfCreated;

	public LockUpdate LockUpdate => LockUpdateIfCreated ?? (LockUpdateIfCreated = new LockUpdate());

	public EditorsTableUpdate EditorsTableUpdate => EditorsTableUpdateIfCreated ?? (EditorsTableUpdateIfCreated = new EditorsTableUpdate());

	public PartitionUpdate PartitionUpdate => PartitionUpdateIfCreated ?? (PartitionUpdateIfCreated = new PartitionUpdate());

	public FilePropertiesUpdate FilePropertiesUpdate => FilePropertiesUpdateIfCreated ?? (FilePropertiesUpdateIfCreated = new FilePropertiesUpdate());

	public abstract void Commit();
}
