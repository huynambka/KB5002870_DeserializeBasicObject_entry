using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal class JournalShipperWorkerFactory : IJournalShipperWorkerFactory
{
	private readonly IIndexSystemComponent component;

	private readonly string componentName;

	private readonly IFileTransferSender fileTransferSender;

	private readonly IJournalBufferManager journalBufferManager;

	private readonly IProgressTracking progressTracking;

	public JournalShipperWorkerFactory(IIndexSystemComponent component, string componentName, IJournalBufferManager journalBufferManager, IProgressTracking progressTracking, IFileTransferSender fileTransferSender)
	{
		this.component = component;
		this.componentName = componentName;
		this.journalBufferManager = journalBufferManager;
		this.progressTracking = progressTracking;
		this.fileTransferSender = fileTransferSender;
	}

	public IJournalShipperWorker Create(ClusterMemberInfo clusterMember, int receiverId)
	{
		return new JournalShipperWorker(component, clusterMember, fileTransferSender, journalBufferManager, progressTracking, componentName + "-" + clusterMember.Name, receiverId);
	}
}
